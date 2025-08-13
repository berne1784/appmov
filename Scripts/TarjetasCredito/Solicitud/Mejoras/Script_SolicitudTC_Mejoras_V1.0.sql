-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 18-JULIO-2022
-- Descripcion: Mejoras Proceso Solicitud de Tarjetas APP - WEB
------------------------------------------------

spool Script_SolicitudTC_Mejoras_V1.0.log

/*--------------------------------------------------------------------------------------------------------------------------
                                           PARAMETRIZACIONES DEL SISTEMA AJUSTES 14-07-2022
*--------------------------------------------------------------------------------------------------------------------------*/  
--Mensaje Validacion Solicitud TC (A, AA y AAA)
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'MENSAJEVALIDASOLICITUDTC', 'T', 'Estimado(a) socio(a), Ud cuenta con una solicitud, un asesor se pondrá en contacto para coordinar la entrega de su Tarjeta de Crédito.', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Mensaje de validacion si el socio ya tiene una solicitud vigente. Clientes A, AA y AAA.', 1, 101, 1, 1, 5);


/*--------------------------------------------------------------------------------------------------------------------------
                                    UPDATE TABLE: TC_SOLICITUD
*--------------------------------------------------------------------------------------------------------------------------*/

alter table coopcrea.tc_solicitud modify direccion_1 varchar2(200);
alter table coopcrea.tc_solicitud modify direccion_2 varchar2(200);


/*--------------------------------------------------------------------------------------------------------------------------
                                    UPDATE TABLE: eq360_cabecera_consultas
*--------------------------------------------------------------------------------------------------------------------------*/
ALTER TABLE coopcrea.eq360_cabecera_consultas ADD codigo_canal NUMBER DEFAULT 4 NOT NULL;

COMMENT ON COLUMN coopcrea.eq360_cabecera_consultas.codigo_canal IS 'Verificar los codigos en la tabla CONF_CANAL';

ALTER TABLE coopcrea.eq360_cabecera_consultas ADD CONSTRAINT fk_codigo_canal FOREIGN KEY ( codigo_canal ) REFERENCES coopcrea.conf_canal ( codigo_canal );


/*--------------------------------------------------------------------------------------------------------------------------
                                    MODIFICAR PK_TARJETAS_CREDITO.P_OBTIENE_CUENTAS
*--------------------------------------------------------------------------------------------------------------------------*/
---AGREGAR AL BODY, DESPUES DE: AND    codigo_act_financiera = 1
    AND (cod_menor_edad = 0 or cod_menor_edad is null)



COMMIT;
prompt Done. 
spool off