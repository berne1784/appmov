--------------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla, Ing. Diana Sinchi
-- Fecha creacion: 06-ENERO-2023
-- Descripcion: Tablas para Pagos Programados
--------------------------------------------------------------------------------------

spool DDL_DML_PAGOS_PROGRAMADOS.log

/*--------------------------------------------------------------------------------------------------------------------------
                                                        TABLA - PAGO PROGRAMADO
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE mdt_pagoservicios.pp_contrato_socio (
    codigo_contrato      NUMBER NOT NULL,
    codigo_socio         NUMBER NOT NULL,
    forma_pago           VARCHAR2(2) NOT NULL, --tipo tarjeta o debito a la cuenta  DC TC
    cuenta_tarjeta_debito        VARCHAR2(20) NOT NULL,
    codigo_categoria     NUMBER NOT NULL,
    codigo_servicio      NUMBER NOT NULL,
    codigo_empresa       NUMBER NOT NULL,
    tipo_referencia      VARCHAR2(50), -- TIPO CEDULA o puede ser el tipo agua luz telefono
    referencia_pago      VARCHAR2(50) NOT NULL,
    descripcion          VARCHAR2(200) NOT NULL,
    finicio              DATE NOT NULL,
    ffinal               DATE NOT NULL,
    contrato_indefinido  NUMBER(1) NOT NULL,
    estado               VARCHAR2(1) NOT NULL,--R=Revocado, A=Activo, V=Vencido, C=Cancelado
    email_notificacion   VARCHAR2(50),
    nombre_contribuyente VARCHAR2(200),
    id_contribuyente     VARCHAR2(20),
    id_canal             NUMBER NOT NULL,
	CUENTA_TARJETA_REGISTRO VARCHAR2(100) NOT NULL,
	FECHA_SISTEMA		DATE NOT NULL,
	FECHA_SISTEMA_CANCELACION	DATE
	
);

--Comentarios tabla
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CODIGO_CONTRATO IS 'Secuencial para codigo de contrato';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CODIGO_SOCIO IS 'Codigo de socio';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.FORMA_PAGO IS 'Forma de pago tarjeta de credito o debito a la cuenta';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CUENTA_TARJETA_DEBITO IS 'Numero de cuenta o id de tarjeta para hacer el debito';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CODIGO_CATEGORIA IS 'Codigo de la  categoria a la que pertenece el servicio selecionado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CODIGO_SERVICIO IS 'Codigo de servicio a la que pertenece el servicio seleccionado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CODIGO_EMPRESA IS 'Codigo de empresa a la que pertenece el servicio seleccionado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.REFERENCIA_PAGO IS 'Codigo/Clave/Cedula de la cual se va a realizar el PP';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.DESCRIPCION IS 'Descripcion que se mada desde el front para el registro';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.FINICIO IS 'Fecha Inicio de pago programado -1 dia';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.FFINAL IS 'Si no se pone una fecha final se toma como infinito 12/12/2999';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CONTRATO_INDEFINIDO IS 'Definicion de contrato 1 si 0 no';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.ESTADO IS 'R=Revocado, A=Activo, V=Vencido, C=Cancelado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.EMAIL_NOTIFICACION IS 'Envio de mail notificador del pago programado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.TIPO_REFERENCIA IS 'Tipo para hacer el pago CLAVE CEDULA';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.NOMBRE_CONTRIBUYENTE IS 'Nombre del contribuyente dueño del servicio contratado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.ID_CONTRIBUYENTE IS 'Id del contribuyente dueño del servicio programado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.id_Canal IS 'Id del canal donde se genera el contrato para el pago programado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.CUENTA_TARJETA_REGISTRO IS 'Cuenta o Tarjeta registrada donde se va a ser el debito o recargo respetivo';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.FECHA_SISTEMA IS 'Fecha que se crea el convenio de pago programado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO.FECHA_SISTEMA_CANCELACION IS 'Fecha que se cancela el contrato de pago programado';


GRANT references ON coopcrea.REGISTRO_TERMINOS_CONDICIONES TO mdt_pagoservicios;


--Constraints
ALTER TABLE mdt_pagoservicios.pp_contrato_socio ADD CONSTRAINT pk_codigo_contrato PRIMARY KEY ( codigo_contrato );

/*--------------------------------------------------------------------------------------------------------------------------
                         mdt_pagoservicios.pp_pagos_batch: Se llena al momento de crear el CONTRATO
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE mdt_pagoservicios.pp_pagos_batch (
    id_pago           NUMBER
        GENERATED BY DEFAULT ON NULL AS IDENTITY,
    codigo_socio      NUMBER NOT NULL,
    codigo_referencia VARCHAR2(50) NOT NULL,
    id_entidad        NUMBER NOT NULL,
    CUENTA_TARJETA_DEBITO     VARCHAR2(50) NOT NULL,
    estado            NUMBER(1) NOT NULL, --pagado= 1, no pagado = 0
    ffin_contrato     DATE NOT NULL,
    codigo_contrato   NUMBER NOT NULL
);

--Comentarios
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_PAGOS_BATCH.CODIGO_SOCIO IS 'Codigo de socio';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_PAGOS_BATCH.CODIGO_REFERENCIA IS 'Codigo/Clave/Cedula de la cual se va a realizar el PP';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_PAGOS_BATCH.ID_ENTIDAD IS 'Codigo de la entidad en el Extreme Mediator';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_PAGOS_BATCH.CUENTA_TARJETA_DEBITO IS 'Numero de cuenta o id de tarjeta para hacer el debito';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_PAGOS_BATCH.ESTADO IS 'Estado para el batch 1 pagado 0 no pagado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_PAGOS_BATCH.ffin_contrato IS 'Fecha hasta donde dura el contrato';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_PAGOS_BATCH.codigo_contrato IS 'FK de la tabla pp_contrato_socio';

--Constraints
ALTER TABLE mdt_pagoservicios.pp_pagos_batch
    ADD CONSTRAINT fk_pp_contrato_socio_pp_pagos_batch FOREIGN KEY ( codigo_contrato  )
        REFERENCES mdt_pagoservicios.pp_contrato_socio ( codigo_contrato );

/*--------------------------------------------------------------------------------------------------------------------------
        mdt_pagoservicios.pp_historico_pagos: Tabla que guarda los pagos  registrados en el mediator
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE mdt_pagoservicios.pp_historico_pagos (
    id_pago                   NUMBER
        GENERATED BY DEFAULT ON NULL AS IDENTITY,
    codigo_socio              NUMBER NOT NULL,
    codigo_referencia         VARCHAR2(50) NOT NULL,
    codigo_mediator_respuesta NUMBER NOT NULL,
    fecha                     TIMESTAMP NOT NULL,
    cuenta_debito             VARCHAR2(50) NOT NULL,
    valor                     NUMBER(18, 2) NOT NULL,
    descripcion               VARCHAR2(300) NOT NULL,
    estado                    VARCHAR2(3) NOT NULL,
    codigo_contrato           NUMBER NOT NULL, --REFERENCIA pp_contrato_socio
    codigo_movimiento         VARCHAR2(50) NOT NULL,
    id_canal                  NUMBER NOT NULL
);

--Comentarios
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.id_pago IS 'Codigo secuencial del Historico de Pago';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.CODIGO_SOCIO IS 'Codigo del socio dueño del contrato';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.CODIGO_REFERENCIA IS 'Codigo de referencia que se va a realizar el pago';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.CODIGO_MEDIATOR_RESPUESTA IS 'Codigo que responde desde el mediator';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.FECHA IS 'Fecha del pago';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.CUENTA_DEBITO IS 'Cuenta a la que se realizo el debito';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.VALOR IS 'Valor de la deuda que se hace el pago';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.DESCRIPCION IS 'Descripcion del pago';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.estado IS 'Indica los estados del Pago. PAG: Pagado, NPG: No pagado, CSF: Cta sin fondos, REV: Pago reversado, TSF: Tarjeta sin fondos';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.CODIGO_CONTRATO IS 'Codigo del contrato';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.CODIGO_MOVIMIENTO IS 'Codigo de movimiento que se realizo el pago';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.PP_HISTORICO_PAGOS.ID_CANAL IS 'Id del canal donde se genero el contrato del Pago Programado';


--Constratins
ALTER TABLE mdt_pagoservicios.pp_historico_pagos
    ADD CONSTRAINT fk_pp_contrato_socio_pp_historico_pagos FOREIGN KEY ( codigo_contrato )
        REFERENCES mdt_pagoservicios.pp_contrato_socio ( codigo_contrato );

---Constraint para: mdt_pagoservicios.pp_tramas_entrada_salida.tipo. C:Consulta, P:Pago
ALTER TABLE mdt_pagoservicios.pp_historico_pagos ADD CONSTRAINT ck_estado CHECK ( estado IN ( 'PAG', 'NPG', 'CSF', 'REV', 'TSF' ) );



/*--------------------------------------------------------------------------------------------------------------------------
        mdt_pagoservicios.pp_historico_pagos: Tabla que guarda termino y condiciones
*--------------------------------------------------------------------------------------------------------------------------*/

