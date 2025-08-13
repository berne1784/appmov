--------------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 26-DICIEMBRE-2022
-- Descripcion: Se crea tabla historico de los actualizaciones del tipo de pago TC
--------------------------------------------------------------------------------------

spool DDL_HISTORICO_TIPOPAGO_SOCIO.log

-----Tabla Historico de Cambios del Tipo de Pago en la TC
CREATE TABLE coopcrea.tc_historico_tipo_pago_socio (
    id_historico       NUMBER NOT NULL,
    codigo_socio       NUMBER NOT NULL,
    fdesde             TIMESTAMP NOT NULL,
    tipo_pago          VARCHAR2(5) NOT NULL,
    codigo_terminal    VARCHAR2(300) NOT NULL,
    codigo_canal       NUMBER NOT NULL,
    modifica_tipo_pago NUMBER(1) NOT NULL,
    fhasta             TIMESTAMP NOT NULL
);

---Constraints
ALTER TABLE coopcrea.tc_historico_tipo_pago_socio ADD CONSTRAINT PK_ID_HISTORICO_TP  PRIMARY KEY (id_historico,codigo_socio,fhasta);
ALTER TABLE coopcrea.tc_historico_tipo_pago_socio ADD CONSTRAINT FK_CANAL_HIST_TIPOPAGO FOREIGN KEY (codigo_canal) REFERENCES coopcrea.conf_canal  (codigo_canal);
ALTER TABLE coopcrea.tc_historico_tipo_pago_socio ADD CONSTRAINT CK_TIPO_PAGO CHECK (tipo_pago IN ('1','2'));
ALTER TABLE coopcrea.tc_historico_tipo_pago_socio ADD CONSTRAINT CK_MODIFICA_TIPO_PAGO CHECK (modifica_tipo_pago IN ('1','0'));

---Comentarios a la tabla: coopcrea.tc_historico_tipo_pago_socio
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.id_historico IS 'Codigo del historico';
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.codigo_socio IS 'Codigo de socio';
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.fdesde IS 'Fecha de inicio cuando el socio modifico el tipo de pago';
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.tipo_pago IS 'Codigo del tipo de pago. 1: Pago minimo, 2: Pago total';
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.codigo_terminal IS 'Nombre del dispositivo origen desde donde el socio actualiza el tipo pago';
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.codigo_canal IS 'Codigo de canal';
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.modifica_tipo_pago IS 'Si cambia o mantiene el tipo de pago. 1: Cambio, 0: No cambia';
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.fhasta IS 'Fecha hasta cuando el socio tuvo el tipo de pago.';

COMMIT;
prompt Done. 
spool off