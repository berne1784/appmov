--------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 10/08/2023
-- Descripcion: Guardar informacion del WS de EQUIFAX 360
--------------------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                         Tablas de Auditoria para consultas Masivo, solicita Analítica de Datos
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE datacred.datamodel_batch_consulta_masivo (
    acma_numero_lote       NUMBER NOT NULL,
    acma_total_registros   NUMBER NOT NULL,
    acma_total_correctos   NUMBER NOT NULL,
    acma_total_incorrectos NUMBER NOT NULL,
    acma_fecha_inicio      DATE,
    acma_fecha_final       DATE,
    acma_codigo_producto   NUMBER NOT NULL
);

---Constraints
ALTER TABLE datacred.datamodel_batch_consulta_masivo ADD CONSTRAINT pk_audi_consulta_masivo  PRIMARY KEY ( acma_numero_lote );

---Tabla Auditoria
CREATE TABLE datacred.datamodel_batch_consulta_masivo_auditoria (
    cmas_id                 NUMBER NOT NULL,
    cmas_codigoconsulta     NUMBER DEFAULT 0 NOT NULL,
    cmas_codigo_socio       NUMBER DEFAULT 0 NOT NULL,
    cmas_numero_id_consulta VARCHAR2(13) NOT NULL,
    cmas_fecha_sistema      DATE DEFAULT sysdate,
    cmas_fecha_consulta     DATE,
    cmas_codigo_producto    NUMBER NOT NULL,
    cmas_codigo_error       NUMBER(1),
    cmas_descripcion_error  CLOB,
    cmas_numero_lote        NUMBER NOT NULL
);

---Constraints
ALTER TABLE datacred.datamodel_batch_consulta_masivo_auditoria ADD CONSTRAINT pk_auditoria PRIMARY KEY ( cmas_id, cmas_codigoconsulta, cmas_numero_id_consulta, cmas_numero_lote );
ALTER TABLE datacred.datamodel_batch_consulta_masivo_auditoria ADD CONSTRAINT ck_cmas_codigo_producto CHECK ( cmas_codigo_producto IN ( 61, 26, 105 ) );
ALTER TABLE datacred.datamodel_batch_consulta_masivo_auditoria ADD CONSTRAINT fk_auditoria_batch_consulta_masivo FOREIGN KEY ( cmas_numero_lote )REFERENCES datacred.datamodel_batch_consulta_masivo ( acma_numero_lote );

--Comentarios
COMMENT ON COLUMN datacred.datamodel_batch_consulta_masivo_auditoria.cmas_codigoconsulta IS 'Id de consulta equifax';
COMMENT ON COLUMN datacred.datamodel_batch_consulta_masivo_auditoria.cmas_numero_id_consulta IS 'Numero de cedula del socio';
COMMENT ON COLUMN datacred.datamodel_batch_consulta_masivo_auditoria.cmas_fecha_consulta IS 'Fecha que realiza la consulta a equifax 360';
COMMENT ON COLUMN datacred.datamodel_batch_consulta_masivo_auditoria.cmas_codigo_error IS 'Codigo error que devuelve la consulta a equifax 360';
COMMENT ON COLUMN datacred.datamodel_batch_consulta_masivo_auditoria.cmas_descripcion_error IS 'Descripcion del error que devuelve la consulta a equifax 360';


