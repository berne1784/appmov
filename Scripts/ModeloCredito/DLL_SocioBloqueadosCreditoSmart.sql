-----------------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 07/08/2023
-- Descripcion: Creacion de tablas para registro socios bloqueados y Creditos smart
------------------------------------------------

CREATE TABLE coopcrea.analisis_socios_bloqueados (
	codigo_socio		   NUMBER NOT NULL,
	codigo_empresa         NUMBER NOT NULL,
    codigo_producto        NUMBER NOT NULL,
    codigo_moneda          NUMBER DEFAULT 1,
    fecha_hora 			   DATE DEFAULT sysdate,
    fecha_hasta			   DATE  DEFAULT TO_DATE('31/12/2999', 'dd/mm/yyyy'),
    codigo_act_financiera  NUMBER,
    usuario   			   NUMBER(13,0) DEFAULT NULL,
    descripcion            VARCHAR2(250),
    estado                 VARCHAR2(1)
);

ALTER TABLE coopcrea.analisis_socios_bloqueados ADD CONSTRAINT pk_analisis_socios_bloqueados PRIMARY KEY (codigo_socio, codigo_producto, estado );

ALTER TABLE coopcrea.analisis_socios_bloqueados ADD CONSTRAINT fk_socios_bloqueados FOREIGN KEY ( codigo_socio, codigo_empresa ) REFERENCES coopcrea.socios ( codigo_socio, codigo_empresa);

ALTER TABLE coopcrea.analisis_socios_bloqueados ADD CONSTRAINT fk_productos_socios_bloqueados FOREIGN KEY ( codigo_empresa, codigo_moneda, codigo_act_financiera, codigo_producto ) REFERENCES coopcrea.conf_productos ( codigo_empresa, codigo_moneda, codigo_act_financiera, codigo_producto );

COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.codigo_empresa IS 'Codigo de socio';
COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.codigo_empresa IS 'Codigo de empresa';
COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.codigo_producto IS 'Codigo de producto';
COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.codigo_moneda IS 'Codigo de moneda. 1=Dolares, 2=Euros';
COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.codigo_act_financiera IS 'Codigo de actividad financiera del producto. 1=Captaciones, 2=Colocaciones, 3=Captacion inversiones, 4=Colocacion inversiones, 5=Otros servicios.';
COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.usuario IS 'Usuario que realiza el cambio';
COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.descripcion IS 'Descripcion del motivo de bloqueo de socio por producto';
COMMENT ON COLUMN coopcrea.analisis_socios_bloqueados.estado IS 'Indica si el producto esta activo. A=Activo, I=Inhabilitado';

COMMIT;
