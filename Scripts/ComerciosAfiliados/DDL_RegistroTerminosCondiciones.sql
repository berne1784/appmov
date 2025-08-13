-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-01-2023
-- Descripcion: Registro de aceptación terminos y condiciones de la app
------------------------------------------------

spool DDL_RegistroTerminosCondiciones.log

/*--------------------------------------------------------------------------------------------------------------------------
                   SE CREA TABLA CONF_REGISTRO_CONTRATO: Para registrar terminos y condiciones
*--------------------------------------------------------------------------------------------------------------------------*/
create table COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS
(
    ID_SOLICITUD_COMERCIOS NUMBER(20) generated as identity (maxvalue 99999999999999999999)
        constraint CAPTA_BILLELECT_SOLICITUD_COMERCIOS_PK
            primary key,
    FECHA_REGISTRO         DATE      default SYSDATE not null,
    CODIGO_SOCIO           NUMBER(13)     not null,
    CODIGO_EMPRESA         NUMBER(4) default 1,
    NOMBRE_COMERCIO        NVARCHAR2(100) not null,
    NOMBRE_SOLICITANTE     NVARCHAR2(100) not null,
    CELULAR_SOLICITANTE    NVARCHAR2(20)  not null,
    CIUDAD_SOLICITANTE     NVARCHAR2(50)  not null,
    DIRECCION_COMERCIO     NVARCHAR2(100) not null,
    constraint CAPTA_BILLELECT_SOLICITUD_COMERCIOS_FK
        foreign key (CODIGO_SOCIO, CODIGO_EMPRESA) references COOPCREA.SOCIOS
);
comment on table COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS is 'GUARDA REGISTRO DE LAS SOLICITUDES PARA AFILIACION A COMERCIOS';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.ID_SOLICITUD_COMERCIOS is 'ID DE LA SOLICITUD REALIZADA POR EL SOCIO';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.FECHA_REGISTRO is 'FECHA DE LA SOLICITUD REALIZADA POR EL SOCIO';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.CODIGO_SOCIO is 'CODIGO DEL SOCIO SOLICITANTE';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.CODIGO_EMPRESA is 'CODIGO DE LA EMPRESA SOLICITANTE DE AFILIACION';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.NOMBRE_COMERCIO is 'NOMBRE DEL COMERCIO SOLICITANTE';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.NOMBRE_SOLICITANTE is 'NOMBRE DE LA PERSONA QUE SOLICITA AFILIACION';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.CELULAR_SOLICITANTE is 'NUMERO DE CELULAR PARA COMUNICARSE CON EL SOLICITANTE';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.CIUDAD_SOLICITANTE is 'CIUDAD DEL LOCAL QUE SOLICITA';
comment on column COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS.DIRECCION_COMERCIO is 'DIRECCION DEL COMERCIO QUE SOLICITA AFILIARSE';



COMMIT;
prompt Done. 
spool off