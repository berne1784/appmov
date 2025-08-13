-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 04-03-2023
-- Descripcion: Matriculacion de dispositivos
------------------------------------------------

spool CONF_MATRICULACION_DISPOSITIVO.log

/*--------------------------------------------------------------------------------------------------------------------------
                   SE CREA TABLA CONF_MATRICULACION_DISPOSITIVO: Para el registro de dispositivos
*--------------------------------------------------------------------------------------------------------------------------*/


create table CONF_MATRICULACION_DISPOSITIVO
(
    ID_SESION_MATRICULACION NUMBER(20) generated as identity (maxvalue 99999999999999999999)
        constraint CONF_MATRICULACION_DISPOSITIVO_PK
        primary key,
    USUARIO                 VARCHAR2(20)                    not null,
    FECHA_REGISTRO          DATE                            not null,
    FECHA_HASTA             DATE       default '12/12/2999' not null,
    CODIGO_SOCIO            NUMBER(13)                      not null,
    CODIGO_EMPRESA          NUMBER     default 1            not null,
    UUID_DISPOSITIVO        NVARCHAR2(50)                   not null,
    ESTADO                  NVARCHAR2(1)                    not null
        constraint CK_ESTADO_MATRICULACION
            check (ESTADO IN ('A', 'D')),
    PLATAFORMA              NVARCHAR2(50),
    MODELO_DISPOSITIVO      NVARCHAR2(50),
    IP_DISPOSITIVO          NVARCHAR2(50),
    LATITUD                 NVARCHAR2(50),
    LONGITUD                NVARCHAR2(50),
    OBSERVACIONES           NVARCHAR2(500),
    constraint CONF_MATRICULACION_DISPOSITIVO__FK
        foreign key (CODIGO_SOCIO, CODIGO_EMPRESA) references SOCIOS
);
comment on column CONF_MATRICULACION_DISPOSITIVO.ID_SESION_MATRICULACION is 'AUTOINCREMENTABLE PARA IDENTIFICAR LA SESION';
comment on column CONF_MATRICULACION_DISPOSITIVO.USUARIO is 'NOMBRE DE USUARIO CON EL CUAL SE LOGEA EN EL DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.FECHA_REGISTRO is 'FECHA DE MATRICULACION DE DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.FECHA_HASTA is 'FECHA DE CADUCACION DE DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.CODIGO_SOCIO is 'CODIGO DEL SOCIO QUE USA LA APP';
comment on column CONF_MATRICULACION_DISPOSITIVO.CODIGO_EMPRESA is 'CODIGO DE EMPRESA QUE USA LA APP';
comment on column CONF_MATRICULACION_DISPOSITIVO.UUID_DISPOSITIVO is 'CODIGO DE DISPOSITIVO POR EL CUAL SE DIFERENCIAN';
comment on column CONF_MATRICULACION_DISPOSITIVO.ESTADO is 'ESTADO DE LA MATRICULACION DE ESTADO: A (ACTIVADO), D (DESACTIVADO)';
comment on column CONF_MATRICULACION_DISPOSITIVO.PLATAFORMA is 'PLATAFORMA DESDE DONDE SE MATRICULA EL DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.MODELO_DISPOSITIVO is 'MODELO DESDE DONDE SE MATRICULA EL DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.IP_DISPOSITIVO is 'IP DE DONDE SE REGISTRA EL DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.LATITUD is 'LATITUD DE DONDE SE REALIZA LA MATRICULACION DE DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.LONGITUD is 'LONGITUD DESDE DONDE SE REALIZA LA METRICULACION DE DISPOSITIVO';
comment on column CONF_MATRICULACION_DISPOSITIVO.OBSERVACIONES is 'LONGITUD DESDE DONDE SE REALIZA LA METRICULACION DE DISPOSITIVO';


COMMIT;
prompt Done. 
spool off

