-----------------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 14/06/2023
-- Descripcion: Creacion de tablas para registro socios bloqueados y Creditos smart
------------------------------------------------

------------------------------------------------------------------------------------------------------------------------------------------------
-- Para mensajes de notificaciones en base a reglas
------------------------------------------------------------------------------------------------------------------------------------------------
CREATE TABLE coopcrea.analisis_reglas_notificaciones (
	codigo_notificacion	   NUMBER NOT NULL,	
	codigo_producto        NUMBER NOT NULL,
	codigo_requisito	   NUMBER NOT NULL,
    tipo_notificacion      VARCHAR2(1),
    mensaje				   VARCHAR2(300),
    observaciones		   VARCHAR2(300) DEFAULT NULL,
	fecha_hora			   DATE DEFAULT sysdate,
    fecha_hasta			   DATE  DEFAULT TO_DATE('31/12/2999', 'dd/mm/yyyy'),
    estado                 VARCHAR2(1),
    bloqueante			   NUMBER(1)	
);


ALTER TABLE coopcrea.analisis_reglas_notificaciones ADD CONSTRAINT pk_analisis_reglas_notificaciones PRIMARY KEY (codigo_notificacion);

ALTER TABLE coopcrea.analisis_reglas_notificaciones ADD CONSTRAINT fk_notificaciones_id_req_prod FOREIGN KEY ( codigo_requisito) REFERENCES coopcrea.analisis_reglas_requisitos_id ( codigo_requisito );

ALTER TABLE coopcrea.analisis_reglas_notificaciones ADD CONSTRAINT ck_tipo_notificaciones CHECK (tipo_notificacion IN ( 'I', 'E', 'W'));

ALTER TABLE coopcrea.analisis_reglas_notificaciones ADD CONSTRAINT ck_estado_notificaciones CHECK (estado IN ( 'A', 'I'));

ALTER TABLE coopcrea.analisis_reglas_notificaciones ADD CONSTRAINT ck_bloqueante_notificaciones CHECK (bloqueante IN ( 0, 1));

COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.codigo_notificacion IS 'Codigo unico de notificaciones';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.codigo_producto IS 'Codigo de producto vinculado';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.codigo_requisito IS 'Codigo de requisito que necesita notificacion';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.tipo_notificacion IS 'I: Informacion - E: Error: - W: Alerta';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.mensaje IS 'Mensaje que se muestra al socio';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.observaciones IS 'Observaciones generales sobre la notificacion';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.fecha_hora IS 'Fecha y Hora de registro';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.fecha_hasta IS 'Fecha y hora para fin de vigencia';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.estado IS 'Estado de la regla A: Activo - I: Inactivo';
COMMENT ON COLUMN coopcrea.analisis_reglas_notificaciones.bloqueante IS 'Informa si detiene el flujo 0 No - 1 SI';







