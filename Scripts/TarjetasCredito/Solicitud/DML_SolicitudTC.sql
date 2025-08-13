-----------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 26-JUNIO-2022
-- Descripcion: Solicitud de Tarjetas APP - WEB
------------------------------------------------

spool DML_SolicitudTC.log

/*--------------------------------------------------------------------------------------------------------------------------
                                SE INSERTA PRODUCTO TAJETAS DE CREDITO
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.conf_productos (
    codigo_producto,
    descripcion,
    codigo_act_financiera,
    codigo_grupo,
    codigo_moneda,
    codigo_empresa,
    estado,
    codigo_equifax,
    color
) VALUES (
    101,
    'TARJETAS DE CRÉDITO',
    5,
    5,
    1,
    1,
    'A',
    NULL,
    NULL
);

/*--------------------------------------------------------------------------------------------------------------------------
                        INSERT DE PARAMETRIZACONES EN COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA
*--------------------------------------------------------------------------------------------------------------------------*/

--Autorizacion consulta Buró de Crédito
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'AUTCONSULTABUROCREDITO', 'T', 'Estimado(a) {1}, autoriza la revisión del Buró de Crédito y/o Centrales de Riesgo por parte de la Cooperativa de Ahorro y Crédito CREA Ltda.', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Mensaje de autorización para consultar el buró de crédito, el mismo que el socio concede o no la autorización al solicitar la TC.', 1, 101, 1, 1, 5);

--Solicitud rechazada
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'SOLICITUDRECHAZADA', 'T', 'Su solicitud no puede ser procesada, para más información comuníquese con nuestro contact center 07500 5500', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Mensaje que se muestra al socio luego de consultar el buró de crédito. RECHAZADO', 1, 101, 1, 1, 5);

--Tipo de Pago
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'OPCIONESTIPOPAGO', 'T', '1:Pago mínimo||2:Pago total del mes', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Opciones para cargar en el combo Tipo de Pago - Solicitud de tarjeta', 1, 101, 1, 1, 5);

--Forma de Pago
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'OPCIONESFORMAPAGO', 'T', 'D:Débito Automático||E:Efectivo', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Opciones para cargar en el combo Forma de Pago - Solicitud de tarjeta', 1, 101, 1, 1, 5);

--Dia de corte TC
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'DIACORTE', 'N', NULL, 18, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Parametro dia del mes que se realiza el corte de la TC', 1, 101, 1, 1, 5);

--Dia de pago TC
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'DIAPAGO', 'N', NULL, 5, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Parametro dia del mes que se realizar el pago de la TC', 1, 101, 1, 1, 5);

--Lugar de entrega
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'LUGARENTREGATC', 'T', '01:DOMICILIO||02:LUGAR DE TRABAJO||0:AGENCIA', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Opciones para cargar en el combo lugar de entrega de la TC', 1, 101, 1, 1, 5);

--Solicitud rechazada/Analista - Analista sin Información
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'RESPUESTAEQUIFAXANALISTA', 'T', 'Su solicitud esta en proceso, un asesor se comunicará con Ud.', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Mensaje que se muestra al socio luego de consultar el buró de crédito. ANALISTA y ANALISTA SIN INFORMACIÓN', 1, 101, 1, 1, 5);

--BIN MASTERCARD
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'BINMASTERCARD', 'N', NULL, 232027, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Codigo BIN de Mastercard Standar - CAPTEC', 1, 101, 1, 1, 5);

--VALIDACION CONSULTA EQUIFAX: ANALISTA O ANALISTA SIN INFORMACION
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'VALIDACONSULTAEQUI360SOL', 'T', 'Estimado(a) socio(a), Ud. cuenta con una solicitud de tarjeta de crédito, un asesor se pondrá en contacto' ,NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Mensaje de validacion al consultar Equifax para Analista y Analista sin informacion, proceso Solicitud TC', 1, 101, 1, 1, 5);


/*--------------------------------------------------------------------------------------------------------------------------
                                           PARAMETRIZACIONES DEL SISTEMA PARTE II
*--------------------------------------------------------------------------------------------------------------------------*/  
  