CREATE TABLE mdt_pagoservicios.pp_terminos_condiciones (
    id_pp_terminos_condiciones  NUMBER
        GENERATED BY DEFAULT ON NULL AS IDENTITY,
    codigo_contrato      NUMBER NOT NULL,
	id_registro NUMBER(20) NOT NULL
	
);

COMMENT ON COLUMN MDT_PAGOSERVICIOS.pp_terminos_condiciones.id_pp_terminos_condiciones IS 'Codigo id para terminos y condiciones PP';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.pp_terminos_condiciones.codigo_contrato IS 'Codigo del contrato generado.';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.pp_terminos_condiciones.ID_REGISTRO IS 'Codigo al que se registro los terminos y condiciones.';

ALTER TABLE mdt_pagoservicios.pp_terminos_condiciones ADD CONSTRAINT pk_codigo_contrato_terminos PRIMARY KEY ( id_pp_terminos_condiciones );

ALTER TABLE mdt_pagoservicios.pp_terminos_condiciones
    ADD CONSTRAINT fk_pp_term_condiciones FOREIGN KEY ( id_registro )
        REFERENCES coopcrea.REGISTRO_TERMINOS_CONDICIONES (id_registro);
		
ALTER TABLE mdt_pagoservicios.pp_terminos_condiciones
    ADD CONSTRAINT fk_pp_contrato_socio_term_condiciones FOREIGN KEY ( codigo_contrato )
        REFERENCES coopcrea.pp_contrato_socio (codigo_contrato);		


