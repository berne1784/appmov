-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 26-JUNIO-2022
-- Descripcion: Solicitud de Tarjetas APP - WEB
------------------------------------------------
spool Restore.log

/*--------------------------------------------------------------------------------------------------------------------------
                                       Reverso tabla: conf_activ_eco_socio
*--------------------------------------------------------------------------------------------------------------------------*/
DROP TABLE coopcrea.conf_activ_eco_socio;

CREATE TABLE coopcrea.conf_activ_eco_socio
    AS
        SELECT
            *
        FROM
            coopcrea.conf_activ_eco_socio_backup;

/*--------------------------------------------------------------------------------------------------------------------------
                                    Reverso tabla: sifv_ciudades
*--------------------------------------------------------------------------------------------------------------------------*/
DROP TABLE coopcrea.sifv_ciudades;

CREATE TABLE coopcrea.sifv_ciudades
    AS
        SELECT
            *
        FROM
            coopcrea.sifv_ciudades_backup;

ALTER TABLE coopcrea.sifv_ciudades ADD CONSTRAINT PK_CIUDADES PRIMARY KEY (CODIGO_PAIS, CODIGO_PROVINCIA, CODIGO_CIUDAD );
ALTER TABLE coopcrea.sifv_ciudades ADD CONSTRAINT FK_CIUDAD_PROVINCIA FOREIGN KEY (CODIGO_PAIS,CODIGO_PROVINCIA) REFERENCES COOPCREA.SIFV_PROVINCIA (CODIGO_PAIS,CODIGO_PROVINCIA);

/*--------------------------------------------------------------------------------------------------------------------------
                                           Reverso tabla: sifv_pais
*--------------------------------------------------------------------------------------------------------------------------*/
DROP TABLE coopcrea.sifv_pais;

CREATE TABLE coopcrea.sifv_pais
    AS
        SELECT
            *
        FROM
            coopcrea.sifv_pais_backup;

ALTER TABLE coopcrea.sifv_pais ADD CONSTRAINT PK_PAISES PRIMARY KEY (CODIGO_PAIS);

COMMIT;
prompt Done. 
spool off