
---------------------------------------------------------------------
-- Autor: Diego Lima
-- Fecha Creación: 23/10/2023
-- Descripción: Tabla para control de seguro desgravamen en APP y WEB 
---------------------------------------------------------------------

-- Nuevo canal cuando es de pagina web

INSERT INTO COOPCREA.CONF_CANAL
(CODIGO_CANAL, SIGLAS_CANAL, DESCRIPCION_CANAL)
VALUES(6, 'PWEB', 'PAGINA WEB');

-- Tabla para registro de seguro
CREATE TABLE COOPCREA.TC_Seguro_Desgravamen (
	Segd_Codigo_Socio NUMBER(13) NOT NULL,
	Segd_Codigo_Empresa NUMBER(4,0) DEFAULT 1 NOT NULL,
	Segd_Numero_Solicitud NUMBER (13) NOT NULL,
	Segd_Estado_Tarjeta varchar2(1) NOT NULL, 
	Segd_Cupo_Tarjeta NUMBER(16,2) DEFAULT 0,
	Segd_Codigo_Canal NUMBER NULL,
	Segd_Fecha_Hora DATE DEFAULT SYSDATE,
	Segd_Fecha_Aceptacion DATE NULL,
	Segd_Estado_Aceptacion varchar2(1) DEFAULT 'D',
	Segd_Fecha_Migracion DATE NULL,
	Segd_Estado_Migracion varchar2(2) DEFAULT 'NO',
	Segd_Ip_Registro varchar2(100) null,
	Segd_Imei varchar (250) NULL,
	Segd_Sistema_Operativo varchar2(100) NULL,
	Segd_Dispositivo varchar2(250) NULL,
	Segd_Observaciones varchar2(500) NULL
);


ALTER TABLE COOPCREA.TC_Seguro_Desgravamen ADD CONSTRAINT PK_TC_Seguro_Desgravamen PRIMARY KEY (Segd_Codigo_Socio, Segd_Numero_Solicitud, Segd_Estado_Aceptacion);
ALTER TABLE COOPCREA.TC_Seguro_Desgravamen ADD CONSTRAINT FK_TC_Seguro_Desgravamen_tc_solicitud_tc FOREIGN KEY (Segd_Numero_Solicitud, Segd_Codigo_Empresa) REFERENCES COOPCREA.tc_solicitud_tc (NUMERO_SOLICITUD, CODIGO_EMPRESA);
ALTER TABLE COOPCREA.TC_Seguro_Desgravamen ADD CONSTRAINT FK_TC_Seguro_Desgravamen_Socios FOREIGN KEY (Segd_Codigo_Socio, Segd_Codigo_Empresa) REFERENCES COOPCREA.SOCIOS (CODIGO_SOCIO, CODIGO_EMPRESA);
ALTER TABLE COOPCREA.TC_Seguro_Desgravamen ADD CONSTRAINT FK_TC_Seguro_Desgravamen_conf_canal FOREIGN KEY (Segd_Codigo_Canal) REFERENCES COOPCREA.CONF_CANAL (CODIGO_CANAL);
ALTER TABLE COOPCREA.TC_Seguro_Desgravamen ADD CONSTRAINT CK_Segd_Estado_Aceptacion CHECK ( Segd_Estado_Aceptacion IN ( 'A', 'D' ));
ALTER TABLE COOPCREA.TC_Seguro_Desgravamen ADD CONSTRAINT CK_Segd_Estado_Migracion CHECK ( Segd_Estado_Migracion IN ( 'SI', 'NO' ));

COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Codigo_Socio IS 'Codigo de socio';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Codigo_Empresa IS 'Codigo de empresa 1';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Numero_Solicitud IS 'Numero de solicitud de tc vinculada a socio';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Estado_Tarjeta IS 'Estado de la tc al momento de aceptar el seguro';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Cupo_Tarjeta IS 'Cupo de la tc al momento de aceptar el seguro';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Codigo_Canal IS 'Canal de aceptacion 1 APP 3 WEB 4 VENTANILLA 6 PAGINA WEB';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Fecha_Hora IS 'Fecha y hora de registro';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Fecha_Aceptacion IS 'Fecha y hora de aceptacion de seguro';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Estado_Aceptacion IS 'Estado de acpetacion A activo D desactivo';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Fecha_Migracion IS 'Fecha de migracion desde postgres';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Estado_Migracion IS 'Estado de migracion desde postgres';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_IP_Registro IS 'IP publica donde acepta seguro';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Imei IS 'Imei de dispositivo movil';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Sistema_Operativo IS 'Sistema operativo desde donde acepta seguro';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Dispositivo IS 'Descripcion de dispositivo';
COMMENT ON COLUMN COOPCREA.TC_Seguro_Desgravamen.Segd_Observaciones IS 'Observaciones de la aceptacion del seguro';