/*--------------------------------------------------------------------------------------------------------------------------
                                Se crea tabla para guardar las tramas de consulta al Extreme Mediator
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE mdt_pagoservicios.pp_tramas_entrada_salida (
    codigo_trama    NUMBER,
    codigo_socio    NUMBER,
    request         CLOB NOT NULL,
    response        CLOB NOT NULL,
    tipo            VARCHAR2(1) NOT NULL,
    codigo_contrato NUMBER NOT NULL,
    fecha_sistema   TIMESTAMP NOT NULL
);
---Comentarios a la tabla: mdt_pagoservicios.pp_tramas_entrada_salida
COMMENT ON COLUMN mdt_pagoservicios.pp_tramas_entrada_salida.codigo_trama IS 'Codigo de trama';
COMMENT ON COLUMN mdt_pagoservicios.pp_tramas_entrada_salida.codigo_socio IS 'Codigo del socio';
COMMENT ON COLUMN mdt_pagoservicios.pp_tramas_entrada_salida.request IS 'xml de solcitud al Extreme Mediator';
COMMENT ON COLUMN mdt_pagoservicios.pp_tramas_entrada_salida.response IS 'xml de respuesta del Extreme Mediator';
COMMENT ON COLUMN mdt_pagoservicios.pp_tramas_entrada_salida.tipo IS 'Indica si la trama es de tipo C=Consulta, P=Pago';
COMMENT ON COLUMN mdt_pagoservicios.pp_tramas_entrada_salida.codigo_contrato IS 'Codigo del contrato';
COMMENT ON COLUMN mdt_pagoservicios.pp_tramas_entrada_salida.fecha_sistema IS 'Fecha y hora en la que se realiza la peticion';

---Constraints
ALTER TABLE mdt_pagoservicios.pp_tramas_entrada_salida ADD CONSTRAINT PK_COD_TRAMA  PRIMARY KEY (codigo_trama);
---Constraint para: mdt_pagoservicios.pp_tramas_entrada_salida.tipo. C:Consulta, P:Pago
ALTER TABLE mdt_pagoservicios.pp_tramas_entrada_salida  ADD CONSTRAINT CK_TIPO CHECK (tipo IN ('C','P'));

/*--------------------------------------------------------------------------------------------------------------------------
         DML: mdt_pagoservicios.mdt_codigos_mediator Se agrega campos de codigos mediator (Consulta, Pago y Reverso)
*--------------------------------------------------------------------------------------------------------------------------*/
/*Se agrega campo para agregar el codigo de servicio consulta*/
ALTER TABLE mdt_pagoservicios.mdt_codigos_mediator ADD servicio_consulta NUMBER(8) DEFAULT 0;
COMMENT ON COLUMN mdt_pagoservicios.mdt_codigos_mediator.servicio_consulta IS 'Codigo de servicio para realizar consulta';

