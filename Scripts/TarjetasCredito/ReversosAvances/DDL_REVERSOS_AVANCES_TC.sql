-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 05-JULIO-2024
-- Descripcion: Reversos en Avances TC APP - WEB
------------------------------------------------

spool DDL_REVERSOS_AVANCES_TC.log

/*****************************************************************************
       Se crea tabla de auditoria para tabla amortizacion en REVERSOS
*******************************************************************************/
---La nueva tabla se crea basada en la existente: tc_tabla_amortizacion_auditoria
CREATE TABLE coopcrea.tc_tabla_amortizacion_auditoria
    AS
        SELECT
            *
        FROM
            tc_tabla_amortizacion;

---Se trunca la nueva tabla           
TRUNCATE TABLE coopcrea.tc_tabla_amortizacion_auditoria;

---Se agrega nuevos campos a la tabla de auditoria
ALTER TABLE coopcrea.tc_tabla_amortizacion_auditoria ADD (
    auditoria_descripcion VARCHAR2(200),
    canal                 NUMBER(2),
    fecha_auditoria       TIMESTAMP DEFAULT systimestamp
);

COMMIT;
prompt Done. 
spool off