/*--------------------------------------------------------------------------------------------------------------------------
                                          Tabla Maestra N1 Consulta datacred 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_cab_consulta INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_cab_consulta (
    ccon_id_consulta           NUMBER NOT NULL,
    ccon_codigo_equifax        NUMBER NOT NULL,
    ccon_tipodocumento         VARCHAR2(1) NOT NULL,
    ccon_numero_identificacion VARCHAR2(13) NOT NULL,
    ccon_essocio               NUMBER(1) NOT NULL,
    ccon_codigosocio           NUMBER NOT NULL,
    ccon_codigoempresa         NUMBER(2) NOT NULL,
    ccon_codigoagencia         NUMBER(5),
    ccon_codigosucursal        NUMBER(5),
    ccon_codigousuario         NUMBER(8),
    ccon_nombremaquina         VARCHAR2(120),
    ccon_fechaconsulta         TIMESTAMP NOT NULL,
    ccon_codigo_canal          NUMBER NOT NULL,
    ccon_codigo_producto       NUMBER NOT NULL--,
    --ccon_xmlrequest         CLOB,
    --ccon_xmlresponse        CLOB
);

---Constraints
ALTER TABLE datacred.datamodel_cab_consulta ADD CONSTRAINT pk_cab_consulta PRIMARY KEY ( ccon_id_consulta );
ALTER TABLE datacred.datamodel_cab_consulta ADD CONSTRAINT ck_ccon_essocio CHECK ( ccon_essocio IN ( 1, 0 ) );
ALTER TABLE datacred.datamodel_cab_consulta ADD CONSTRAINT ck_ccon_codigo_producto CHECK ( ccon_codigo_producto IN ( 61, 26, 105 ) );
GRANT REFERENCES ON coopcrea.conf_canal TO datacred;
ALTER TABLE datacred.datamodel_cab_consulta ADD CONSTRAINT fk_cab_consulta_conf_canal FOREIGN KEY ( ccon_codigo_canal )REFERENCES coopcrea.conf_canal ( codigo_canal );
CREATE INDEX idx_cab_consulta_ccon_codigo_equifax ON datacred.datamodel_cab_consulta ( ccon_codigo_equifax );
CREATE INDEX idx_cab_consulta_ccon_numero_identificacion ON datacred.datamodel_cab_consulta ( ccon_numero_identificacion );

/*--------------------------------------------------------------------------------------------------------------------------
                                    Tabla Maestra N2 para guardar XML de peticion y respuesta
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_trama_xml INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_cab_consulta_trama_xml (
    txml_id_tramaxml           NUMBER DEFAULT datacred.seq_trama_xml.nextval NOT NULL,
    txml_id_consulta           NUMBER NOT NULL,
    txml_numero_identificacion VARCHAR2(13) NOT NULL,
    txml_metodo                VARCHAR2(100),
    txml_xmlrequest            CLOB,
    txml_xmlresponse           CLOB,
    txml_fecha_sistema         DATE,
    txml_numero_registro       NUMBER,
    CONSTRAINT pk_tramas_xml PRIMARY KEY ( txml_id_tramaxml ),
    CONSTRAINT fk_trama_xml_cab_consulta FOREIGN KEY ( txml_id_consulta )
        REFERENCES datacred.datamodel_cab_consulta ( ccon_id_consulta ),
    CONSTRAINT ck_txml_metodo CHECK ( txml_metodo IN ( 'ObtenerReporte360', 'ObtenerNivelDireccionesyTelefonos', 'ObtenerNivelIndexPymes',
    'ObtenerNivelHistoriaSeguridadSocial', 'ObtenerNivelEvolucionHistoricaDistribucionEndeudamiento',
                                                       'ObtenerNivelHistoricoEstructuraVencimientos', 'ObtenerNivelTotalDeudaHistorica',
                                                       'ObtenerNivelSaldoPorVencerPorInstitucion', 'ObtenerNivelOperacionesPorInstitucion',
                                                       'ObtenerNivelDetalleDeLaOperacion',
                                                       'ObtenerNivelDetalleOperacionesYEntidades', 'ObtenerNivelDetalleVencidoPorInstitucion' ) )
)
TABLESPACE ts_crea
    PARTITION BY RANGE (
        txml_fecha_sistema
    )
    ( PARTITION p1_2023
        VALUES LESS THAN ( TO_DATE('2023-03-31', 'YYYY-MM-DD') ),
    PARTITION p2_2023
        VALUES LESS THAN ( TO_DATE('2023-06-30', 'YYYY-MM-DD') ),
    PARTITION p3_2023
        VALUES LESS THAN ( TO_DATE('2023-09-30', 'YYYY-MM-DD') ),
    PARTITION p4_2023
        VALUES LESS THAN ( TO_DATE('2023-12-31', 'YYYY-MM-DD') ),
    PARTITION p1_2024
        VALUES LESS THAN ( TO_DATE('2024-03-31', 'YYYY-MM-DD') ),
    PARTITION p2_2024
        VALUES LESS THAN ( TO_DATE('2024-06-30', 'YYYY-MM-DD') ),
    PARTITION p3_2024
        VALUES LESS THAN ( TO_DATE('2024-09-30', 'YYYY-MM-DD') ),
    PARTITION p4_2024
        VALUES LESS THAN ( TO_DATE('2024-12-31', 'YYYY-MM-DD') )
    -- Agrega más particiones según sea necesario para abarcar el rango deseado.
    );

/*--------------------------------------------------------------------------------------------------------------------------
                                           1.-Tabla Historico Score 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_historicoscore INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_historicoscore (
    hist_id                    NUMBER DEFAULT datacred.seq_historicoscore.nextval NOT NULL,
    hist_id_tramaxml           NUMBER NOT NULL,
    hist_numero_identificacion VARCHAR2(13) NOT NULL,
    hist_retroactivo           VARCHAR2(100),
    hist_score                 NUMBER,
    hist_gmin                  NUMBER,
    hist_gmax                  NUMBER,
    hist_ymin                  NUMBER,
    hist_ymax                  NUMBER,
    hist_rmin                  NUMBER,
    hist_rmax                  NUMBER,
    hist_numeroregistro        NUMBER
);

---Constraints
ALTER TABLE datacred.datamodel_trama_xml_historicoscore ADD CONSTRAINT pk_historicoscore PRIMARY KEY ( hist_id );
ALTER TABLE datacred.datamodel_trama_xml_historicoscore ADD CONSTRAINT fk_historicoscore_trama_xml FOREIGN KEY ( hist_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                         2.-Tabla Analisis de Saldos por Vencer 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_analisis_saldos_por_vencer  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_analisis_saldos_por_vencer (
    aspv_id                    NUMBER DEFAULT datacred.seq_analisis_saldos_por_vencer.nextval NOT NULL,
    aspv_id_tramaxml           NUMBER NOT NULL,
    aspv_numero_identificacion VARCHAR2(13) NOT NULL,
    aspv_periodooperacion      VARCHAR2(30),
    aspv_cantidadoperaciones   NUMBER,
    aspv_saldosporvencer       NUMBER(16, 2),
    aspv_numeroregistro        NUMBER NOT NULL
);

---Constraints
ALTER TABLE datacred.datamodel_trama_xml_analisis_saldos_por_vencer ADD CONSTRAINT pk_analisis_saldos_por_vencer PRIMARY KEY ( aspv_id );
ALTER TABLE datacred.datamodel_trama_xml_analisis_saldos_por_vencer ADD CONSTRAINT fk_analisis_saldos_por_vencer_trama_xml FOREIGN KEY ( aspv_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                         3.-Tabla Resumen Protestos y Morosidades 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_resumen_presto_morosidad  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_resumen_presto_morosidad (
    rpmo_id                     NUMBER DEFAULT datacred.seq_resumen_presto_morosidad.nextval NOT NULL,
    rpmo_id_tramaxml            NUMBER NOT NULL,
    rpmo_numero_identificacion  VARCHAR2(13) NOT NULL,
    rpmo_morosidades            NUMBER,
    rpmo_prestos                NUMBER,
    rpmo_montototalmorosidades  NUMBER(16, 2),
    rpmo_totalnumerooperaciones NUMBER,
    rpmo_numeroregistro         NUMBER NOT NULL
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_resumen_presto_morosidad ADD CONSTRAINT pk_resumen_presto_morosidad PRIMARY KEY ( rpmo_id );
ALTER TABLE datacred.datamodel_trama_xml_resumen_presto_morosidad ADD CONSTRAINT fk_resumen_presto_morosidad_trama_xml FOREIGN KEY ( rpmo_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                           4.-Tabla Historico Acreedores 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_historico_acreedor  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_historico_acreedor (
    hacr_id                    NUMBER DEFAULT datacred.seq_historico_acreedor.nextval NOT NULL,
    hacr_id_tramaxml           NUMBER NOT NULL,
    hacr_numero_identificacion VARCHAR2(13) NOT NULL,
    hacr_retroactivo           VARCHAR2(50),
    hacr_acredores             NUMBER,
    hacr_numeroregistro        NUMBER NOT NULL
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_historico_acreedor ADD CONSTRAINT pk_historico_acreedor PRIMARY KEY ( hacr_id );
ALTER TABLE datacred.datamodel_trama_xml_historico_acreedor ADD CONSTRAINT fk_historico_acreedor_trama_xml FOREIGN KEY ( hacr_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                           5.-Tabla Historico Cuota Estimada 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_historico_cuota_estimada  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_historico_cuota_estimada (
    hces_id                    NUMBER DEFAULT datacred.seq_historico_cuota_estimada.nextval NOT NULL,
    hces_id_tramaxml           NUMBER NOT NULL,
    hces_numero_identificacion VARCHAR2(13) NOT NULL,
    hces_orden                 NUMBER,
    hces_retroactivo           VARCHAR2(100),
    hces_cuotamensual          NUMBER(16, 2),
    hces_numeroregistro        NUMBER NOT NULL
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_historico_cuota_estimada ADD CONSTRAINT pk_historico_cuota_estimada PRIMARY KEY ( hces_id );
ALTER TABLE datacred.datamodel_trama_xml_historico_cuota_estimada ADD CONSTRAINT fk_historico_cuota_estimada_trama_xml FOREIGN KEY ( hces_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                           6.-Tabla Historico Endeudamiento Comercial 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_endeudamiento_comercial  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_endeudamiento_comercial (
    ecom_id                    NUMBER DEFAULT datacred.seq_endeudamiento_comercial.NEXTVAL NOT NULL,
    ecom_id_tramaxml           NUMBER NOT NULL,
    ecom_numero_identificacion VARCHAR2(13) NOT NULL,
    ecom_retroactivo           VARCHAR2(100),
    ecom_saldototal            NUMBER(16, 2),
    ecom_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_endeudamiento_comercial ADD CONSTRAINT pk_endeudamiento_comercial PRIMARY KEY ( ecom_id );
ALTER TABLE datacred.datamodel_trama_xml_endeudamiento_comercial ADD CONSTRAINT fk_endeudamiento_comercial_trama_xml FOREIGN KEY ( ecom_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                           7.-Tabla Historico Endeudamiento Financiero 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_endeudamiento_financiero  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_endeudamiento_financiero (
    efin_id                    NUMBER DEFAULT datacred.seq_endeudamiento_financiero.NEXTVAL NOT NULL,
    efin_id_tramaxml           NUMBER NOT NULL,
    efin_numero_identificacion VARCHAR2(13) NOT NULL,
    efin_retroactivo           VARCHAR2(100),
    efin_saldototal            NUMBER(16, 2),
    efin_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_endeudamiento_financiero ADD CONSTRAINT pk_endeudamiento_financiero PRIMARY KEY ( efin_id );
ALTER TABLE datacred.datamodel_trama_xml_endeudamiento_financiero ADD CONSTRAINT fk_endeudamiento_financiero_trama_xml FOREIGN KEY ( efin_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                           8.-Tabla Historico Vencidos Comercial 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_vencido_comercial  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_vencido_comercial (
    vcom_id                    NUMBER DEFAULT datacred.seq_vencido_comercial.NEXTVAL NOT NULL,
    vcom_id_tramaxml           NUMBER NOT NULL,
    vcom_numero_identificacion VARCHAR2(13) NOT NULL,
    vcom_retroactivo           VARCHAR2(100),
    vcom_saldovencido          NUMBER(16, 2),
    vcom_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_vencido_comercial ADD CONSTRAINT pk_vencido_comercial PRIMARY KEY ( vcom_id );
ALTER TABLE datacred.datamodel_trama_xml_vencido_comercial ADD CONSTRAINT fk_vencido_comercial_trama_xml FOREIGN KEY ( vcom_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                           9.-Tabla Historico Vencidos Financiero 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_vencido_financiero  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_vencido_financiero (
    vfin_id                    NUMBER DEFAULT datacred.seq_vencido_financiero.NEXTVAL NOT NULL,
    vfin_id_tramaxml           NUMBER NOT NULL,
    vfin_numero_identificacion VARCHAR2(13) NOT NULL,
    vfin_retroactivo           VARCHAR2(100),
    vfin_saldovencido          NUMBER(16, 2),
    vfin_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_vencido_financiero ADD CONSTRAINT pk_vencido_financiero PRIMARY KEY ( vfin_id );
ALTER TABLE datacred.datamodel_trama_xml_vencido_financiero ADD CONSTRAINT fk_vencido_financiero_trama_xml FOREIGN KEY ( vfin_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                                10.-Tabla Informacion SRI 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_informacion_sri  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_informacion_sri (
    isri_id                        NUMBER DEFAULT datacred.seq_informacion_sri.NEXTVAL NOT NULL,
    isri_id_tramaxml               NUMBER NOT NULL,
    isri_numero_identificacion     VARCHAR2(13) NOT NULL,
    isri_nombre                    VARCHAR2(500),
    isri_actividad                 VARCHAR2(500),
    isri_ruc                       VARCHAR2(13),
    isri_direccion                 VARCHAR2(370),
    isri_estadocontribuyente       VARCHAR2(20),
    isri_clasecontribuyente        VARCHAR2(20),
    isri_codigociiu                VARCHAR2(20),
    isri_fechainicioactividades    DATE,
    isri_fechasuspensiondefinitiva DATE,
    isri_numeroestablecimiento     NUMBER,
    isri_obligado                  VARCHAR2(1),
    isri_nombrefantasiacomercial   VARCHAR2(500),
    isri_numeroregistro            NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_informacion_sri ADD CONSTRAINT pk_informacion_sri PRIMARY KEY ( isri_id );
ALTER TABLE datacred.datamodel_trama_xml_informacion_sri ADD CONSTRAINT fk_informacion_sri_trama_xml FOREIGN KEY ( isri_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                            11.-Tabla Datos Resumen Informe 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_datos_resumen_informe  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_datos_resumen_informe (
    drin_id                    NUMBER DEFAULT datacred.seq_datos_resumen_informe.NEXTVAL NOT NULL,
    drin_id_tramaxml           NUMBER NOT NULL,
    drin_numero_identificacion VARCHAR2(13) NOT NULL,
    drin_montototalopeimpagos  NUMBER(16, 2),
    drin_numtotalopeimpagos    NUMBER,
    drin_tipo                  VARCHAR2(50),
    drin_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_datos_resumen_informe ADD CONSTRAINT pk_datos_resumen_informe PRIMARY KEY ( drin_id );
ALTER TABLE datacred.datamodel_trama_xml_datos_resumen_informe ADD CONSTRAINT fk_datos_resumen_informe_trama_xml FOREIGN KEY ( drin_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                             12.-Tabla IdentificacionConsultada
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_identificacion_consultada  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_identificacion_consultada (
    icon_id                             NUMBER DEFAULT datacred.seq_identificacion_consultada.NEXTVAL NOT NULL,
    icon_id_tramaxml                    NUMBER NOT NULL,
    icon_numero_identificacion          VARCHAR2(13) NOT NULL,
    icon_nombresujeto                   VARCHAR2(200),
    icon_tipodocumentodobleinfo         VARCHAR2(1),
    icon_numero_identificaciondobleinfo VARCHAR2(13),
    icon_numeroregistro                 NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_identificacion_consultada ADD CONSTRAINT pk_identificacion_consultada PRIMARY KEY ( icon_id );
ALTER TABLE datacred.datamodel_trama_xml_identificacion_consultada ADD CONSTRAINT fk_identificacion_consultada_trama_xml FOREIGN KEY ( icon_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                                13.-Tabla PersonasInhabilitadas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_persona_inhabilitada  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_persona_inhabilitada (
    pinh_id                    NUMBER DEFAULT datacred.seq_persona_inhabilitada.NEXTVAL NOT NULL,
    pinh_id_tramaxml           NUMBER NOT NULL,
    pinh_numero_identificacion VARCHAR2(13) NOT NULL,
    pinh_numerodocumentoinv    VARCHAR2(13),
    pinh_nombresujetoinv       VARCHAR2(80),
    pinh_fechainhabilitacion   DATE,
    pinh_tiempoinhabilitacion  NUMBER,
    pinh_accion                VARCHAR2(100),
    pinh_motivoinv             VARCHAR2(200),
    pinh_codigoinhabilitado    VARCHAR2(2),
    pinh_numeroprotestos       NUMBER,
    pinh_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_persona_inhabilitada ADD CONSTRAINT pk_persona_inhabilitada PRIMARY KEY ( pinh_id );
ALTER TABLE datacred.datamodel_trama_xml_persona_inhabilitada ADD CONSTRAINT fk_persona_inhabilitada_trama_xml FOREIGN KEY ( pinh_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                                14.-Tabla Deuda reportada por RFR 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_deuda_reportada_rfr  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_deuda_reportada_rfr (
    drep_id                    NUMBER DEFAULT datacred.seq_deuda_reportada_rfr.NEXTVAL NOT NULL,
    drep_id_tramaxml           NUMBER NOT NULL,
    drep_numero_identificacion VARCHAR2(13) NOT NULL,
    drep_fechacorte            DATE,
    drep_institucion           VARCHAR2(200),
    drep_tipodeudor            VARCHAR2(15),
    drep_codtipocreditoinv     VARCHAR2(1),
    drep_tipocredito           VARCHAR2(20),
    drep_calificacion          VARCHAR2(1),
    drep_porvencer             NUMBER(15, 2),
    drep_nodevengaint          NUMBER(15, 2),
    drep_vencido               NUMBER(15, 2),
    drep_demandajudicial       NUMBER(15, 2),
    drep_carteracastigada      NUMBER(15, 2),
    drep_total                 NUMBER(15, 2),
    drep_diasvencido           NUMBER,
    drep_mayorplazovencidoinv  VARCHAR2(20),
    drep_saldototalinv         NUMBER(15, 2),
    drep_codtipodeudorinv      VARCHAR2(1),
    drep_numerodocumentoinv    VARCHAR2(13),
    drep_nombresujetoinv       VARCHAR2(150),
    drep_codigoinstitucioninv  NUMBER,
    drep_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_deuda_reportada_rfr ADD CONSTRAINT pk_deuda_reportada_rfr PRIMARY KEY ( drep_id );
ALTER TABLE datacred.datamodel_trama_xml_deuda_reportada_rfr ADD CONSTRAINT fk_deuda_reportada_rfr_trama_xml FOREIGN KEY ( drep_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                            15.-Tabla Mantiene historial crediticio desde
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_historial_crediticio  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_historial_crediticio (
    hcre_id                    NUMBER DEFAULT datacred.seq_historial_crediticio.NEXTVAL NOT NULL,
    hcre_id_tramaxml           NUMBER NOT NULL,
    hcre_numero_identificacion VARCHAR2(13) NOT NULL,
    hcre_titulo                VARCHAR2(50),
    hcre_primerafecha          DATE,
    hcre_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_historial_crediticio ADD CONSTRAINT pk_historial_crediticio PRIMARY KEY ( hcre_id );
ALTER TABLE datacred.datamodel_trama_xml_historial_crediticio ADD CONSTRAINT fk_historial_crediticio_trama_xml FOREIGN KEY ( hcre_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                    16.-Tabla Identificador perfil riesgo directo desde 20051
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_perfil_riesgo_20051  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_perfil_riesgo_20051 (
    prie_id                    NUMBER DEFAULT datacred.seq_perfil_riesgo_20051.NEXTVAL NOT NULL,
    prie_id_tramaxml           NUMBER NOT NULL,
    prie_numero_identificacion VARCHAR2(13) NOT NULL,
    prie_indicador             VARCHAR2(30),
    prie_valor                 VARCHAR2(4000),
    prie_fecha                 DATE,
    prie_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_perfil_riesgo_20051 ADD CONSTRAINT pk_perfil_riesgo_20051 PRIMARY KEY ( prie_id );
ALTER TABLE datacred.datamodel_trama_xml_perfil_riesgo_20051 ADD CONSTRAINT fk_perfil_riesgo_20051_trama_xml FOREIGN KEY ( prie_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                     17.-Tabla Identificador perfil riesgo directo 6 meses2
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_per_riesgo_directo_6meses  INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_per_riesgo_directo_6meses (
    prdi_id                    NUMBER DEFAULT datacred.seq_per_riesgo_directo_6meses.NEXTVAL NOT NULL,
    prdi_id_tramaxml           NUMBER NOT NULL,
    prdi_numero_identificacion VARCHAR2(13) NOT NULL,
    prdi_indicador             VARCHAR2(30),
    prdi_valor                 VARCHAR2(4000),
    prdi_fecha                 DATE,
    prdi_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_per_riesgo_directo_6meses ADD CONSTRAINT pk_per_riesgo_directo_6meses PRIMARY KEY ( prdi_id );
ALTER TABLE datacred.datamodel_trama_xml_per_riesgo_directo_6meses ADD CONSTRAINT fk_per_riesgo_directo_6meses_trama_xml FOREIGN KEY ( prdi_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                        18.-Tabla Entidades que han consultado
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_entidad_consulta INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_entidad_consulta (
    econ_id                    NUMBER DEFAULT datacred.seq_entidad_consulta.NEXTVAL NOT NULL,
    econ_id_tramaxml           NUMBER NOT NULL,
    econ_numero_identificacion VARCHAR2(13) NOT NULL,
    econ_nombrecliente         VARCHAR2(100),
    econ_mes1                  VARCHAR2(10),
    econ_mes2                  VARCHAR2(10),
    econ_mes3                  VARCHAR2(10),
    econ_mes4                  VARCHAR2(10),
    econ_mes5                  VARCHAR2(10),
    econ_mes6                  VARCHAR2(10),
    econ_mes7                  VARCHAR2(10),
    econ_mes8                  VARCHAR2(10),
    econ_mes9                  VARCHAR2(10),
    econ_mes10                 VARCHAR2(10),
    econ_mes11                 VARCHAR2(10),
    econ_mes12                 VARCHAR2(10),
    econ_resultadainv          VARCHAR2(1),
    econ_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_entidad_consulta ADD CONSTRAINT pk_entidad_consulta PRIMARY KEY ( econ_id );
ALTER TABLE datacred.datamodel_trama_xml_entidad_consulta ADD CONSTRAINT fk_entidad_consulta_trama_xml FOREIGN KEY ( econ_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                            19.-Tabla Recursivo Detalle distribucion endeudamiento Educativo 3600
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_det_endeudamiento_educativo INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_det_endeudamiento_educativo (
    deed_id                     NUMBER DEFAULT datacred.seq_det_endeudamiento_educativo.NEXTVAL NOT NULL,
    deed_id_tramaxml            NUMBER NOT NULL,
    deed_numero_identificacion  VARCHAR2(13) NOT NULL,
    deed_fechacorte             DATE,
    deed_fechacorteparam        DATE,
    deed_codigoinstitucionparam NUMBER,
    deed_institucion            VARCHAR2(100),
    deed_tipocreditoparam       VARCHAR2(1),
    deed_tipocredito            VARCHAR2(50),
    deed_saldodeuda             NUMBER(15, 2),
    deed_demandajudicial        NUMBER(15, 2),
    deed_carteracastigada       NUMBER(15, 2),
    deed_titular                NUMBER(15, 2),
    deed_garante                NUMBER(15, 2),
    deed_codeudor               NUMBER(15, 2),
    deed_tarjetacredito         NUMBER(15, 2),
    deed_acuerdoconcordatorio   VARCHAR2(1),
    deed_detalle                VARCHAR2(3),
    deed_resaltadainv           VARCHAR2(1),
    deed_opcion                 VARCHAR2(100),
    deed_opcionparam            VARCHAR2(100),
    deed_numeroregistro         NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_det_endeudamiento_educativo ADD CONSTRAINT pk_det_endeudamiento_educativo PRIMARY KEY ( deed_id );
ALTER TABLE datacred.datamodel_trama_xml_det_endeudamiento_educativo ADD CONSTRAINT fk_det_endeudamiento_educativo_trama_xml FOREIGN KEY ( deed_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                20.-Tabla Recursivo Composicion estructura de vencimiento
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_comp_estructura_vencimiento INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_comp_estructura_vencimiento (
    ceve_id                     NUMBER DEFAULT datacred.seq_comp_estructura_vencimiento.NEXTVAL NOT NULL,
    ceve_id_tramaxml            NUMBER NOT NULL,
    ceve_numero_identificacion  VARCHAR2(13) NOT NULL,
    ceve_fechacorte             DATE,
    ceve_institucion            VARCHAR2(200),
    ceve_porvencer              NUMBER(15, 2),
    ceve_vencido                NUMBER(15, 2),
    ceve_nodevengaint           NUMBER(15, 2),
    ceve_saldodeuda             NUMBER(15, 2),
    ceve_demandajudicial        NUMBER(15, 2),
    ceve_carteracastigada       NUMBER(15, 2),
    ceve_codigoinstitucionparam NUMBER(15, 2),
    ceve_acuerdoconcordatorio   VARCHAR2(10),
    ceve_institucionparam       VARCHAR2(200),
    ceve_opcion                 VARCHAR2(5),
    ceve_opcionparam            VARCHAR2(5),
    ceve_numeroregistro         NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_comp_estructura_vencimiento ADD CONSTRAINT pk_comp_estructura_vencimiento PRIMARY KEY ( ceve_id );
ALTER TABLE datacred.datamodel_trama_xml_comp_estructura_vencimiento ADD CONSTRAINT fk_comp_estructura_vencimiento_trama_xml FOREIGN KEY ( ceve_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                         21.-Tabla Recursivo deuda historica 3601
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_recursivo_deuda_historica INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_recursivo_deuda_historica (
    rdhi_id                    NUMBER DEFAULT datacred.seq_recursivo_deuda_historica.NEXTVAL NOT NULL,
    rdhi_id_tramaxml           NUMBER NOT NULL,
    rdhi_numero_identificacion VARCHAR2(13) NOT NULL,
    rdhi_fechacorte            DATE,
    rdhi_fechacorteparam       DATE,
    rdhi_porvencer             NUMBER(15, 2),
    rdhi_nodevengaint          NUMBER(15, 2),
    rdhi_vencido0a1            NUMBER(15, 2),
    rdhi_vencido1a2            NUMBER(15, 2),
    rdhi_vencido2a3            NUMBER(15, 2),
    rdhi_vencido3a6            NUMBER(15, 2),
    rdhi_vencido6a9            NUMBER(15, 2),
    rdhi_vencido9a12           NUMBER(15, 2),
    rdhi_vencido12a24          NUMBER(15, 2),
    rdhi_vencido24             NUMBER(15, 2),
    rdhi_vencido36             NUMBER(15, 2),
    rdhi_demandajudicial       NUMBER(15, 2),
    rdhi_carteracastigada      NUMBER(15, 2),
    rdhi_saldodeuda            NUMBER(15, 2),
    rdhi_tipodeudaparam        VARCHAR2(40),
    rdhi_opcion                VARCHAR2(100),
    rdhi_opcionparam           VARCHAR2(100),
    rdhi_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_recursivo_deuda_historica ADD CONSTRAINT pk_recursivo_deuda_historica PRIMARY KEY ( rdhi_id );
ALTER TABLE datacred.datamodel_trama_xml_recursivo_deuda_historica ADD CONSTRAINT fk_recursivo_deuda_historica_trama_xml FOREIGN KEY ( rdhi_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                22.-Tabla Creditos otorgados 12 ultimos meses Educativo 3600
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_credito_educativo INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_credito_educativo (
    cedu_id                    NUMBER DEFAULT datacred.seq_credito_educativo.NEXTVAL NOT NULL,
    cedu_id_tramaxml           NUMBER NOT NULL,
    cedu_numero_identificacion VARCHAR2(13) NOT NULL,
    cedu_codigoinstitucioninv  VARCHAR2(10),
    cedu_institucion           VARCHAR2(60),
    cedu_estadooprecion        VARCHAR2(40),
    cedu_tipocredito           VARCHAR2(25),
    cedu_valoroperacion        NUMBER(15, 2),
    cedu_titular               NUMBER(15, 2),
    cedu_codeudor              NUMBER(15, 2),
    cedu_garante               NUMBER(15, 2),
    cedu_fechaconcesion        DATE,
    cedu_fechavencimiento      DATE,
    cedu_codestadoopinv        VARCHAR2(1),
    cedu_codtipocreditoinv     VARCHAR2(2),
    cedu_codtipodeudorinv      VARCHAR2(1),
    cedu_codcalificacioninv    VARCHAR2(1),
    cedu_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_credito_educativo ADD CONSTRAINT pk_credito_educativo PRIMARY KEY ( cedu_id );
ALTER TABLE datacred.datamodel_trama_xml_credito_educativo ADD CONSTRAINT fk_credito_educativo_trama_xml FOREIGN KEY ( cedu_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                  23.-Tabla Tarjetas de credito anuladas por mal manejo
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_tarjeta_credito_anulada INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_tarjeta_credito_anulada (
    tcan_id                    NUMBER DEFAULT datacred.seq_tarjeta_credito_anulada.NEXTVAL NOT NULL,
    tcan_id_tramaxml           NUMBER NOT NULL,
    tcan_numero_identificacion VARCHAR2(13) NOT NULL,
    tcan_institucion           VARCHAR2(60),
    tcan_fechacorte            DATE,
    tcan_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_tarjeta_credito_anulada ADD CONSTRAINT pk_tarjeta_credito_anulada PRIMARY KEY ( tcan_id );
ALTER TABLE datacred.datamodel_trama_xml_tarjeta_credito_anulada ADD CONSTRAINT fk_tarjeta_credito_anulada_trama_xml FOREIGN KEY ( tcan_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                     24.-Tabla Ultimas 10 operaciones canceladas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_ultima_operacion_cancelada INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_ultima_operacion_cancelada (
    uoca_id                     NUMBER DEFAULT datacred.seq_ultima_operacion_cancelada.NEXTVAL NOT NULL,
    uoca_id_tramaxml            NUMBER NOT NULL,
    uoca_numero_identificacion  VARCHAR2(13) NOT NULL,
    uoca_codigoinstitucioninv   NUMBER(15, 2),
    uoca_institucion            VARCHAR2(60),
    uoca_numerooperaciones      VARCHAR2(22),
    uoca_valororiginal          NUMBER(15, 2),
    uoca_codformacancelacioninv VARCHAR2(2),
    uoca_formacancelacion       VARCHAR2(40),
    uoca_fechacancelacion       DATE,
    uoca_numeroregistro         NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_ultima_operacion_cancelada ADD CONSTRAINT pk_ultima_operacion_cancelada PRIMARY KEY ( uoca_id );
ALTER TABLE datacred.datamodel_trama_xml_ultima_operacion_cancelada ADD CONSTRAINT fk_ultima_operacion_cancelada_trama_xml FOREIGN KEY ( uoca_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                            25.-Tabla Recursivo Garantias personales codeudores operaciones vigentes
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_garantia_personal_codeudor INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_garantia_personal_codeudor (
    gpco_id                          NUMBER DEFAULT datacred.seq_garantia_personal_codeudor.NEXTVAL NOT NULL,
    gpco_id_tramaxml                 NUMBER NOT NULL,
    gpco_numero_identificacion       VARCHAR2(13) NOT NULL,
    gpco_tipodeudor                  VARCHAR2(60),
    gpco_nombretitular               VARCHAR2(300),
    gpco_identificaciontitular       VARCHAR2(13),
    gpco_numerooperacion             VARCHAR2(22),
    gpco_institucion                 VARCHAR2(60),
    gpco_deudatotal                  NUMBER(15, 2),
    gpco_codigoinstitucionparam      NUMBER(15, 2),
    gpco_operacionparam              VARCHAR2(22),
    gpco_codigotipodeudorparam       VARCHAR2(1),
    gpco_tipodocumentotitularparam   VARCHAR2(1),
    gpco_numerodocumentotitularparam VARCHAR2(13),
    gpco_fechacorteparam             DATE,
    gpco_numeroregistro              NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_garantia_personal_codeudor ADD CONSTRAINT pk_garantia_personal_codeudor PRIMARY KEY ( gpco_id );
ALTER TABLE datacred.datamodel_trama_xml_garantia_personal_codeudor ADD CONSTRAINT fk_garantia_personal_codeudor_trama_xml FOREIGN KEY ( gpco_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                 26.-Tabla Vinculaciones a Instituciones Financieras
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_vinculacion_inst_financiera INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_vinculacion_inst_financiera (
    vifi_id                    NUMBER DEFAULT datacred.seq_vinculacion_inst_financiera.NEXTVAL NOT NULL,
    vifi_id_tramaxml           NUMBER NOT NULL,
    vifi_numero_identificacion VARCHAR2(13) NOT NULL,
    vifi_codigoinstitucioninv  NUMBER(15, 2),
    vifi_institucion           VARCHAR2(60),
    vifi_vinculacion           VARCHAR2(30),
    vifi_causal                VARCHAR2(200),
    vifi_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_vinculacion_inst_financiera ADD CONSTRAINT pk_vinculacion_inst_financiera PRIMARY KEY ( vifi_id );
ALTER TABLE datacred.datamodel_trama_xml_vinculacion_inst_financiera ADD CONSTRAINT fk_vinculacion_inst_financiera_trama_xml FOREIGN KEY ( vifi_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                      27.-Tabla Analisis detalle del vencido
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_analisis_detalle_vencido INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_analisis_detalle_vencido (
    adve_id                    NUMBER DEFAULT datacred.seq_analisis_detalle_vencido.NEXTVAL NOT NULL,
    adve_id_tramaxml           NUMBER NOT NULL,
    adve_numero_identificacion VARCHAR2(13) NOT NULL,
    adve_fechacorte            DATE,
    adve_codigoinstitucioninv  VARCHAR2(5),
    adve_institucion           VARCHAR2(200),
    adve_vencido0a1            NUMBER(15, 2),
    adve_vencido1a2            NUMBER(15, 2),
    adve_vencido2a3            NUMBER(15, 2),
    adve_vencido3a6            NUMBER(15, 2),
    adve_vencido6a9            NUMBER(15, 2),
    adve_vencido9a12           NUMBER(15, 2),
    adve_vencido12a24          NUMBER(15, 2),
    adve_vencido24a36          NUMBER(15, 2),
    adve_vencido36             NUMBER(15, 2),
    adve_demandajudicial       NUMBER(15, 2),
    adve_carteracastigada      NUMBER(15, 2),
    adve_nodevengainteresesinv NUMBER(15, 2),
    adve_totalvencidoinv       NUMBER(15, 2),
    adve_acuerdoconcordato     VARCHAR2(1),
    adve_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_analisis_detalle_vencido ADD CONSTRAINT pk_analisis_detalle_vencido PRIMARY KEY ( adve_id );
ALTER TABLE datacred.datamodel_trama_xml_analisis_detalle_vencido ADD CONSTRAINT fk_analisis_detalle_vencido_trama_xml FOREIGN KEY ( adve_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                    28.-Tabla Analisis saldos por vencer sistema financiero
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_saldo_por_vencer_sis_fin INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_saldo_por_vencer_sis_fin (
    svsf_id                    NUMBER DEFAULT datacred.seq_saldo_por_vencer_sis_fin.NEXTVAL NOT NULL,
    svsf_id_tramaxml           NUMBER NOT NULL,
    svsf_numero_identificacion VARCHAR2(13) NOT NULL,
    svsf_fechacorte            DATE,
    svsf_institucion           VARCHAR2(60),
    svsf_codigoinstitucioninv  NUMBER(15, 2),
    svsf_totalporvencer        NUMBER(15, 2),
    svsf_porvencer0a1          NUMBER(15, 2),
    svsf_porvencer1a3          NUMBER(15, 2),
    svsf_porvencer3a6          NUMBER(15, 2),
    svsf_porvencer6a12         NUMBER(15, 2),
    svsf_porvencer12           NUMBER(15, 2),
    svsf_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_saldo_por_vencer_sis_fin ADD CONSTRAINT pk_saldo_por_vencer_sis_fin PRIMARY KEY ( svsf_id );
ALTER TABLE datacred.datamodel_trama_xml_saldo_por_vencer_sis_fin ADD CONSTRAINT fk_saldo_por_vencer_sis_fin_trama_xml FOREIGN KEY ( svsf_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                    29.-Tabla Contribuyente especial: Esta informacion ya no es proporcionada por la SBS
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_contribuyente_especial INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_contribuyente_especial (
    cesp_id                    NUMBER DEFAULT datacred.seq_contribuyente_especial.NEXTVAL NOT NULL,
    cesp_id_tramaxml           NUMBER NOT NULL,
    cesp_numero_identificacion VARCHAR2(13) NOT NULL,
    cesp_nombresujeto          VARCHAR2(100),
    cesp_provincia             VARCHAR2(40),
    cesp_fechanotificacion     VARCHAR2(10),
    cesp_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_contribuyente_especial ADD CONSTRAINT pk_contribuyente_especial PRIMARY KEY ( cesp_id );
ALTER TABLE datacred.datamodel_trama_xml_contribuyente_especial ADD CONSTRAINT fk_contribuyente_especial_trama_xml FOREIGN KEY ( cesp_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                               30.-Tabla WSO Graficar Evolucion Deuda 3 Sistemas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_grafico_evolucion_deuda INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_grafico_evolucion_deuda (
    gede_id                    NUMBER DEFAULT datacred.seq_grafico_evolucion_deuda.NEXTVAL NOT NULL,
    gede_id_tramaxml           NUMBER NOT NULL,
    gede_numero_identificacion VARCHAR2(13) NOT NULL,
    gede_fechacorte            DATE,
    gede_total                 NUMBER(15, 2),
    gede_vencidos              NUMBER(15, 2),
    gede_opcion                VARCHAR2(5),
    gede_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_grafico_evolucion_deuda ADD CONSTRAINT pk_grafico_evolucion_deuda PRIMARY KEY ( gede_id );
ALTER TABLE datacred.datamodel_trama_xml_grafico_evolucion_deuda ADD CONSTRAINT fk_grafico_evolucion_deuda_trama_xml FOREIGN KEY ( gede_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                            31.-Tabla Información posterior a Fecha de Corte - Operaciones Canceladas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_info_operacion_cancelada INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_info_operacion_cancelada (
    ioca_id                    NUMBER DEFAULT datacred.seq_info_operacion_cancelada.NEXTVAL NOT NULL,
    ioca_id_tramaxml           NUMBER NOT NULL,
    ioca_numero_identificacion VARCHAR2(13) NOT NULL,
    ioca_fechacorte            DATE,
    ioca_institucion           VARCHAR2(60),
    ioca_numerooperacion       VARCHAR2(22),
    ioca_fechacancelacion      DATE,
    ioca_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_info_operacion_cancelada ADD CONSTRAINT pk_info_operacion_cancelada PRIMARY KEY ( ioca_id );
ALTER TABLE datacred.datamodel_trama_xml_info_operacion_cancelada ADD CONSTRAINT fk_info_operacion_cancelada_trama_xml FOREIGN KEY ( ioca_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                            32.-Tabla Información posterior a Fecha de Corte - Tarjetas Canceladas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_info_tarjeta_cancelada INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_info_tarjeta_cancelada (
    itca_id                    NUMBER DEFAULT datacred.seq_info_tarjeta_cancelada.NEXTVAL NOT NULL,
    itca_id_tramaxml           NUMBER NOT NULL,
    itca_numero_identificacion VARCHAR2(13) NOT NULL,
    itca_fechacorte            DATE,
    itca_institucion           VARCHAR2(60),
    itca_numerotarjeta         VARCHAR2(22),
    itca_fechacancelacion      DATE,
    itca_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_info_tarjeta_cancelada ADD CONSTRAINT pk_info_tarjeta_cancelada PRIMARY KEY ( itca_id );
ALTER TABLE datacred.datamodel_trama_xml_info_tarjeta_cancelada ADD CONSTRAINT fk_info_tarjeta_cancelada_trama_xml FOREIGN KEY ( itca_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                          33.-Tabla Sujeto Al Dia Infocom
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_sujeto_al_dia_infocom INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_sujeto_al_dia_infocom (
    sadi_id                    NUMBER DEFAULT datacred.seq_sujeto_al_dia_infocom.NEXTVAL NOT NULL,
    sadi_id_tramaxml           NUMBER NOT NULL,
    sadi_numero_identificacion VARCHAR2(13) NOT NULL,
    sadi_institucion           VARCHAR2(109),
    sadi_fechacorte            VARCHAR2(10),
    sadi_mensaje               VARCHAR2(27),
    sadi_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_sujeto_al_dia_infocom ADD CONSTRAINT pk_sujeto_al_dia_infocom PRIMARY KEY ( sadi_id );
ALTER TABLE datacred.datamodel_trama_xml_sujeto_al_dia_infocom ADD CONSTRAINT fk_sujeto_al_dia_infocom_trama_xml FOREIGN KEY ( sadi_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                          34.-Tabla MensajeTieneOpEnIfisLiquidadas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_msjtieneopenifisliquidada INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_msjtieneopenifisliquidada (
    ifil_id                    NUMBER DEFAULT datacred.seq_msjtieneopenifisliquidada.NEXTVAL NOT NULL,
    ifil_id_tramaxml           NUMBER NOT NULL,
    ifil_numero_identificacion VARCHAR2(13) NOT NULL,
    ifil_column1               VARCHAR2(310),
    ifil_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_msjtieneopenifisliquidada ADD CONSTRAINT pk_msjtieneopenifisliquidada PRIMARY KEY ( ifil_id );
ALTER TABLE datacred.datamodel_trama_xml_msjtieneopenifisliquidada ADD CONSTRAINT fk_msjtieneopenifisliquidada_trama_xml FOREIGN KEY ( ifil_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*--------------------------------------------------------------------------------------------------------------------------
                                                 35.-Tabla Score V4_V10
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_score_v4_v10 INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_score_v4_v10 (
    s410_id                    NUMBER DEFAULT datacred.seq_score_v4_v10.NEXTVAL NOT NULL,
    s410_id_tramaxml           NUMBER NOT NULL,
    s410_numero_identificacion VARCHAR2(13) NOT NULL,
    s410_score                 NUMBER,
    s410_totalacum             NUMBER,
    s410_tasademalosacum       NUMBER(15, 2),
    s410_scoremin              NUMBER(15, 2),
    s410_scoremax              NUMBER(15, 2),
    s410_fechainicial          DATE,
    s410_fechafinal            DATE,
    s410_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_score_v4_v10 ADD CONSTRAINT pk_score_v4_v10 PRIMARY KEY ( s410_id );
ALTER TABLE datacred.datamodel_trama_xml_score_v4_v10 ADD CONSTRAINT fk_score_v4_v10_trama_xml FOREIGN KEY ( s410_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );
----Comentarios coopcrea.analisis_reglas_productos
COMMENT ON COLUMN datacred.datamodel_trama_xml_score_v4_v10.s410_score IS 'Puntaje score calculado por formula v4';

/*--------------------------------------------------------------------------------------------------------------------------
                                                 36.-Tabla Reclamo Sujeto
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_reclamo_sujeto INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_reclamo_sujeto (
    rsuj_id                    NUMBER DEFAULT datacred.seq_reclamo_sujeto.NEXTVAL NOT NULL,
    rsuj_id_tramaxml           NUMBER NOT NULL,
    rsuj_numero_identificacion VARCHAR2(13) NOT NULL,
    rsuj_column1               VARCHAR2(597),
    rsuj_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_reclamo_sujeto ADD CONSTRAINT pk_reclamo_sujeto PRIMARY KEY ( rsuj_id );
ALTER TABLE datacred.datamodel_trama_xml_reclamo_sujeto ADD CONSTRAINT fk_reclamo_sujeto_trama_xml FOREIGN KEY ( rsuj_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );
----Comentarios coopcrea.analisis_reglas_productos
COMMENT ON COLUMN datacred.datamodel_trama_xml_reclamo_sujeto.rsuj_column1 IS 'Mensaje del reclamo realizado por el sujeto';

/*--------------------------------------------------------------------------------------------------------------------------
                                    37.-Tabla Deuda reportada por INFOCOM (excluyendo IESS)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_deuda_reportada_infocom INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_deuda_reportada_infocom (
    drin_id                       NUMBER DEFAULT datacred.seq_deuda_reportada_infocom.NEXTVAL NOT NULL,
    drin_id_tramaxml              NUMBER NOT NULL,
    drin_numero_identificacion    VARCHAR2(13) NOT NULL,
    drin_institucion              VARCHAR2(200),
    drin_fechacorte               DATE,
    drin_tipodeudor               VARCHAR2(15),
    drin_total                    NUMBER(15, 2),
    drin_porvencer                NUMBER(15, 2),
    drin_nodevengaintinv          NUMBER(15, 2),
    drin_vencido                  NUMBER(15, 2),
    drin_demandajudicial          NUMBER(15, 2),
    drin_carteracastigada         NUMBER(15, 2),
    drin_diasvencido              NUMBER,
    drin_codigoinstitucioninv     NUMBER,
    drin_codtipodeudorinv         VARCHAR2(1),
    drin_numero_identificacioninv VARCHAR2(13),
    drin_nombresujetoinv          VARCHAR2(150),
    drin_numeroregistro           NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_deuda_reportada_infocom ADD CONSTRAINT pk_deuda_reportada_infocom PRIMARY KEY ( drin_id );
ALTER TABLE datacred.datamodel_trama_xml_deuda_reportada_infocom ADD CONSTRAINT fk_deuda_reportada_infocom_trama_xml FOREIGN KEY ( drin_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
          38.-Tabla Deuda Refinanciada Infocom: Actualmente el sistema comercial no nos entrega esta informacion
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_deuda_refinanciada_infocom INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_deuda_refinanciada_infocom (
    refi_id                    NUMBER DEFAULT datacred.seq_deuda_refinanciada_infocom.NEXTVAL NOT NULL,
    refi_id_tramaxml           NUMBER NOT NULL,
    refi_numero_identificacion VARCHAR2(13) NOT NULL,
    refi_institucion           VARCHAR2(80),
    refi_fecha                 VARCHAR2(10),
    refi_observacion           VARCHAR2(30),
    refi_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_deuda_refinanciada_infocom ADD CONSTRAINT pk_deuda_refinanciada_infocom PRIMARY KEY ( refi_id );
ALTER TABLE datacred.datamodel_trama_xml_deuda_refinanciada_infocom ADD CONSTRAINT fk_deuda_refinanciada_infocom_trama_xml FOREIGN KEY ( refi_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
39.-Tabla Deuda reportada por Seguridad Social: Segmento no envia informacion, ya que el IESS no esta reportando actualmente
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_deuda_seguridad_social INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_deuda_seguridad_social (
    dsso_id                     NUMBER DEFAULT datacred.seq_deuda_seguridad_social.NEXTVAL NOT NULL,
    dsso_id_tramaxml            NUMBER NOT NULL,
    dsso_numero_identificacion  VARCHAR2(13) NOT NULL,
    dsso_institucion            VARCHAR2(80),
    dsso_fechacorte             DATE,
    dsso_tipodeudor             VARCHAR2(65),
    dsso_tipocredito            VARCHAR2(25),
    dsso_cupomontooriginal      NUMBER(15, 2),
    dsso_fechaapertura          VARCHAR2(20),
    dsso_fechavencimiento       VARCHAR2(20),
    dsso_causalvinculacion      VARCHAR2(30),
    dsso_calificacion           VARCHAR2(1),
    dsso_calificacionhomologada VARCHAR2(1),
    dsso_totalvencer            NUMBER(15, 2),
    dsso_nodevengaint           NUMBER(15, 2),
    dsso_totalvencido           NUMBER(15, 2),
    dsso_demandajudicial        NUMBER(15, 2),
    dsso_carteracastigada       NUMBER(15, 2),
    dsso_saldodeuda             NUMBER(15, 2),
    dsso_acuerdoconcordato      VARCHAR2(1),
    dsso_cuotamensual           NUMBER(15, 2),
    dsso_numeroregistro         NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_deuda_seguridad_social ADD CONSTRAINT pk_deuda_seguridad_social PRIMARY KEY ( dsso_id );
ALTER TABLE datacred.datamodel_trama_xml_deuda_seguridad_social ADD CONSTRAINT fk_deuda_seguridad_social_trama_xml FOREIGN KEY ( dsso_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
     40.-Tabla Informacion SBS-BIESS (Segmento no envia informacion, ya que el IESS no esta reportando actualmente)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_informacion_sbs_biess INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_informacion_sbs_biess (
    isbi_id                    NUMBER DEFAULT datacred.seq_informacion_sbs_biess.NEXTVAL NOT NULL,
    isbi_id_tramaxml           NUMBER NOT NULL,
    isbi_numero_identificacion VARCHAR2(13) NOT NULL,
    isbi_nrooperacion          VARCHAR2(22),
    isbi_acreedor              VARCHAR2(10),
    isbi_fechacorte            DATE,
    isbi_tipodeudor            VARCHAR2(10),
    isbi_tipocredito           VARCHAR2(15),
    isbi_saldodeuda            NUMBER(15, 2),
    isbi_valorporvencer        NUMBER(15, 2),
    isbi_valorvencido          NUMBER,
    isbi_cuotavigente          NUMBER(15, 2),
    isbi_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_informacion_sbs_biess ADD CONSTRAINT pk_informacion_sbs_biess PRIMARY KEY ( isbi_id );
ALTER TABLE datacred.datamodel_trama_xml_informacion_sbs_biess ADD CONSTRAINT fk_informacion_sbs_biess_trama_xml FOREIGN KEY ( isbi_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
     41.-Tabla Informacion BIESS HISTORIA (Segmento no envia informacion, ya que el IESS no esta reportando actualmente)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_informacion_biess_historia INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_informacion_biess_historia (
    ibhi_id                    NUMBER DEFAULT datacred.seq_informacion_biess_historia.NEXTVAL NOT NULL,
    ibhi_id_tramaxml           NUMBER NOT NULL,
    ibhi_numero_identificacion VARCHAR2(13) NOT NULL,
    ibhi_tipodeudaparam        VARCHAR2(50),
    ibhi_mesesatrasparam       NUMBER,
    ibhi_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_informacion_biess_historia ADD CONSTRAINT pk_informacion_biess_historia PRIMARY KEY ( ibhi_id );
ALTER TABLE datacred.datamodel_trama_xml_informacion_biess_historia ADD CONSTRAINT fk_informacion_biess_historia_trama_xml FOREIGN KEY ( ibhi_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                            42.-Tabla Valor deuda total en los 3 segmentos SIN IESS 360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_deuda_total_tres_segmentos INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_deuda_total_tres_segmentos (
    dtse_id                    NUMBER DEFAULT datacred.seq_deuda_total_tres_segmentos.NEXTVAL NOT NULL,
    dtse_id_tramaxml           NUMBER NOT NULL,
    dtse_numero_identificacion VARCHAR2(13) NOT NULL,
    dtse_titulo                VARCHAR2(50),
    dtse_titulowsinv           VARCHAR2(50),
    dtse_porvencer             NUMBER(15, 2),
    dtse_nodevengaint          NUMBER(15, 2),
    dtse_vencido               NUMBER(15, 2),
    dtse_total                 NUMBER(15, 2),
    dtse_demandajudicial       NUMBER(15, 2),
    dtse_carteracastigada      NUMBER(15, 2),
    dtse_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_deuda_total_tres_segmentos ADD CONSTRAINT pk_deuda_total_tres_segmentos PRIMARY KEY ( dtse_id );
ALTER TABLE datacred.datamodel_trama_xml_deuda_total_tres_segmentos ADD CONSTRAINT fk_deuda_total_tres_segmentos_trama_xml FOREIGN KEY ( dtse_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                     43.-Tabla Cuota estimada Mensual Web
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_cuota_estimada_mensual_web INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_cuota_estimada_mensual_web (
    cweb_id                         NUMBER DEFAULT datacred.seq_cuota_estimada_mensual_web.NEXTVAL NOT NULL,
    cweb_id_tramaxml                NUMBER NOT NULL,
    cweb_numero_identificacion      VARCHAR2(13) NOT NULL,
    cweb_pago                       NUMBER(15, 2),
    cweb_numerocreditoscomercial    NUMBER,
    cweb_totalvencido               NUMBER(15, 2),
    cweb_totaldemanda               NUMBER(15, 2),
    cweb_totalcartera               NUMBER(15, 2),
    cweb_numerocreditosiece         NUMBER,
    cweb_numerooperacionesexcluidas NUMBER,
    cweb_numeroregistro             NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_cuota_estimada_mensual_web ADD CONSTRAINT pk_cuota_estimada_mensual_web PRIMARY KEY ( cweb_id );
ALTER TABLE datacred.datamodel_trama_xml_cuota_estimada_mensual_web ADD CONSTRAINT fk_cuota_estimada_mensual_web_trama_xml FOREIGN KEY ( cweb_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                44.-Tabla Garantias personales codeudores operaciones no vigentes
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_gar_personales_no_vigentes INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_gar_personales_no_vigentes (
    gpng_id                    NUMBER DEFAULT datacred.seq_gar_personales_no_vigentes.NEXTVAL NOT NULL,
    gpng_id_tramaxml           NUMBER NOT NULL,
    gpng_numero_identificacion VARCHAR2(13) NOT NULL,
    gpng_tipodeudor            VARCHAR2(60),
    gpng_fechaconcesion        DATE,
    gpng_fechaeliminacin       DATE,
    gpng_numerodocumento       VARCHAR2(13),
    gpng_nombresujeto          VARCHAR2(300),
    gpng_institucion           VARCHAR2(60),
    gpng_numerooperacion       VARCHAR2(22),
    gpng_valoroperacion        NUMBER(15, 2),
    gpng_fechacancelacin       DATE,
    gpng_fechacorteinv         DATE,
    gpng_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_gar_personales_no_vigentes ADD CONSTRAINT pk_gar_personales_no_vigentes PRIMARY KEY ( gpng_id );
ALTER TABLE datacred.datamodel_trama_xml_gar_personales_no_vigentes ADD CONSTRAINT fk_gar_personales_no_vigentes_trama_xml FOREIGN KEY ( gpng_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                         45.-Tabla Indicador COVID0
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_indicador_covid INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_indicador_covid (
    icov_id                    NUMBER DEFAULT datacred.seq_indicador_covid.NEXTVAL NOT NULL,
    icov_id_tramaxml           NUMBER NOT NULL,
    icov_numero_identificacion VARCHAR2(13) NOT NULL,
    icov_fecha                 VARCHAR2(10),
    icov_escenario1            NUMBER,
    icov_incomepredictor       NUMBER(15, 2),
    icov_cuotafinanciera       VARCHAR2(100),
    icov_indicadorcovid        VARCHAR2(16),
    icov_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_indicador_covid ADD CONSTRAINT pk_indicador_covid PRIMARY KEY ( icov_id );
ALTER TABLE datacred.datamodel_trama_xml_indicador_covid ADD CONSTRAINT fk_indicador_covid_trama_xml FOREIGN KEY ( icov_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                         46.-Tabla DetalleDeudaActualReportadaRFR360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_detalle_deuda_reportada_rfr INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_detalle_deuda_reportada_rfr (
    drfr_id                    NUMBER DEFAULT datacred.seq_detalle_deuda_reportada_rfr.NEXTVAL NOT NULL,
    drfr_id_tramaxml           NUMBER NOT NULL,
    drfr_numero_identificacion VARCHAR2(13) NOT NULL,
    drfr_institucion           VARCHAR2(200),
    drfr_fechacorte            VARCHAR2(10),
    drfr_tiporiesgo            VARCHAR2(15),
    drfr_tipocredito           VARCHAR2(15),
    drfr_cupo_montooriginal    NUMBER(15, 2),
    drfr_fechaapertura         VARCHAR2(10),
    drfr_fechavencimiento      VARCHAR2(10),
    drfr_calif_propia          VARCHAR2(1),
    drfr_totalvencer           NUMBER(15, 2),
    drfr_ndi                   NUMBER(15, 2),
    drfr_totalvencido          NUMBER(15, 2),
    drfr_demanda_judicial      NUMBER(15, 2),
    drfr_cartera_castigada     NUMBER(15, 2),
    drfr_saldodeuda            NUMBER(15, 2),
    drfr_cuotamensual          NUMBER(15, 2),
    drfr_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_detalle_deuda_reportada_rfr ADD CONSTRAINT pk_detalle_deuda_reportada_rfr PRIMARY KEY ( drfr_id );
ALTER TABLE datacred.datamodel_trama_xml_detalle_deuda_reportada_rfr ADD CONSTRAINT fk_detalle_deuda_reportada_rfr_trama_xml FOREIGN KEY ( drfr_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                         47.-Tabla DetalleDeudaActualReportadaSBS360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_detalle_deuda_reportada_sbs INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_detalle_deuda_reportada_sbs (
    dsbs_id                    NUMBER DEFAULT datacred.seq_detalle_deuda_reportada_sbs.NEXTVAL NOT NULL,
    dsbs_id_tramaxml           NUMBER NOT NULL,
    dsbs_numero_identificacion VARCHAR2(13) NOT NULL,
    dsbs_institucion           VARCHAR2(80),
    dsbs_fechacorte            VARCHAR2(10),
    dsbs_tiporiesgo            VARCHAR2(60),
    dsbs_tipocredito           VARCHAR2(25),
    dsbs_cupo_montooriginal    NUMBER(15, 2),
    dsbs_fechaapertura         VARCHAR2(10),
    dsbs_fechavencimiento      VARCHAR2(10),
    dsbs_calif_propia          VARCHAR2(1),
    dsbs_totalvencer           NUMBER(15, 2),
    dsbs_ndi                   NUMBER(15, 2),
    dsbs_totalvencido          NUMBER(15, 2),
    dsbs_demanda_judicial      NUMBER(15, 2),
    dsbs_cartera_castigada     NUMBER(15, 2),
    dsbs_saldodeuda            NUMBER(15, 2),
    dsbs_cuotamensual          NUMBER(15, 2),
    dsbs_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_detalle_deuda_reportada_sbs ADD CONSTRAINT pk_detalle_deuda_reportada_sbs PRIMARY KEY ( dsbs_id );
ALTER TABLE datacred.datamodel_trama_xml_detalle_deuda_reportada_sbs ADD CONSTRAINT fk_detalle_deuda_reportada_sbs_trama_xml FOREIGN KEY ( dsbs_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                         48.-Tabla DetalleDeudaActualReportadaSICOM360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_det_deuda_reportada_sicom INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_det_deuda_reportada_sicom (
    ddrs_id                    NUMBER DEFAULT datacred.seq_det_deuda_reportada_sicom.NEXTVAL NOT NULL,
    ddrs_id_tramaxml           NUMBER NOT NULL,
    ddrs_numero_identificacion VARCHAR2(13) NOT NULL,
    ddrs_institucion           VARCHAR2(200),
    ddrs_fechacorte            VARCHAR2(10),
    ddrs_tiporiesgo            VARCHAR2(15),
    ddrs_tipocredito           VARCHAR2(15),
    ddrs_cupo_montooriginal    NUMBER(15, 2),
    ddrs_fechaapertura         VARCHAR2(10),
    ddrs_fechavencimiento      VARCHAR2(10),
    ddrs_calif_propia          VARCHAR2(1),
    ddrs_totalvencer           NUMBER(15, 2),
    ddrs_ndi                   NUMBER(15, 2),
    ddrs_totalvencido          NUMBER(15, 2),
    ddrs_demanda_judicial      NUMBER(15, 2),
    ddrs_cartera_castigada     NUMBER(15, 2),
    ddrs_saldodeuda            NUMBER(15, 2),
    ddrs_cuotamensual          NUMBER(15, 2),
    ddrs_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_det_deuda_reportada_sicom ADD CONSTRAINT pk_det_deuda_reportada_sicom PRIMARY KEY ( ddrs_id );
ALTER TABLE datacred.datamodel_trama_xml_det_deuda_reportada_sicom ADD CONSTRAINT fk_det_deuda_reportada_sicom_trama_xml FOREIGN KEY ( ddrs_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                        49.-Tabla Evolucion Historica y Dist Endeudamiento RFR
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_evo_his_endeudamiento_rfr INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_evo_his_endeudamiento_rfr (
    erfr_id                           NUMBER DEFAULT datacred.seq_evo_his_endeudamiento_rfr.NEXTVAL NOT NULL,
    erfr_id_tramaxml                  NUMBER NOT NULL,
    erfr_numero_identificacion        VARCHAR2(13) NOT NULL,
    erfr_fechacorte                   VARCHAR2(16),
    erfr_nom_institucion              VARCHAR2(80),
    erfr_nom_tipo_cred                VARCHAR2(25),
    erfr_tipo_deudor                  VARCHAR2(15),
    erfr_cod_calificacion_origen      VARCHAR2(1),
    erfr_val_x_vencer                 NUMBER(15, 2),
    erfr_val_vencido                  NUMBER(15, 2),
    erfr_val_ndi                      NUMBER(15, 2),
    erfr_val_dem_judicial             NUMBER(15, 2),
    erfr_val_cart_castigada           NUMBER(15, 2),
    erfr_num_dias_vencido_actualizado NUMBER,
    erfr_numeroregistro               NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_evo_his_endeudamiento_rfr ADD CONSTRAINT pk_evo_his_endeudamiento_rfr PRIMARY KEY ( erfr_id );
ALTER TABLE datacred.datamodel_trama_xml_evo_his_endeudamiento_rfr ADD CONSTRAINT fk_evo_his_endeudamiento_rfr_trama_xml FOREIGN KEY ( erfr_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                                    50.-Tabla Evolucion Historica y Dist Endeudamiento SICOM
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_evo_his_endeudamiento_sicom INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_evo_his_endeudamiento_sicom (
    esic_id                           NUMBER DEFAULT datacred.seq_evo_his_endeudamiento_sicom.NEXTVAL NOT NULL,
    esic_id_tramaxml                  NUMBER NOT NULL,
    esic_numero_identificacion        VARCHAR2(13) NOT NULL,
    esic_fechacorte                   VARCHAR2(15),
    esic_nom_institucion              VARCHAR2(80),
    esic_tipo_deudor                  VARCHAR2(15),
    esic_val_x_vencer                 NUMBER(15, 2),
    esic_val_vencido                  NUMBER(15, 2),
    esic_val_ndi                      NUMBER(15, 2),
    esic_val_dem_judicial             NUMBER(15, 2),
    esic_val_cart_castigada           NUMBER(15, 2),
    esic_num_dias_vencido_actualizado NUMBER,
    esic_numeroregistro               NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_evo_his_endeudamiento_sicom ADD CONSTRAINT pk_evo_his_endeudamiento_sicom PRIMARY KEY ( esic_id );
ALTER TABLE datacred.datamodel_trama_xml_evo_his_endeudamiento_sicom ADD CONSTRAINT fk_evo_his_endeudamiento_sicom_trama_xml FOREIGN KEY ( esic_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
                            51.-Tabla Factores que influyen ScoreV4 - Scorev4 - B (IMPORTANTE)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_factores_influyen_scorev4 INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_factores_influyen_scorev4 (
    scv4_id                                   NUMBER DEFAULT datacred.seq_factores_influyen_scorev4.NEXTVAL NOT NULL,
    scv4_id_tramaxml                          NUMBER NOT NULL,
    scv4_numero_identificacion                VARCHAR2(13) NOT NULL,
    scv4_segmento                             VARCHAR2(1),
    scv4_cupotarjetacredito                   NUMBER,
    scv4_tiempodesdeprimercredito             NUMBER,
    scv4_utilizaciontc                        NUMBER(15, 2),
    scv4_deudatotal                           NUMBER(15, 2),
    scv4_maximomontootrogado                  NUMBER(15, 2),
    scv4_diadeatraso                          NUMBER,
    scv4_ratiodeudareciente                   NUMBER(15, 2),
    scv4_ratiodeudavencida                    NUMBER(15, 2),
    scv4_tiemposinoperaciones                 NUMBER,
    scv4_presenciaconsultas                   NUMBER,
    scv4_presenciamora                        NUMBER,
    scv4_cantidadoperacionessinmora           NUMBER,
    scv4_presenciacreditoshipotecarios        NUMBER,
    scv4_nivelriesgo                          VARCHAR2(200),
    scv4_valordeudasvencidas                  NUMBER(15, 2),
    scv4_presenciadeudacastigadaodemanda      NUMBER,
    scv4_cantidadoperacionesconmora           NUMBER,
    scv4_valordeudascastigadasdemandajudicial NUMBER(15, 2),
    scv4_numeroregistro                       NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_factores_influyen_scorev4 ADD CONSTRAINT pk_factores_influyen_scorev4 PRIMARY KEY ( scv4_id );
ALTER TABLE datacred.datamodel_trama_xml_factores_influyen_scorev4 ADD CONSTRAINT fk_factores_influyen_scorev4_trama_xml FOREIGN KEY ( scv4_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

/*------------------------------------------------------------------------------------------------------------------------
     52.-Tabla Recursivo analisis operaciones deuda historica Educativo 360 (ObtenerNivelDetalleOperacionesYEntidades)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE SEQUENCE datacred.seq_analisis_ope_deuda_hist_edu INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE datacred.datamodel_trama_xml_analisis_ope_deuda_hist_edu (
    aedu_id                     NUMBER DEFAULT datacred.seq_analisis_ope_deuda_hist_edu.NEXTVAL NOT NULL,
    aedu_id_tramaxml            NUMBER NOT NULL,
    aedu_numero_identificacion  VARCHAR2(13) NOT NULL,
    aedu_fechacorte             DATE,
    aedu_operacion              VARCHAR2(22),
    aedu_fechaoperacion         DATE,
    aedu_institucion            VARCHAR2(200),
    aedu_tipodeudor             VARCHAR2(20),
    aedu_tipocredito            VARCHAR2(25),
    aedu_calificacion           VARCHAR2(1),
    aedu_calificacionhomologada VARCHAR2(1),
    aedu_valortotal             NUMBER(15, 2),
    aedu_valortotalporvencer    NUMBER(15, 2),
    aedu_valortotalndi          NUMBER(15, 2),
    aedu_valorvencido0_1        NUMBER(15, 2),
    aedu_valorvencido1_2        NUMBER(15, 2),
    aedu_valorvencido2_3        NUMBER(15, 2),
    aedu_valorvencido3_6        NUMBER(15, 2),
    aedu_valorvencido6_9        NUMBER(15, 2),
    aedu_valorvencido9_12       NUMBER(15, 2),
    aedu_valorvencido12_24      NUMBER(15, 2),
    aedu_valorvencido24_36      NUMBER(15, 2),
    aedu_valorvencido36         NUMBER(15, 2),
    aedu_valordemandajudicial   NUMBER(15, 2),
    aedu_valorcarteracastigada  NUMBER(15, 2),
    aedu_valorvencidoinv        NUMBER(15, 2),
    aedu_operacionparam         VARCHAR2(22),
    aedu_codigoinstitucionparam NUMBER,
    aedu_tipodocumentoparam     VARCHAR2(1),
    aedu_numerodocumentoparam   VARCHAR2(13),
    aedu_tiporegistroparam      VARCHAR2(2),
    aedu_codigotarjetaparam     NUMBER(15, 2),
    aedu_codigotcparam          VARCHAR2(4),
    aedu_fechacorteparam        DATE,
    aedu_fechainv               DATE,
    aedu_codigotipodeudorparam  VARCHAR2(1),
    aedu_fechatablainv          DATE,
    aedu_acuerdoconcordatorio   VARCHAR2(1),
    aedu_opcionparam            VARCHAR2(5),
    aedu_numeroregistro         NUMBER
);
---Constraints
ALTER TABLE datacred.datamodel_trama_xml_analisis_ope_deuda_hist_edu ADD CONSTRAINT pk_analisis_ope_deuda_hist_edu PRIMARY KEY ( aedu_id );
ALTER TABLE datacred.datamodel_trama_xml_analisis_ope_deuda_hist_edu ADD CONSTRAINT fk_analisis_ope_deuda_hist_edu_trama_xml FOREIGN KEY ( aedu_id_tramaxml )REFERENCES datacred.datamodel_cab_consulta_trama_xml ( txml_id_tramaxml );

