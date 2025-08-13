-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 07-02-2023
-- Descripcion: Guardar registro de logueos sin exito
------------------------------------------------

spool DDL_RegistroLoginApp.log

/*--------------------------------------------------------------------------------------------------------------------------
                   SE CREA TABLA AUDI_REGISTRO_LOGIN: Para guardar registro de logueos
*--------------------------------------------------------------------------------------------------------------------------*/


ALTER TABLE AUDI_REGISTRO_LOGIN_APP ADD INFO_DISPOSITIVO NVARCHAR2(100);


COMMIT;
prompt Done. 
spool off