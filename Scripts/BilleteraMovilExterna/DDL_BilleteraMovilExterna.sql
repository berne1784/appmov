--------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 05-FEBREO-2024

-- Descripcion: Billetera Externa: CORAL HIPERMERCADOS
--------------------------------------------------------------------------------

spool DDL_BilleteraMovilExterna.log

--drop sequence coopcrea.seq_capta_billelect_externa;
--drop table capta_billelect_externa;

/*--------------------------------------------------------------------------------------------------------------------------
                           SE CREA TABLA PARA GUARDAR LAS TRANSACCIONES DE LOS COMERCIOS
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE coopcrea.seq_capta_billelect_externa INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;
CREATE TABLE coopcrea.capta_billelect_externa (
    codigo_capta_be         NUMBER DEFAULT coopcrea.seq_capta_billelect_externa.nextval NOT NULL,
    codigo_institucion      NUMBER NOT NULL,
    codigo_sucursal         NUMBER NOT NULL,
    monto                   NUMBER(16, 2) NOT NULL,
    fdesde                  TIMESTAMP DEFAULT systimestamp NOT NULL,
    codigo_transaccion      VARCHAR2(50),
    terminal                VARCHAR2(100),
    identificacion_socio    VARCHAR2(13),
    identificacion_cajera   VARCHAR2(20),
    nombre_cajera           VARCHAR2(100),
    ciudad                  VARCHAR2(50),
    direccion_sucursal      VARCHAR2(100),
    nombre_sucursal         VARCHAR2(100),
    estado                  VARCHAR2(15) NOT NULL,
    codigo_movimiento       VARCHAR2(50),
    fecha_sistema           TIMESTAMP DEFAULT systimestamp NOT NULL,
    codigo_reverso          VARCHAR2(50),
    uuid_transaccion        VARCHAR2(150),
    numero_factura          VARCHAR2(50),
    observacion_reverso     VARCHAR2(300),
    fhasta                  TIMESTAMP DEFAULT TO_DATE('31/12/2999', 'dd/mm/yyyy') NOT NULL,
    numero_sucursal_entidad VARCHAR2(20) NOT NULL
);

--Constraints
ALTER TABLE coopcrea.capta_billelect_externa ADD CONSTRAINT pk_capta_billelect_externa PRIMARY KEY ( codigo_transaccion, fhasta );
ALTER TABLE coopcrea.capta_billelect_externa ADD CONSTRAINT fk_capta_billelect_institucion_capta_billelect_externa FOREIGN KEY ( codigo_institucion )REFERENCES coopcrea.capta_billelect_institucion ( codigo_institucion );
ALTER TABLE coopcrea.capta_billelect_externa ADD CONSTRAINT ck_estado_capta_billetera_externa CHECK ( estado IN ( 'PAGADO', 'PENDIENTE', 'REVERSADO' ) );

----Comentarios coopcrea.analisis_reglas_productos
COMMENT ON COLUMN coopcrea.capta_billelect_externa.codigo_institucion IS 'Codigo de la institucion registrado como comercio. FK CAPTA_BILLELECT_INSTITUCION';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.codigo_sucursal IS 'Codigo de la sucursal registrado como comercio. coopcrea.capta_billelect_sucursal';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.codigo_transaccion IS 'Identificacion de la transaccion. Este codigo se mantiene desde que inicia hasta que finaliza la transaccion';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.terminal IS 'Terminal de la institucion externa, donde genera el solicitud de la transaccion';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.identificacion_socio IS 'Numero de identificacion del socio que solicita el pago por Billetera';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.estado IS 'Estados de la transacción. PAGADO, PENDIENTE y REVERSADO';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.codigo_movimiento IS 'Campo que se actualiza cuando el pago fue realizado con exito. Numero de comprobante interno: coopcrea.capta_transf_entre_cuen';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.codigo_reverso IS 'Codigo de reverso se recibe de la institucion externa';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.uuid_transaccion IS 'UUID por transaccion del reverso';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.numero_factura IS 'Numero de factura';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.observacion_reverso IS 'Observaciones del reverso, se recibe de la institucion';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.fdesde IS 'Fecha y hora desde cuando se crea el estado de la transaccion';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.fhasta IS 'Fecha y hora hasta cuando esta vigente el estado de la transaccion';
COMMENT ON COLUMN coopcrea.capta_billelect_externa.numero_sucursal_entidad IS 'Identificador de sucursal de la entidad externa';

COMMIT;
prompt Done. 
spool off
