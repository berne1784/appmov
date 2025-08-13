-----------------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 11-10-2022
-- Descripcion: Solicitud de Tarjetas APP - WEB
------------------------------------------------
spool Restore.log

/*--------------------------------------------------------------------------------------------------------------------------
                                       Reverso
*--------------------------------------------------------------------------------------------------------------------------*/
DROP TABLE COOPCREA.CONF_PERZONALIZACION_SOCIO;

drop sequence SEQ_CONF_PERZONALIZACION_SOCIO;


DROP TABLE COOPCREA.APP_VERSIONES_SOCIO;

drop sequence SEQ_APP_VERSIONES_SOCIO;


DROP TABLE COOPCREA.APP_VERSION_TIENDA;

drop sequence SEQ_APP_VERSION_TIENDA;

COMMIT;
prompt Done. 
spool off