/*Se agrega campo para agregar el codigo de servicio pago*/
ALTER TABLE mdt_pagoservicios.mdt_codigos_mediator ADD servicio_pago NUMBER(8) DEFAULT 0;
COMMENT ON COLUMN mdt_pagoservicios.mdt_codigos_mediator.servicio_pago IS 'Codigo de servicio para realizar el pago';

/*Se agrega campo para agregar el codigo de servicio reverso*/
ALTER TABLE mdt_pagoservicios.mdt_codigos_mediator ADD servicio_reverso NUMBER(8) DEFAULT 0;
COMMENT ON COLUMN mdt_pagoservicios.mdt_codigos_mediator.servicio_reverso IS 'Codigo de servicio para realizar reverso';

/*--------------------------------------------------------------------------------------------------------------------------
                                        DML & DDL  Forma de Pago
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE mdt_pagoservicios.forma_pago (
    id_formapago NUMBER(10, 0) NOT NULL,
    descripcion  VARCHAR2(50) NOT NULL,
    siglas       VARCHAR2(10) NOT NULL,
    activo       NUMBER(1, 0) NOT NULL
);

--Comentarios
COMMENT ON TABLE MDT_PAGOSERVICIOS.FORMA_PAGO IS 'Tabla para ingresar las formas de pago';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.FORMA_PAGO.ID_FORMAPAGO IS 'Codigo identificador de la tabla';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.FORMA_PAGO.DESCRIPCION IS 'Descripcion forma de pago ';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.FORMA_PAGO.SIGLAS IS 'TC(Tarjeta credito) o D (Debito a la cuenta)';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.FORMA_PAGO.ACTIVO IS 'Forma de pago activa 1 si 0 no';



/*--------------------------------------------------------------------------------------------------------------------------
                                        Secuencia Batch
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE MDT_PAGOSERVICIOS.SEQ_PAGO_PROGRAMADO INCREMENT BY 1 MINVALUE 1 MAXVALUE 99999999999 NOCYCLE CACHE 20 NOORDER ;


/*--------------------------------------------------------------------------------------------------------------------------
                                        DDL CATEGORIAS DE SERVICIOS EN MEDIATOR
*--------------------------------------------------------------------------------------------------------------------------*/
ALTER TABLE MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS ADD EXTREME_MEDIATOR NUMBER DEFAULT 0 NOT NULL;
ALTER TABLE MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS ADD CODIGO_TRANSACCION NUMBER DEFAULT 0 NOT NULL;

/*--------------------------------------------------------------------------------------------------------------------------
                                        DDL SERVICIOS EN MEDIATOR
*--------------------------------------------------------------------------------------------------------------------------*/