--Para validar consulta a Equifax
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'DIACONSULTAEQUIFAX', 'N', NULL, 15, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Parametro para validar cada cuantos dias se tiene que volver a consultar la informacion del Socio en Equifax', 1, 101, 1, 1, 5);

--Bandera para habilitar o deshabilitar SOLICITUD TC
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'FLAGSOLICITUDTC', 'N', NULL, 0, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Parametro para habilitar o deshabilitar el flujo de Solicitud TC. 0: Deshabilitado, 1: Habilitado', 1, 101, 1, 1, 5);

--Mensaje Bandera Solicitud TC
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'MENSAJEFLAGSOLICITUDTC', 'T', 'Próximamente el servicio estará disponible.', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Mensaje de la bandera cuando no esta habilitado el Proceso de Solicitud TC', 1, 101, 1, 1, 5);

--Mensaje Validacion TC Activa
INSERT INTO COOPCREA.CONF_PARAMETRIZACIONES_SISTEMA (CODIGO_PARAMETRIZACION_SISTEMA, FDESDE, ID_PARAMETRO_SISTEMA, TIPO, VTEXTO, VNUMERO, VFECHA, FHASTA, DESCRIPCION, CODIGO_CANAL, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) 
VALUES (SEQ_CONF_PARAMETRIZACIONES_SISTEMA.NEXTVAL, SYSTIMESTAMP, 'MENSAJEVALIDATC', 'T', 'Estimado(a) socio(a), Ud ya cuenta con una Tarjeta de Crédito.', NULL, NULL, TO_DATE('31-12-2999','DD-MM-YYYY'), 'Mensaje de validacion si el socio tiene una Tarjeta de Credito Activa', 1, 101, 1, 1, 5);


/*--------------------------------------------------------------------------------------------------------------------------
                                    ALTER TABLA COOPCREA.TC_SOLICITUD
*--------------------------------------------------------------------------------------------------------------------------*/
ALTER TABLE coopcrea.tc_solicitud ADD codigo_socio number;
COMMENT ON COLUMN coopcrea.tc_solicitud.codigo_socio IS 'Codigo del socio que solicita la tarjeta';

ALTER TABLE coopcrea.tc_solicitud ADD codigo_cliente_captec number default 0;
COMMENT ON COLUMN coopcrea.tc_solicitud.codigo_cliente_captec IS 'Codigo cliente que devuelve WS de CAPTEC al Crear el Cliente Principal';

ALTER TABLE coopcrea.tc_solicitud ADD CONSTRAINT FK_SOLICTUD_SOCIOS FOREIGN KEY (CODIGO_SOCIO, CODIGO_EMPRESA) REFERENCES COOPCREA.SOCIOS (CODIGO_SOCIO, CODIGO_EMPRESA);

/*--------------------------------------------------------------------------------------------------------------------------
                            SE ACTUALIZA TC_SOLICITUD PARA AGREGAR FK SOCIOS
*--------------------------------------------------------------------------------------------------------------------------*/
UPDATE coopcrea.tc_solicitud ts
SET
    ts.codigo_socio = (
        SELECT
            s.codigo_socio
        FROM
            coopcrea.socios s
        WHERE
            s.mcli_numero_id = ts.numero_identificacion
    )
WHERE
    ts.numero_identificacion = (
        SELECT
            mcli_numero_id
        FROM
            socios
        WHERE
            mcli_numero_id = ts.numero_identificacion
    );


/*--------------------------------------------------------------------------------------------------------------------------
                                SE ACTUALIZA NOMBRE DE CANALES: COOPCREA.CONF_CANAL
*--------------------------------------------------------------------------------------------------------------------------*/
UPDATE coopcrea.conf_canal SET descripcion_canal = 'CREA MOVIL' WHERE codigo_canal = 1;

UPDATE coopcrea.conf_canal SET descripcion_canal = 'CREA VIRTUAL' WHERE codigo_canal = 3;

/*--------------------------------------------------------------------------------------------------------------------------
                                     SE ACTUALIZA TABLA TC_SOLICITUD, COLUMNA CODIGO_SOCIO
*--------------------------------------------------------------------------------------------------------------------------*/

COMMIT;
prompt Done. 
spool off