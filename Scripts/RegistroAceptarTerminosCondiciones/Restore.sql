-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-01-2023
-- Descripcion: Registro de aceptacion terminos y condiciones
------------------------------------------------
spool Restore.log

/*--------------------------------------------------------------------------------------------------------------------------
                                       Reverso
*--------------------------------------------------------------------------------------------------------------------------*/

DROP TABLE REGISTRO_TERMINOS_CONDICIONES;

UPDATE WEB_CONFIGURACION SET ESTADO = 'A' WHERE CODIGO = 1;

COMMIT;
prompt Done. 
spool off