ALTER TABLE MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS ADD ID_ENTIDAD_MEDIATOR VARCHAR2(10) DEFAULT 0 NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS.ID_ENTIDAD_MEDIATOR IS 'Codigo de la entidad en el Extreme Mediator';


/*--------------------------------------------------------------------------------------------------------------------------
        Se crea tabla para parametrizar las Clases para obtener el resulta de la Consulta al Extreme Mediator.
*--------------------------------------------------------------------------------------------------------------------------*/
/*CREATE TABLE mdt_pagoservicios.pp_parametrizacion_clases (
    id_class    NUMBER NOT NULL,
    clazz       VARCHAR2(300) NOT NULL,
    descripcion VARCHAR2(330) NOT NULL,
    id_entidad  NUMBER NOT NULL,
    tipo        VARCHAR2(1) NOT NULL
);
---Comentarios a la tabla: mdt_pagoservicios.pp_parametrizacion_clases
COMMENT ON COLUMN mdt_pagoservicios.pp_parametrizacion_clases.id_class IS 'Codigo de parametrizacion';
COMMENT ON COLUMN mdt_pagoservicios.pp_parametrizacion_clases.clazz IS 'Nombre de la clase, se debe incluir con nombre del paquete donde esta creada';
COMMENT ON COLUMN mdt_pagoservicios.pp_parametrizacion_clases.descripcion IS 'Descripcion de la clase';
COMMENT ON COLUMN mdt_pagoservicios.pp_parametrizacion_clases.id_entidad IS 'Codigo de la entidad. Municipio de Macas, Etapa, Cisnergia, etc';
COMMENT ON COLUMN mdt_pagoservicios.pp_parametrizacion_clases.tipo IS 'Indica si la clase es de tipo C=Consulta, P=Pago';

---Constraints
ALTER TABLE mdt_pagoservicios.pp_parametrizacion_clases ADD CONSTRAINT PK_ID_CLASS  PRIMARY KEY (id_class);
ALTER TABLE mdt_pagoservicios.pp_parametrizacion_clases ADD CONSTRAINT FK_ENTIDAD_PARAMCLASES FOREIGN KEY (id_entidad) REFERENCES mdt_pagoservicios.mdt_srp_entidad  (id_entidad);
---Constraint para: mdt_pagoservicios.pp_parametrizacion_clases.tipo. C:Consulta, P:Pago
ALTER TABLE mdt_pagoservicios.pp_parametrizacion_clases  ADD CONSTRAINT CK_TIPO_PARAMCLASS CHECK (tipo IN ('C','P'));

---Inserts
insert into mdt_pagoservicios.pp_parametrizacion_clases (id_class, clazz, descripcion, id_entidad, tipo) VALUES((SELECT nvl(MAX(id_class), 0) + 1 secuencia FROM mdt_pagoservicios.pp_parametrizacion_clases), 'ec.fin.coopcrea.pagosprogramadosbatch.model.consultas.RespuestaConsultaMacas','Clase para obtener la deuda consultada a la Entidad Macas',100, 'C');
insert into mdt_pagoservicios.pp_parametrizacion_clases (id_class, clazz, descripcion, id_entidad, tipo) VALUES((SELECT nvl(MAX(id_class), 0) + 1 secuencia FROM mdt_pagoservicios.pp_parametrizacion_clases), 'ec.fin.coopcrea.pagosprogramadosbatch.model.consultas.RespuestaConsultaEtapa','Clase para obtener la deuda consultada a la Entidad Etapa',101, 'C');
*/

--------------------------------------------------------------------------------------------------------------------------
--        Grant de las tablas para sacar informacion
--------------------------------------------------------------------------------------------------------------------------

grant select on COOPCREA.web_configuracion to mdt_pagoservicios;
grant select on COOPCREA.SOCIOS_TIPOS_PERSONAS to mdt_pagoservicios;
GRANT execute ON coopcrea.PK_SERVICIOS_WEB2 TO mdt_pagoservicios;

COMMIT;
prompt Done. 
spool off
