-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 26-JUNIO-2022
-- Descripcion: Solicitud de Tarjetas APP - WEB
------------------------------------------------

spool Backup.log

---Respaldo tabla: conf_activ_eco_socio_backup
CREATE TABLE coopcrea.conf_activ_eco_socio_backup
    AS
        SELECT
            *
        FROM
            coopcrea.conf_activ_eco_socio;
    
---Respaldo tabla: sifv_ciudes_backup
CREATE TABLE coopcrea.sifv_ciudes_backup
    AS
        SELECT
            *
        FROM
            coopcrea.sifv_ciudades;
    
---Respaldo tabla: sifv_ciudades_backup
CREATE TABLE coopcrea.sifv_pais_backup
    AS
        SELECT
            *
        FROM
            coopcrea.sifv_pais;
    
COMMIT;
prompt Done. 
spool off