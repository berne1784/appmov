-----------------------------------------------
-- Autor: Ing. Diego Lima
-- Fecha creacion: 12/07/2023
-- Descripcion: Creacion de tablas para registro socios bloqueados y Creditos smart

------------------------------------------------
CREATE TABLE coopcrea.auditoria_procesos_modelo (
	codigo_referencia       VARCHAR2(25),
	codigo_socio		    NUMBER DEFAULT 0,
	identificacion_socio    VARCHAR2(20) DEFAULT null,
	codigo_producto         NUMBER(4),
	fecha_hora 			    DATE DEFAULT sysdate,
    trama_input          	CLOB,
    trama_output          	CLOB,
    total_score				NUMBER(4),
    calificacion_score      VARCHAR2(3),
    cumple_proceso          VARCHAR2(10),
    es_socio		        VARCHAR2(10),
    nombre_proceso          VARCHAR2(25),
    monto_total				NUMBER(10,2),
    codigo_equifax   		NUMBER,
    mensaje_respuesta 		VARCHAR2(250),
    obervacion              VARCHAR2(250) DEFAULT null
);


COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.codigo_referencia IS 'Codigo referencia generado desde cliente';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.codigo_socio IS 'Codigo de socio';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.identificacion_socio IS 'Numero de identificacion de socio o persona';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.codigo_producto IS 'Codigo de producto de analisis en proceso';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.fecha_hora IS 'Fecha de registro de accion';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.trama_input IS 'Trama de ingreso al proceso';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.trama_output IS 'Trama de salida del proceo';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.total_score IS 'Total de score con el que se analiza';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.calificacion_score IS 'Calificacion de score';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.cumple_proceso IS 'Repuesta de proces S cumple N no cumple';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.es_socio IS 'Identifica si es socio S cumple N no cumple';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.nombre_proceso IS 'Nombre del proceso desde el cual se ejecuto';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.monto_total IS 'Monto total indicado por el proceso';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.codigo_equifax IS 'Codigo de equifax con el q se valida';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.mensaje_respuesta IS 'mensaje de respuesta del proceso';
COMMENT ON COLUMN coopcrea.auditoria_procesos_modelo.obervacion IS 'observacion a regsitrar';
COMMIT;






