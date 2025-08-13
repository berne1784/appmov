-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 07-02-2023
-- Descripcion: Guardar registro de logueos sin exito
------------------------------------------------

spool DDL_RegistroLoginApp.log

/*--------------------------------------------------------------------------------------------------------------------------
                   SE CREA TABLA AUDI_INTENTOS_FALLIDOS: Para guardar registro de logueos
*--------------------------------------------------------------------------------------------------------------------------*/

create table COOPCREA.AUDI_REGISTRO_LOGIN_APP
(
    ID_REGISTRO_LOGIN_APP NUMBER(20) generated as identity (maxvalue 99999999999999999999)
        constraint AUDI_REGISTRO_LOGIN_APP_PK
            primary key,
    NOMBRE_USUARIO     VARCHAR2(50)              not null,
    CODIGO_SOCIO       NUMBER(13)                not null,
    CODIGO_EMPRESA     NUMBER(4) default 1,
    CLAVE_INCORRECTA   NVARCHAR2(500),
    FECHA_HORA         DATE      default SYSDATE not null,
    CANAL_LOGIN        NVARCHAR2(50)             not null,
    IP_DISPOSITIVO     NVARCHAR2(50)             not null,
    OBSERVACIONES      NVARCHAR2(1000),
    LATITUD      NVARCHAR2(50),
    LONGITUD      NVARCHAR2(50),
    constraint AUDI_REGISTRO_LOGIN_APP___FK
        foreign key (CODIGO_SOCIO, CODIGO_EMPRESA) references COOPCREA.SOCIOS
);

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.ID_REGISTRO_LOGIN_APP is 'IDENTIFICADOR DEL INTENTO FALLIDO';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.NOMBRE_USUARIO is 'IDENTIFICAION DE LA PERSONA QUE INTENTA LOGEARSE';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.CODIGO_SOCIO is 'CODIGO DEL SOCIO QUE INTENTA LOGEARSE';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.CODIGO_EMPRESA is 'CODIGO DE LA EMPRESA QUE INTENTA LOGUEARSE';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.CLAVE_INCORRECTA is 'CLAVE INGRESADA DE LA PERSONA QUE INTENTA LOGEARSE';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.FECHA_HORA is 'FECHA Y HORA DEL INTENTO';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.CANAL_LOGIN is 'CANAL POR DONDE SE INTENTA LOGEAR';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.IP_DISPOSITIVO is 'IP DEL DISPOSITIVO POR DONDE SE INTENTA LOGEAR';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.OBSERVACIONES is 'OBSERVACIONES EN CASO DE QUE HAYA';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.LATITUD is 'LATITUD DE TELEFONO DESDE DONDE SE INTENTA LOGEAR';

comment on column COOPCREA.AUDI_REGISTRO_LOGIN_APP.LONGITUD is 'LONGITUD DE TELEFONO DESDE DONDE SE INTENTA LOGEAR';


COMMIT;
prompt Done. 
spool off