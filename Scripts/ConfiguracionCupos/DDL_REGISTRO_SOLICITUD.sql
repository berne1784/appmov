/* ---------------------------------------------------------
|-- Creado por: Ing. Sergio Pallazhco                        |
|-- Fecha creacion: 05-OCTUBRE-2023                          |
|-- Descripcion: configuracion de cupos                      |
 ---------------------------------------------------------- */

spool DDL_RegistroLoginApp.log

/*--------------------------------------------------------------------------------------------------------------------------
                   SE CREA TABLA CAPTA_BILLELECT_SOLICITUD_COMERCIOS: Para guardar registro de solicitudes
*--------------------------------------------------------------------------------------------------------------------------*/


create table COOPCREA.AUDI_REGISTRO_CUPOS
(
    ARC_ID_CONFIGURACION_CUPOS   NUMBER generated as identity
        constraint "AUDI_REGISTRO_CONFIG_CUPOS__PK"
        primary key,
    ARC_IDENTIFICACION_SOCIO     VARCHAR2(14)                 not null,
    ARC_CODIGO_SOCIO    NUMBER(13)                          not null,
    ARC_CODIGO_EMPRESA  NUMBER(4) default 1                 not null,
    ARC_NOMBRE_SOCIO             VARCHAR2(100)                 not null,
    ARC_FECHA_CONFIGURACION_CUPO DATE   default SYSDATE not null,
    ARC_ID_CANAL                 NVARCHAR2(20)          not null
        constraint AUDI_CONFIG_MOVIL_WEB__FK
            references COOPCREA.T_CANALES,
    ARC_INFORMACION_DISPOSITIVO  VARCHAR2(100),
    ARC_SISTEMA_OPERATIVO  VARCHAR2(50),
    ARC_MODELO_DISPOSITIVO       VARCHAR2(100),
    ARC_IP_DISPOSITIVO           VARCHAR2(50),
    ARC_UUID_DISPOSITIVO           VARCHAR2(50),
    ARC_MONTO_TRANSFERENCIA_INTERNA           NUMBER(10, 2),
    ARC_MONTO_TRANSFERENCIA_EXTERNA           NUMBER(10, 2),
    ARC_NUMERO_CUENTA           NUMBER(10),
    constraint AUDI_REGISTRO_CONFIG_CUPOS__FK
        foreign key (ARC_CODIGO_SOCIO, ARC_CODIGO_EMPRESA) references COOPCREA.SOCIOS(CODIGO_SOCIO, CODIGO_EMPRESA)
);
comment on table AUDI_REGISTRO_CUPOS is 'REGISTRO DE CONFIGURACION DE CUPOS MOVIL Y WEB';
comment on column AUDI_REGISTRO_CUPOS.ARC_ID_CONFIGURACION_CUPOS is 'IDENTIFICADOR UNICO';
comment on column AUDI_REGISTRO_CUPOS.ARC_IDENTIFICACION_SOCIO is 'NUMERO DE CEDULA DE SOCIO';
comment on column AUDI_REGISTRO_CUPOS.ARC_NOMBRE_SOCIO is 'NOMBRE DE SOCIO';
comment on column AUDI_REGISTRO_CUPOS.ARC_FECHA_CONFIGURACION_CUPO is 'FECHA DE LA CONFIGURACION DE LOS CUPOS';
comment on column AUDI_REGISTRO_CUPOS.ARC_ID_CANAL is 'CANAL DE DONDE SE REALIZO LA CONFIGURACION';
comment on column AUDI_REGISTRO_CUPOS.ARC_INFORMACION_DISPOSITIVO is 'INFORMACION DEL DISPOSITIVO';
comment on column AUDI_REGISTRO_CUPOS.ARC_SISTEMA_OPERATIVO is 'SISTEMA OPERATIVO DEL DISPOSITIVO';
comment on column AUDI_REGISTRO_CUPOS.ARC_MODELO_DISPOSITIVO is 'MODELO DESDE DONDE SE REALIZA LA CONFIGURACION';
comment on column AUDI_REGISTRO_CUPOS.ARC_IP_DISPOSITIVO is 'IP DEL DISPOSITIVO DESDE DONDE SE CONFIGURA';
comment on column AUDI_REGISTRO_CUPOS.ARC_UUID_DISPOSITIVO is 'UUID DEL DISPOSITIVO DESDE DONDE SE CONFIGURA';
comment on column AUDI_REGISTRO_CUPOS.ARC_MONTO_TRANSFERENCIA_INTERNA is 'CUPO CONFIGURADO';
comment on column AUDI_REGISTRO_CUPOS.ARC_MONTO_TRANSFERENCIA_EXTERNA is 'CUPO CONFIGURADO';
comment on column AUDI_REGISTRO_CUPOS.ARC_NUMERO_CUENTA is 'CUENTA CONFIGURADA';



COMMIT;
prompt Done. 
spool off