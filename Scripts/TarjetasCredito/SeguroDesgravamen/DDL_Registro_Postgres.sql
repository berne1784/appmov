
--------------------------------------------------------------------
-- Autor: Diego Lima
-- Fecha Creación: 23/10/2023
-- Descripción: Script para crear tabla para el control de seguro desgravamen pagina web  
--------------------------------------------------------------------

CREATE TABLE "tcredito".tc_seguro_desgravamen (
	segd_codigo_socio numeric(13) not null,
	segd_identificacion varchar(13) not null,
	segd_nombre_socio varchar(250) not null,
	segd_email varchar(150) not null,
	segd_estado_tarjeta varchar(1) not null,
	segd_numero_solicitud numeric not null,
	segd_fecha_aceptacion timestamp default null,
	segd_estado_aceptacion varchar(1) default 'D' null,
	segd_fecha_migracion timestamp default null,
	segd_estado_migracion varchar(2) default 'NO' not null,
	segd_ip_registro varchar(20) default null,
	segd_dispositivo varchar(100) default null
);


ALTER TABLE "tcredito".tc_seguro_desgravamen ADD CONSTRAINT pk_tc_seguro_desgravamen PRIMARY KEY (segd_codigo_socio);

ALTER TABLE "tcredito".tc_seguro_desgravamen ADD CONSTRAINT ck_segd_estado_aceptacion CHECK ( segd_estado_aceptacion IN ( 'A', 'D' ));

ALTER TABLE "tcredito".tc_seguro_desgravamen ADD CONSTRAINT ck_segd_estado_migracion CHECK ( segd_estado_migracion IN ( 'SI', 'NO' ));

COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_codigo_socio IS 'Codigo de socio que requiere confirmacion';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_identificacion IS 'Numero de cedula o identificacion';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_nombre_socio IS 'Nombre completo del socio';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_email IS 'Correo electronico del socio';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_estado_tarjeta IS 'Estado de la tarjeta enviada para seguro';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_numero_solicitud IS 'Numero de solicitud tc';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_fecha_aceptacion IS 'Fecha en la cual accedio y registro';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_estado_aceptacion IS 'Estado de aceptacion A activa D Desactivo';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_fecha_migracion IS 'Fecha y hora de migracion a base oracle';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_estado_migracion IS 'Estado de aceptacion en oracle SI cuando se registra la auditoria, NO cuando no se registra';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_ip_registro IS 'Ip Publica de donde acepto el seguro';
COMMENT ON COLUMN "tcredito".tc_seguro_desgravamen.segd_dispositivo IS 'Descripcion del equipo de donde acepto';

