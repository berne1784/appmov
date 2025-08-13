-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 07-02-2023
-- Descripcion: Guardar registro de logueos sin exito
------------------------------------------------

spool DDL_PersonalizaconAPP.log

/*--------------------------------------------------------------------------------------------------------------------------
                   SE CREA TABLA AUDI_INTENTOS_FALLIDOS: Para guardar registro de logueos sin exito
*--------------------------------------------------------------------------------------------------------------------------*/

create table COOPCREA.AUDI_INTENTOS_FALLIDOS
(
    ID_INTENTO_FALLIDO NUMBER(20) generated as identity (maxvalue 99999999999999999999)
        constraint AUDI_INTENTOS_FALLIDOS_PK
            primary key,
    NOMBRE_USUARIO     VARCHAR2(50)              not null,
    CODIGO_SOCIO       NUMBER(13)                not null,
    CODIGO_EMPRESA     NUMBER(4) default 1,
    CLAVE_INCORRECTA   NVARCHAR2(500),
    FECHA_HORA         DATE      default SYSDATE not null,
    CANAL_LOGIN        NVARCHAR2(50)             not null,
    IP_DISPOSITIVO     NVARCHAR2(50)             not null,
    OBSERVACIONES      NVARCHAR2(1000),
    constraint AUDI_INTENTOS_FALLIDOS___FK
        foreign key (CODIGO_SOCIO, CODIGO_EMPRESA) references COOPCREA.SOCIOS
);

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.ID_INTENTO_FALLIDO is 'IDENTIFICADOR DEL INTENTO FALLIDO';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.NOMBRE_USUARIO is 'IDENTIFICAION DE LA PERSONA QUE INTENTA LOGEARSE';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.CODIGO_SOCIO is 'CODIGO DEL SOCIO QUE INTENTA LOGEARSE';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.CODIGO_EMPRESA is 'CODIGO DE LA EMPRESA QUE INTENTA LOGUEARSE';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.CLAVE_INCORRECTA is 'CLAVE INGRESADA DE LA PERSONA QUE INTENTA LOGEARSE';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.FECHA_HORA is 'FECHA Y HORA DEL INTENTO';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.CANAL_LOGIN is 'CANAL POR DONDE SE INTENTA LOGEAR';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.IP_DISPOSITIVO is 'IP DEL DISPOSITIVO POR DONDE SE INTENTA LOGEAR';

comment on column COOPCREA.AUDI_INTENTOS_FALLIDOS.OBSERVACIONES is 'OBSERVACIONES EN CASO DE QUE HAYA';


COMMIT;
prompt Done. 
spool off