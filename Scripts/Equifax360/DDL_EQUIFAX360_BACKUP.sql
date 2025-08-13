--------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 10/08/2023
-- Descripcion: Guardar informacion del WS de Equifax 360
--------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE URLS EQUIFAX 360
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    3,
    'EQUIFAX 360',
    sysdate,
    'A'
);

---Ambiente Desarrollo
INSERT INTO coopcrea.productos_credenciales (
    id_credenciales,
    descripcion,
    url,
    usuario,
    contrasena,
    ambiente,
    id_producto
) VALUES (
    (
        SELECT
            nvl(MAX(id_credenciales), 0) + 1
        FROM
            coopcrea.productos_credenciales
    ),
    'EQUIFAX360',
    'https://test.equifax.com.ec/wsReporte360CovidCompleto/wsReporte360CovidCompleto.asmx',
    'ws360CompC',
    'TCP6bo*q',
    0,
    3
);

/*--------------------------------------------------------------------------------------------------------------------------
                                    Tablas de Auditoria para consultas Masivo, solicita Analítica
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_batch_consulta_masivo (
    acma_numero_lote       NUMBER NOT NULL,
    acma_total_registros   NUMBER NOT NULL,
    acma_total_correctos   NUMBER NOT NULL,
    acma_total_incorrectos NUMBER NOT NULL,
    acma_fecha_inicio      DATE,
    acma_fecha_final       DATE,
    acma_codigo_producto   NUMBER NOT NULL
);

---Constraints
ALTER TABLE equifax.datamodel_batch_consulta_masivo ADD CONSTRAINT pk_audi_consulta_masivo  PRIMARY KEY ( acma_numero_lote );

---Tabla Auditoria
CREATE TABLE equifax.datamodel_batch_consulta_masivo_auditoria (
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
ALTER TABLE equifax.datamodel_batch_consulta_masivo_auditoria ADD CONSTRAINT pk_auditoria PRIMARY KEY ( cmas_id, cmas_codigoconsulta, cmas_numero_id_consulta, cmas_numero_lote );
ALTER TABLE equifax.datamodel_batch_consulta_masivo_auditoria ADD CONSTRAINT ck_cmas_codigo_producto CHECK ( cmas_codigo_producto IN ( 61, 26, 105 ) );
ALTER TABLE equifax.datamodel_batch_consulta_masivo_auditoria ADD CONSTRAINT fk_auditoria_batch_consulta_masivo FOREIGN KEY ( cmas_numero_lote )REFERENCES equifax.datamodel_batch_consulta_masivo ( acma_numero_lote );

--Comentarios
COMMENT ON COLUMN equifax.datamodel_batch_consulta_masivo_auditoria.cmas_codigoconsulta IS 'Id de consulta Equifax';
COMMENT ON COLUMN equifax.datamodel_batch_consulta_masivo_auditoria.cmas_numero_id_consulta IS 'Numero de cedula del socio';
COMMENT ON COLUMN equifax.datamodel_batch_consulta_masivo_auditoria.cmas_fecha_consulta IS 'Fecha que realiza la consulta a Equifax 360';
COMMENT ON COLUMN equifax.datamodel_batch_consulta_masivo_auditoria.cmas_codigo_error IS 'Codigo error que devuelve la consulta a Equifax 360';
COMMENT ON COLUMN equifax.datamodel_batch_consulta_masivo_auditoria.cmas_descripcion_error IS 'Descripcion del error que devuelve la consulta a Equifax 360';

/*--------------------------------------------------------------------------------------------------------------------------
                                          Tabla Maestra Consulta Equifax 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta (
    ccon_codigoconsulta     NUMBER NOT NULL,
    ccon_tipodocumento      VARCHAR2(1) NOT NULL,
    ccon_numero_id_consulta VARCHAR2(13) NOT NULL,
    ccon_essocio            NUMBER(1) NOT NULL,
    ccon_codigosocio        NUMBER NOT NULL,
    ccon_codigoempresa      NUMBER(2) NOT NULL,
    ccon_codigoagencia      NUMBER(5),
    ccon_codigosucursal     NUMBER(5),
    ccon_codigousuario      NUMBER(8),
    ccon_nombremaquina      VARCHAR2(120),
    ccon_fechaconsulta      DATE NOT NULL,
    ccon_codigo_canal       NUMBER NOT NULL,
    ccon_codigo_producto    NUMBER NOT NULL--,
    --ccon_xmlrequest         CLOB,
    --ccon_xmlresponse        CLOB
);

---Constraints
ALTER TABLE equifax.datamodel_cab_consulta ADD CONSTRAINT pk_cab_consulta PRIMARY KEY ( ccon_codigoconsulta, ccon_numero_id_consulta );
ALTER TABLE equifax.datamodel_cab_consulta ADD CONSTRAINT ck_ccon_essocio CHECK ( ccon_essocio IN ( 1, 0 ) );
ALTER TABLE equifax.datamodel_cab_consulta ADD CONSTRAINT ck_ccon_codigo_producto CHECK ( ccon_codigo_producto IN ( 61, 26, 105 ) );
GRANT REFERENCES ON coopcrea.conf_canal TO equifax;
ALTER TABLE equifax.datamodel_cab_consulta ADD CONSTRAINT fk_cab_consulta_conf_canal FOREIGN KEY ( ccon_codigo_canal )REFERENCES coopcrea.conf_canal ( codigo_canal );

/*--------------------------------------------------------------------------------------------------------------------------
                                          Tabla para guardar XML de peticion y respuesta
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_tramas_xml (
    txml_codigoconsulta     NUMBER NOT NULL,
    txml_numero_id_consulta VARCHAR2(13) NOT NULL,
    txml_metodo             VARCHAR2(100),
    txml_xmlrequest         CLOB,
    txml_xmlresponse        CLOB,
    txml_fecha_sistema      DATE,
    txml_numero_registro    NUMBER
);

---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_tramas_xml ADD CONSTRAINT pk_tramas_xml PRIMARY KEY ( txml_codigoconsulta, txml_metodo, txml_numero_id_consulta, txml_numero_registro );
ALTER TABLE equifax.datamodel_cab_consulta_tramas_xml
    ADD CONSTRAINT ck_txml_metodo CHECK ( txml_metodo IN ( 'ObtenerReporte360', 'ObtenerNivelDireccionesyTelefonos', 'ObtenerNivelIndexPymes',
    'ObtenerNivelHistoriaSeguridadSocial', 'ObtenerNivelEvolucionHistoricaDistribucionEndeudamiento',
                                                           'ObtenerNivelHistoricoEstructuraVencimientos', 'ObtenerNivelTotalDeudaHistorica',
                                                           'ObtenerNivelSaldoPorVencerPorInstitucion', 'ObtenerNivelOperacionesPorInstitucion',
                                                           'ObtenerNivelDetalleDeLaOperacion',
                                                           'ObtenerNivelDetalleOperacionesYEntidades', 'ObtenerNivelDetalleVencidoPorInstitucion' ) );
                                                           
ALTER TABLE equifax.datamodel_cab_consulta_tramas_xml ADD CONSTRAINT fk_tramas_xml_cab_consulta FOREIGN KEY ( txml_codigoconsulta, txml_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                           1.-Tabla Historico Score 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_historicoscore (
    hist_codigoconsulta     NUMBER NOT NULL,
    hist_numero_id_consulta VARCHAR2(13) NOT NULL,
    hist_retroactivo        VARCHAR2(100),
    hist_score              NUMBER,
    hist_gmin               NUMBER,
    hist_gmax               NUMBER,
    hist_ymin               NUMBER,
    hist_ymax               NUMBER,
    hist_rmin               NUMBER,
    hist_rmax               NUMBER,
    hist_numeroregistro     NUMBER
);

---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_historicoscore ADD CONSTRAINT pk_historicoscore PRIMARY KEY ( hist_codigoconsulta, hist_numero_id_consulta, hist_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_historicoscore ADD CONSTRAINT fk_historicoscore_cab_consulta FOREIGN KEY ( hist_codigoconsulta, hist_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                         2.-Tabla Analisis de Saldos por Vencer 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_analisis_saldos_por_vencer (
    aspv_codigoconsulta      NUMBER NOT NULL,
    aspv_numero_id_consulta  VARCHAR2(13) NOT NULL,
    aspv_periodooperacion    VARCHAR2(30),
    aspv_cantidadoperaciones NUMBER,
    aspv_saldosporvencer     NUMBER(16, 2),
    aspv_numeroregistro      NUMBER NOT NULL
);

---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_analisis_saldos_por_vencer ADD CONSTRAINT pk_analisis_saldos_por_vencer PRIMARY KEY ( aspv_codigoconsulta, aspv_numero_id_consulta, aspv_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_analisis_saldos_por_vencer ADD CONSTRAINT fk_analisis_saldos_por_vencer_cab_consulta FOREIGN KEY ( aspv_codigoconsulta, aspv_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                         3.-Tabla Resumen Protestos y Morosidades 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_resumen_presto_morosidad (
    rpmo_codigoconsulta         NUMBER NOT NULL,
    rpmo_numero_id_consulta     VARCHAR2(13) NOT NULL,
    rpmo_morosidades            NUMBER,
    rpmo_prestos                NUMBER,
    rpmo_montototalmorosidades  NUMBER(16, 2),
    rpmo_totalnumerooperaciones NUMBER,
    rpmo_numeroregistro         NUMBER NOT NULL
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_resumen_presto_morosidad ADD CONSTRAINT pk_resumen_presto_morosidad PRIMARY KEY ( rpmo_codigoconsulta, rpmo_numero_id_consulta, rpmo_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_resumen_presto_morosidad ADD CONSTRAINT fk_resumen_presto_morosidad_cab_consulta FOREIGN KEY ( rpmo_codigoconsulta, rpmo_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                           4.-Tabla Historico Acreedores 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_historico_acreedor (
    hacr_codigoconsulta     NUMBER NOT NULL,
    hacr_numero_id_consulta VARCHAR2(13) NOT NULL,
    hacr_retroactivo        VARCHAR2(50),
    hacr_acredores         NUMBER,
    hacr_numeroregistro     NUMBER NOT NULL
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_historico_acreedor ADD CONSTRAINT pk_historico_acreedor PRIMARY KEY ( hacr_codigoconsulta, hacr_numero_id_consulta, hacr_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_historico_acreedor ADD CONSTRAINT fk_historico_acreedor_cab_consulta FOREIGN KEY ( hacr_codigoconsulta, hacr_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                           5.-Tabla Historico Cuota Estimada 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_historico_cuota_estimada (
    hces_codigoconsulta     NUMBER NOT NULL,
    hces_numero_id_consulta VARCHAR2(13) NOT NULL,
    hces_orden              NUMBER,
    hces_retroactivo        VARCHAR2(100),
    hces_cuotamensual       NUMBER(16, 2),
    hces_numeroregistro     NUMBER NOT NULL
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_historico_cuota_estimada ADD CONSTRAINT pk_historico_cuota_estimada PRIMARY KEY ( hces_codigoconsulta, hces_numero_id_consulta, hces_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_historico_cuota_estimada ADD CONSTRAINT fk_historico_cuota_estimada_cab_consulta FOREIGN KEY ( hces_codigoconsulta, hces_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                           6.-Tabla Historico Endeudamiento Comercial 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_endeudamiento_comercial (
    ecom_codigoconsulta     NUMBER NOT NULL,
    ecom_numero_id_consulta VARCHAR2(13) NOT NULL,
    ecom_retroactivo        VARCHAR2(100),
    ecom_saldototal         NUMBER(16, 2),
    ecom_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_endeudamiento_comercial ADD CONSTRAINT pk_endeudamiento_comercial PRIMARY KEY ( ecom_codigoconsulta, ecom_numero_id_consulta, ecom_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_endeudamiento_comercial ADD CONSTRAINT fk_endeudamiento_comercial_cab_consulta FOREIGN KEY ( ecom_codigoconsulta, ecom_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                           7.-Tabla Historico Endeudamiento Financiero 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_endeudamiento_financiero (
    efin_codigoconsulta     NUMBER NOT NULL,
    efin_numero_id_consulta VARCHAR2(13) NOT NULL,
    efin_retroactivo        VARCHAR2(100),
    efin_saldototal         NUMBER(16, 2),
    efin_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_endeudamiento_financiero ADD CONSTRAINT pk_endeudamiento_financiero PRIMARY KEY ( efin_codigoconsulta, efin_numero_id_consulta, efin_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_endeudamiento_financiero ADD CONSTRAINT fk_endeudamiento_financiero_cab_consulta FOREIGN KEY ( efin_codigoconsulta, efin_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                           8.-Tabla Historico Vencidos Comercial 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_vencido_comercial (
    vcom_codigoconsulta     NUMBER NOT NULL,
    vcom_numero_id_consulta VARCHAR2(13) NOT NULL,
    vcom_retroactivo        VARCHAR2(100),
    vcom_saldovencido       NUMBER(16, 2),
    vcom_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_vencido_comercial ADD CONSTRAINT pk_vencido_comercial PRIMARY KEY ( vcom_codigoconsulta, vcom_numero_id_consulta, vcom_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_vencido_comercial ADD CONSTRAINT fk_vencido_comercial_cab_consulta FOREIGN KEY ( vcom_codigoconsulta, vcom_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                           9.-Tabla Historico Vencidos Financiero 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_vencido_financiero (
    vfin_codigoconsulta     NUMBER NOT NULL,
    vfin_numero_id_consulta VARCHAR2(13) NOT NULL,
    vfin_retroactivo        VARCHAR2(100),
    vfin_saldovencido       NUMBER(16, 2),
    vfin_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_vencido_financiero ADD CONSTRAINT pk_vencido_financiero PRIMARY KEY ( vfin_codigoconsulta, vfin_numero_id_consulta, vfin_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_vencido_financiero ADD CONSTRAINT fk_vencido_financiero_cab_consulta FOREIGN KEY ( vfin_codigoconsulta, vfin_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                                10.-Tabla Informacion SRI 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_informacion_sri (
    isri_codigoconsulta            NUMBER NOT NULL,
    isri_numero_id_consulta        VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_informacion_sri ADD CONSTRAINT pk_informacion_sri PRIMARY KEY ( isri_codigoconsulta, isri_numero_id_consulta, isri_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_informacion_sri ADD CONSTRAINT fk_informacion_sri_cab_consulta FOREIGN KEY ( isri_codigoconsulta, isri_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                            11.-Tabla Datos Resumen Informe 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_datos_resumen_informe (
    drin_codigoconsulta       NUMBER NOT NULL,
    drin_numero_id_consulta   VARCHAR2(13) NOT NULL,
    drin_montototalopeimpagos NUMBER(16, 2),
    drin_numtotalopeimpagos   NUMBER,
    drin_tipo                 VARCHAR2(50),
    drin_numeroregistro       NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_datos_resumen_informe ADD CONSTRAINT pk_datos_resumen_informe PRIMARY KEY ( drin_codigoconsulta, drin_numero_id_consulta, drin_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_datos_resumen_informe ADD CONSTRAINT fk_datos_resumen_informe_cab_consulta FOREIGN KEY ( drin_codigoconsulta, drin_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                             12.-Tabla IdentificacionConsultada
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_identificacion_consultada (
    icon_codigoconsulta              NUMBER NOT NULL,
    icon_numero_id_consulta          VARCHAR2(13) NOT NULL,
    icon_nombresujeto                VARCHAR2(200),
    icon_tipodocumentodobleinfo      VARCHAR2(1),
    icon_numero_id_consultadobleinfo VARCHAR2(13),
    icon_numeroregistro              NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_identificacion_consultada ADD CONSTRAINT pk_identificacion_consultada PRIMARY KEY ( icon_codigoconsulta, icon_numero_id_consulta, icon_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_identificacion_consultada ADD CONSTRAINT fk_identificacion_consultada_cab_consulta FOREIGN KEY ( icon_codigoconsulta, icon_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                                13.-Tabla PersonasInhabilitadas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_persona_inhabilitada (
    pinh_codigoconsulta       NUMBER NOT NULL,
    pinh_numero_id_consulta   VARCHAR2(13) NOT NULL,
    pinh_numerodocumentoinv   VARCHAR2(13),
    pinh_nombresujetoinv      VARCHAR2(80),
    pinh_fechainhabilitacion  DATE,
    pinh_tiempoinhabilitacion NUMBER,
    pinh_accion               VARCHAR2(100),
    pinh_motivoinv            VARCHAR2(200),
    pinh_codigoinhabilitado   VARCHAR2(2),
    pinh_numeroprotestos      NUMBER,
    pinh_numeroregistro       NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_persona_inhabilitada ADD CONSTRAINT pk_persona_inhabilitada PRIMARY KEY ( pinh_codigoconsulta, pinh_numero_id_consulta, pinh_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_persona_inhabilitada ADD CONSTRAINT fk_persona_inhabilitada_cab_consulta FOREIGN KEY ( pinh_codigoconsulta, pinh_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                                14.-Tabla Deuda reportada por RFR 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_deuda_reportada_rfr (
    drep_codigoconsulta       NUMBER NOT NULL,
    drep_numero_id_consulta   VARCHAR2(13) NOT NULL,
    drep_fechacorte           DATE,
    drep_institucion          VARCHAR2(200),
    drep_tipodeudor           VARCHAR2(15),
    drep_codtipocreditoinv    VARCHAR2(1),
    drep_tipocredito          VARCHAR2(20),
    drep_calificacion         VARCHAR2(1),
    drep_porvencer            NUMBER(15, 2),
    drep_nodevengaint         NUMBER(15, 2),
    drep_vencido              NUMBER(15, 2),
    drep_demandajudicial      NUMBER(15, 2),
    drep_carteracastigada     NUMBER(15, 2),
    drep_total                NUMBER(15, 2),
    drep_diasvencido          NUMBER,
    drep_mayorplazovencidoinv VARCHAR2(20),
    drep_saldototalinv        NUMBER(15, 2),
    drep_codtipodeudorinv     VARCHAR2(1),
    drep_numerodocumentoinv   VARCHAR2(13),
    drep_nombresujetoinv      VARCHAR2(150),
    drep_codigoinstitucioninv NUMBER,
    drep_numeroregistro       NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_deuda_reportada_rfr ADD CONSTRAINT pk_deuda_reportada_rfr PRIMARY KEY ( drep_codigoconsulta, drep_numero_id_consulta, drep_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_deuda_reportada_rfr ADD CONSTRAINT fk_deuda_reportada_rfr_cab_consulta FOREIGN KEY ( drep_codigoconsulta, drep_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                            15.-Tabla Mantiene historial crediticio desde
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_historial_crediticio (
    hcre_codigoconsulta     NUMBER NOT NULL,
    hcre_numero_id_consulta VARCHAR2(13) NOT NULL,
    hcre_titulo             VARCHAR2(50),
    hcre_primerafecha       DATE,
    hcre_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_historial_crediticio ADD CONSTRAINT pk_historial_crediticio PRIMARY KEY ( hcre_codigoconsulta, hcre_numero_id_consulta, hcre_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_historial_crediticio ADD CONSTRAINT fk_historial_crediticio_cab_consulta FOREIGN KEY ( hcre_codigoconsulta, hcre_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                    16.-Tabla Identificador perfil riesgo directo desde 20051
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_perfil_riesgo_20051 (
    prie_codigoconsulta     NUMBER NOT NULL,
    prie_numero_id_consulta VARCHAR2(13) NOT NULL,
    prie_indicador          VARCHAR2(30),
    prie_valor              VARCHAR2(4000),
    prie_fecha              DATE,
    prie_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_perfil_riesgo_20051 ADD CONSTRAINT pk_perfil_riesgo_20051 PRIMARY KEY ( prie_codigoconsulta, prie_numero_id_consulta, prie_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_perfil_riesgo_20051 ADD CONSTRAINT fk_perfil_riesgo_20051_cab_consulta FOREIGN KEY ( prie_codigoconsulta, prie_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                     17.-Tabla Identificador perfil riesgo directo 6 meses2
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_per_riesgo_directo_6meses (
    prdi_codigoconsulta     NUMBER NOT NULL,
    prdi_numero_id_consulta VARCHAR2(13) NOT NULL,
    prdi_indicador          VARCHAR2(30),
    prdi_valor              VARCHAR2(4000),
    prdi_fecha              DATE,
    prdi_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_per_riesgo_directo_6meses ADD CONSTRAINT pk_per_riesgo_directo_6meses PRIMARY KEY ( prdi_codigoconsulta, prdi_numero_id_consulta, prdi_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_per_riesgo_directo_6meses ADD CONSTRAINT fk_per_riesgo_directo_6meses_cab_consulta FOREIGN KEY ( prdi_codigoconsulta, prdi_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                        18.-Tabla Entidades que han consultado
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_entidad_consulta (
    econ_codigoconsulta     NUMBER NOT NULL,
    econ_numero_id_consulta VARCHAR2(13) NOT NULL,
    econ_nombrecliente      VARCHAR2(100),
    econ_mes1               VARCHAR2(10),
    econ_mes2               VARCHAR2(10),
    econ_mes3               VARCHAR2(10),
    econ_mes4               VARCHAR2(10),
    econ_mes5               VARCHAR2(10),
    econ_mes6               VARCHAR2(10),
    econ_mes7               VARCHAR2(10),
    econ_mes8               VARCHAR2(10),
    econ_mes9               VARCHAR2(10),
    econ_mes10              VARCHAR2(10),
    econ_mes11              VARCHAR2(10),
    econ_mes12              VARCHAR2(10),
    econ_resultadainv       VARCHAR2(1),
    econ_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_entidad_consulta ADD CONSTRAINT pk_entidad_consulta PRIMARY KEY ( econ_codigoconsulta, econ_numero_id_consulta, econ_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_entidad_consulta ADD CONSTRAINT fk_entidad_consulta_cab_consulta FOREIGN KEY ( econ_codigoconsulta, econ_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                            19.-Tabla Recursivo Detalle distribucion endeudamiento Educativo 3600
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_det_endeudamiento_educativo (
    deed_codigoconsulta         NUMBER NOT NULL,
    deed_numero_id_consulta     VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_det_endeudamiento_educativo ADD CONSTRAINT pk_det_endeudamiento_educativo PRIMARY KEY ( deed_codigoconsulta, deed_numero_id_consulta, deed_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_det_endeudamiento_educativo ADD CONSTRAINT fk_det_endeudamiento_educativo_cab_consulta FOREIGN KEY ( deed_codigoconsulta, deed_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                20.-Tabla Recursivo Composicion estructura de vencimiento
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_comp_estructura_vencimiento (
    ceve_codigoconsulta         NUMBER NOT NULL,
    ceve_numero_id_consulta     VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_comp_estructura_vencimiento ADD CONSTRAINT pk_comp_estructura_vencimiento PRIMARY KEY ( ceve_codigoconsulta, ceve_numero_id_consulta, ceve_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_comp_estructura_vencimiento ADD CONSTRAINT fk_comp_estructura_vencimiento_cab_consulta FOREIGN KEY ( ceve_codigoconsulta, ceve_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                         21.-Tabla Recursivo deuda historica 3601
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_recursivo_deuda_historica (
    rdhi_codigoconsulta     NUMBER NOT NULL,
    rdhi_numero_id_consulta VARCHAR2(13) NOT NULL,
    rdhi_fechacorte         DATE,
    rdhi_fechacorteparam    DATE,
    rdhi_porvencer          NUMBER(15, 2),
    rdhi_nodevengaint       NUMBER(15, 2),
    rdhi_vencido0a1         NUMBER(15, 2),
    rdhi_vencido1a2         NUMBER(15, 2),
    rdhi_vencido2a3         NUMBER(15, 2),
    rdhi_vencido3a6         NUMBER(15, 2),
    rdhi_vencido6a9         NUMBER(15, 2),
    rdhi_vencido9a12        NUMBER(15, 2),
    rdhi_vencido12a24       NUMBER(15, 2),
    rdhi_vencido24          NUMBER(15, 2),
    rdhi_vencido36          NUMBER(15, 2),
    rdhi_demandajudicial    NUMBER(15, 2),
    rdhi_carteracastigada   NUMBER(15, 2),
    rdhi_saldodeuda         NUMBER(15, 2),
    rdhi_tipodeudaparam     VARCHAR2(40),
    rdhi_opcion             VARCHAR2(100),
    rdhi_opcionparam        VARCHAR2(100),
    rdhi_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_recursivo_deuda_historica ADD CONSTRAINT pk_recursivo_deuda_historica PRIMARY KEY ( rdhi_codigoconsulta, rdhi_numero_id_consulta, rdhi_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_recursivo_deuda_historica ADD CONSTRAINT fk_recursivo_deuda_historica_cab_consulta FOREIGN KEY ( rdhi_codigoconsulta, rdhi_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                22.-Tabla Creditos otorgados 12 ultimos meses Educativo 3600
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_credito_educativo (
    cedu_codigoconsulta       NUMBER NOT NULL,
    cedu_numero_id_consulta   VARCHAR2(13) NOT NULL,
    cedu_codigoinstitucioninv VARCHAR2(10),
    cedu_institucion          VARCHAR2(60),
    cedu_estadooprecion       VARCHAR2(40),
    cedu_tipocredito          VARCHAR2(25),
    cedu_valoroperacion       NUMBER(15, 2),
    cedu_titular              NUMBER(15, 2),
    cedu_codeudor             NUMBER(15, 2),
    cedu_garante              NUMBER(15, 2),
    cedu_fechaconcesion       DATE,
    cedu_fechavencimiento     DATE,
    cedu_codestadoopinv       VARCHAR2(1),
    cedu_codtipocreditoinv    VARCHAR2(2),
    cedu_codtipodeudorinv     VARCHAR2(1),
    cedu_codcalificacioninv   VARCHAR2(1),
    cedu_numeroregistro       NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_credito_educativo ADD CONSTRAINT pk_credito_educativo PRIMARY KEY ( cedu_codigoconsulta, cedu_numero_id_consulta, cedu_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_credito_educativo ADD CONSTRAINT fk_credito_educativo_cab_consulta FOREIGN KEY ( cedu_codigoconsulta, cedu_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                  23.-Tabla Tarjetas de credito anuladas por mal manejo
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_tarjeta_credito_anulada (
    tcan_codigoconsulta     NUMBER NOT NULL,
    tcan_numero_id_consulta VARCHAR2(13) NOT NULL,
    tcan_institucion        VARCHAR2(60),
    tcan_fechacorte         DATE,
    tcan_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_tarjeta_credito_anulada ADD CONSTRAINT pk_tarjeta_credito_anulada PRIMARY KEY ( tcan_codigoconsulta, tcan_numero_id_consulta, tcan_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_tarjeta_credito_anulada ADD CONSTRAINT fk_tarjeta_credito_anulada_cab_consulta FOREIGN KEY ( tcan_codigoconsulta, tcan_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                     24.-Tabla Ultimas 10 operaciones canceladas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_ultima_operacion_cancelada (
    uoca_codigoconsulta         NUMBER NOT NULL,
    uoca_numero_id_consulta     VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_ultima_operacion_cancelada ADD CONSTRAINT pk_ultima_operacion_cancelada PRIMARY KEY ( uoca_codigoconsulta, uoca_numero_id_consulta, uoca_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_ultima_operacion_cancelada ADD CONSTRAINT fk_ultima_operacion_cancelada_cab_consulta FOREIGN KEY ( uoca_codigoconsulta, uoca_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                            25.-Tabla Recursivo Garantias personales codeudores operaciones vigentes
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_garantia_personal_codeudor (
    gpco_codigoconsulta              NUMBER NOT NULL,
    gpco_numero_id_consulta          VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_garantia_personal_codeudor ADD CONSTRAINT pk_garantia_personal_codeudor PRIMARY KEY ( gpco_codigoconsulta, gpco_numero_id_consulta, gpco_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_garantia_personal_codeudor ADD CONSTRAINT fk_garantia_personal_codeudor_cab_consulta FOREIGN KEY ( gpco_codigoconsulta, gpco_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                 26.-Tabla Vinculaciones a Instituciones Financieras
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_vinculacion_inst_financiera (
    vifi_codigoconsulta       NUMBER NOT NULL,
    vifi_numero_id_consulta   VARCHAR2(13) NOT NULL,
    vifi_codigoinstitucioninv NUMBER(15, 2),
    vifi_institucion          VARCHAR2(60),
    vifi_vinculacion          VARCHAR2(30),
    vifi_causal               VARCHAR2(200),
    vifi_numeroregistro       NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_vinculacion_inst_financiera ADD CONSTRAINT pk_vinculacion_inst_financiera PRIMARY KEY ( vifi_codigoconsulta, vifi_numero_id_consulta, vifi_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_vinculacion_inst_financiera ADD CONSTRAINT fk_vinculacion_inst_financiera_cab_consulta FOREIGN KEY ( vifi_codigoconsulta, vifi_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                      27.-Tabla Analisis detalle del vencido
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_analisis_detalle_vencido (
    adve_codigoconsulta        NUMBER NOT NULL,
    adve_numero_id_consulta    VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_analisis_detalle_vencido ADD CONSTRAINT pk_analisis_detalle_vencido PRIMARY KEY ( adve_codigoconsulta, adve_numero_id_consulta, adve_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_analisis_detalle_vencido ADD CONSTRAINT fk_analisis_detalle_vencido_cab_consulta FOREIGN KEY ( adve_codigoconsulta, adve_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                    28.-Tabla Analisis saldos por vencer sistema financiero
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_saldo_por_vencer_sis_fin (
    svsf_codigoconsulta       NUMBER NOT NULL,
    svsf_numero_id_consulta   VARCHAR2(13) NOT NULL,
    svsf_fechacorte           DATE,
    svsf_institucion          VARCHAR2(60),
    svsf_codigoinstitucioninv NUMBER(15, 2),
    svsf_totalporvencer       NUMBER(15, 2),
    svsf_porvencer0a1         NUMBER(15, 2),
    svsf_porvencer1a3         NUMBER(15, 2),
    svsf_porvencer3a6         NUMBER(15, 2),
    svsf_porvencer6a12        NUMBER(15, 2),
    svsf_porvencer12          NUMBER(15, 2),
    svsf_numeroregistro       NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_saldo_por_vencer_sis_fin ADD CONSTRAINT pk_saldo_por_vencer_sis_fin PRIMARY KEY ( svsf_codigoconsulta, svsf_numero_id_consulta, svsf_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_saldo_por_vencer_sis_fin ADD CONSTRAINT fk_saldo_por_vencer_sis_fin_cab_consulta FOREIGN KEY ( svsf_codigoconsulta, svsf_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                    29.-Tabla Contribuyente especial: Esta informacion ya no es proporcionada por la SBS
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_contribuyente_especial (
    cesp_codigoconsulta     NUMBER NOT NULL,
    cesp_numero_id_consulta VARCHAR2(13) NOT NULL,
    cesp_nombresujeto       VARCHAR2(100),
    cesp_provincia          VARCHAR2(40),
    cesp_fechanotificacion  VARCHAR2(10),
    cesp_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_contribuyente_especial ADD CONSTRAINT pk_contribuyente_especial PRIMARY KEY ( cesp_codigoconsulta, cesp_numero_id_consulta, cesp_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_contribuyente_especial ADD CONSTRAINT fk_contribuyente_especial_cab_consulta FOREIGN KEY ( cesp_codigoconsulta, cesp_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                               30.-Tabla WSO Graficar Evolucion Deuda 3 Sistemas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_grafico_evolucion_deuda (
    gede_codigoconsulta     NUMBER NOT NULL,
    gede_numero_id_consulta VARCHAR2(13) NOT NULL,
    gede_fechacorte         DATE,
    gede_total              NUMBER(15, 2),
    gede_vencidos           NUMBER(15, 2),
    gede_opcion             VARCHAR2(5),
    gede_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_grafico_evolucion_deuda ADD CONSTRAINT pk_grafico_evolucion_deuda PRIMARY KEY ( gede_codigoconsulta, gede_numero_id_consulta, gede_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_grafico_evolucion_deuda ADD CONSTRAINT fk_grafico_evolucion_deuda_cab_consulta FOREIGN KEY ( gede_codigoconsulta, gede_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                            31.-Tabla Información posterior a Fecha de Corte - Operaciones Canceladas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_info_operacion_cancelada (
    ioca_codigoconsulta     NUMBER NOT NULL,
    ioca_numero_id_consulta VARCHAR2(13) NOT NULL,
    ioca_fechacorte         DATE,
    ioca_institucion        VARCHAR2(60),
    ioca_numerooperacion    VARCHAR2(22),
    ioca_fechacancelacion   DATE,
    ioca_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_info_operacion_cancelada ADD CONSTRAINT pk_info_operacion_cancelada PRIMARY KEY ( ioca_codigoconsulta, ioca_numero_id_consulta, ioca_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_info_operacion_cancelada ADD CONSTRAINT fk_info_operacion_cancelada_cab_consulta FOREIGN KEY ( ioca_codigoconsulta, ioca_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                            32.-Tabla Información posterior a Fecha de Corte - Tarjetas Canceladas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_info_tarjeta_cancelada (
    itca_codigoconsulta     NUMBER NOT NULL,
    itca_numero_id_consulta VARCHAR2(13) NOT NULL,
    itca_fechacorte         DATE,
    itca_institucion        VARCHAR2(60),
    itca_numerotarjeta      VARCHAR2(22),
    itca_fechacancelacion   DATE,
    itca_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_info_tarjeta_cancelada ADD CONSTRAINT pk_info_tarjeta_cancelada PRIMARY KEY ( itca_codigoconsulta, itca_numero_id_consulta, itca_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_info_tarjeta_cancelada ADD CONSTRAINT fk_info_tarjeta_cancelada_cab_consulta FOREIGN KEY ( itca_codigoconsulta, itca_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                          33.-Tabla Sujeto Al Dia Infocom
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_sujeto_al_dia_infocom (
    sadi_codigoconsulta     NUMBER NOT NULL,
    sadi_numero_id_consulta VARCHAR2(13) NOT NULL,
    sadi_institucion        VARCHAR2(109),
    sadi_fechacorte         VARCHAR2(10),
    sadi_mensaje            VARCHAR2(27),
    sadi_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_sujeto_al_dia_infocom ADD CONSTRAINT pk_sujeto_al_dia_infocom PRIMARY KEY ( sadi_codigoconsulta, sadi_numero_id_consulta, sadi_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_sujeto_al_dia_infocom ADD CONSTRAINT fk_sujeto_al_dia_infocom_cab_consulta FOREIGN KEY ( sadi_codigoconsulta, sadi_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                          34.-Tabla MensajeTieneOpEnIfisLiquidadas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_msjtieneopenifisliquidada (
    ifil_codigoconsulta     NUMBER NOT NULL,
    ifil_numero_id_consulta VARCHAR2(13) NOT NULL,
    ifil_column1            VARCHAR2(310),
    ifil_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_msjtieneopenifisliquidada ADD CONSTRAINT pk_msjtieneopenifisliquidada PRIMARY KEY ( ifil_codigoconsulta, ifil_numero_id_consulta, ifil_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_msjtieneopenifisliquidada ADD CONSTRAINT fk_msjtieneopenifisliquidada_cab_consulta FOREIGN KEY ( ifil_codigoconsulta, ifil_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*--------------------------------------------------------------------------------------------------------------------------
                                                 35.-Tabla Score V4_V10
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_score_v4_v10 (
    s410_codigoconsulta     NUMBER NOT NULL,
    s410_numero_id_consulta VARCHAR2(13) NOT NULL,
    s410_score              NUMBER,
    s410_totalacum          NUMBER,
    s410_tasademalosacum    NUMBER(15, 2),
    s410_scoremin           NUMBER(15, 2),
    s410_scoremax           NUMBER(15, 2),
    s410_fechainicial       DATE,
    s410_fechafinal         DATE,
    s410_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_score_v4_v10 ADD CONSTRAINT pk_score_v4_v10 PRIMARY KEY ( s410_codigoconsulta, s410_numero_id_consulta, s410_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_score_v4_v10 ADD CONSTRAINT fk_score_v4_v10_cab_consulta FOREIGN KEY ( s410_codigoconsulta, s410_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );
----Comentarios coopcrea.analisis_reglas_productos
COMMENT ON COLUMN equifax.datamodel_cab_consulta_score_v4_v10.s410_score IS 'Puntaje score calculado por formula v4';

/*--------------------------------------------------------------------------------------------------------------------------
                                                 36.-Tabla Reclamo Sujeto
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_reclamo_sujeto (
    rsuj_codigoconsulta     NUMBER NOT NULL,
    rsuj_numero_id_consulta VARCHAR2(13) NOT NULL,
    rsuj_column1            VARCHAR2(597),
    rsuj_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_reclamo_sujeto ADD CONSTRAINT pk_reclamo_sujeto PRIMARY KEY ( rsuj_codigoconsulta, rsuj_numero_id_consulta, rsuj_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_reclamo_sujeto ADD CONSTRAINT fk_reclamo_sujeto_cab_consulta FOREIGN KEY ( rsuj_codigoconsulta, rsuj_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );
----Comentarios coopcrea.analisis_reglas_productos
COMMENT ON COLUMN equifax.datamodel_cab_consulta_reclamo_sujeto.rsuj_column1 IS 'Mensaje del reclamo realizado por el sujeto';

/*--------------------------------------------------------------------------------------------------------------------------
                                    37.-Tabla Deuda reportada por INFOCOM (excluyendo IESS)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_deuda_reportada_infocom (
    drin_codigoconsulta        NUMBER NOT NULL,
    drin_numero_id_consulta    VARCHAR2(13) NOT NULL,
    drin_institucion           VARCHAR2(200),
    drin_fechacorte            DATE,
    drin_tipodeudor            VARCHAR2(15),
    drin_total                 NUMBER(15, 2),
    drin_porvencer             NUMBER(15, 2),
    drin_nodevengaintinv       NUMBER(15, 2),
    drin_vencido               NUMBER(15, 2),
    drin_demandajudicial       NUMBER(15, 2),
    drin_carteracastigada      NUMBER(15, 2),
    drin_diasvencido           NUMBER,
    drin_codigoinstitucioninv  NUMBER,
    drin_codtipodeudorinv      VARCHAR2(1),
    drin_numero_id_consultainv VARCHAR2(13),
    drin_nombresujetoinv       VARCHAR2(150),
    drin_numeroregistro        NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_deuda_reportada_infocom ADD CONSTRAINT pk_deuda_reportada_infocom PRIMARY KEY ( drin_codigoconsulta, drin_numero_id_consulta, drin_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_deuda_reportada_infocom ADD CONSTRAINT fk_deuda_reportada_infocom_cab_consulta FOREIGN KEY ( drin_codigoconsulta, drin_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
          38.-Tabla Deuda Refinanciada Infocom: Actualmente el sistema comercial no nos entrega esta informacion
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_deuda_refinanciada_infocom (
    refi_codigoconsulta     NUMBER NOT NULL,
    refi_numero_id_consulta VARCHAR2(13) NOT NULL,
    refi_institucion        VARCHAR2(80),
    refi_fecha              VARCHAR2(10),
    refi_observacion        VARCHAR2(30),
    refi_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_deuda_refinanciada_infocom ADD CONSTRAINT pk_deuda_refinanciada_infocom PRIMARY KEY ( refi_codigoconsulta, refi_numero_id_consulta, refi_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_deuda_refinanciada_infocom ADD CONSTRAINT fk_deuda_refinanciada_infocom_cab_consulta FOREIGN KEY ( refi_codigoconsulta, refi_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
39.-Tabla Deuda reportada por Seguridad Social: Segmento no envia informacion, ya que el IESS no esta reportando actualmente
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_deuda_seguridad_social (
    dsso_codigoconsulta         NUMBER NOT NULL,
    dsso_numero_id_consulta     VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_deuda_seguridad_social ADD CONSTRAINT pk_deuda_seguridad_social PRIMARY KEY ( dsso_codigoconsulta, dsso_numero_id_consulta, dsso_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_deuda_seguridad_social ADD CONSTRAINT fk_deuda_seguridad_social_cab_consulta FOREIGN KEY ( dsso_codigoconsulta, dsso_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
     40.-Tabla Informacion SBS-BIESS (Segmento no envia informacion, ya que el IESS no esta reportando actualmente)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_informacion_sbs_biess (
    isbi_codigoconsulta     NUMBER NOT NULL,
    isbi_numero_id_consulta VARCHAR2(13) NOT NULL,
    isbi_nrooperacion       VARCHAR2(22),
    isbi_acreedor           VARCHAR2(10),
    isbi_fechacorte         DATE,
    isbi_tipodeudor         VARCHAR2(10),
    isbi_tipocredito        VARCHAR2(15),
    isbi_saldodeuda         NUMBER(15, 2),
    isbi_valorporvencer     NUMBER(15, 2),
    isbi_valorvencido       NUMBER,
    isbi_cuotavigente       NUMBER(15, 2),
    isbi_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_informacion_sbs_biess ADD CONSTRAINT pk_informacion_sbs_biess PRIMARY KEY ( isbi_codigoconsulta, isbi_numero_id_consulta, isbi_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_informacion_sbs_biess ADD CONSTRAINT fk_informacion_sbs_biess_cab_consulta FOREIGN KEY ( isbi_codigoconsulta, isbi_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
     41.-Tabla Informacion BIESS HISTORIA (Segmento no envia informacion, ya que el IESS no esta reportando actualmente)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_informacion_biess_historia (
    ibhi_codigoconsulta     NUMBER NOT NULL,
    ibhi_numero_id_consulta VARCHAR2(13) NOT NULL,
    ibhi_tipodeudaparam     VARCHAR2(50),
    ibhi_mesesatrasparam    NUMBER,
    ibhi_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_informacion_biess_historia ADD CONSTRAINT pk_informacion_biess_historia PRIMARY KEY ( ibhi_codigoconsulta, ibhi_numero_id_consulta, ibhi_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_informacion_biess_historia ADD CONSTRAINT fk_informacion_biess_historia_cab_consulta FOREIGN KEY ( ibhi_codigoconsulta, ibhi_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                            42.-Tabla Valor deuda total en los 3 segmentos SIN IESS 360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_deuda_total_tres_segmentos (
    dtse_codigoconsulta     NUMBER NOT NULL,
    dtse_numero_id_consulta VARCHAR2(13) NOT NULL,
    dtse_titulo             VARCHAR2(50),
    dtse_titulowsinv        VARCHAR2(50),
    dtse_porvencer          NUMBER(15, 2),
    dtse_nodevengaint       NUMBER(15, 2),
    dtse_vencido            NUMBER(15, 2),
    dtse_total              NUMBER(15, 2),
    dtse_demandajudicial    NUMBER(15, 2),
    dtse_carteracastigada   NUMBER(15, 2),
    dtse_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_deuda_total_tres_segmentos ADD CONSTRAINT pk_deuda_total_tres_segmentos PRIMARY KEY ( dtse_codigoconsulta, dtse_numero_id_consulta, dtse_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_deuda_total_tres_segmentos ADD CONSTRAINT fk_deuda_total_tres_segmentos_cab_consulta FOREIGN KEY ( dtse_codigoconsulta, dtse_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                     43.-Tabla Cuota estimada Mensual Web
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_cuota_estimada_mensual_web (
    cweb_codigoconsulta             NUMBER NOT NULL,
    cweb_numero_id_consulta         VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_cuota_estimada_mensual_web ADD CONSTRAINT pk_cuota_estimada_mensual_web PRIMARY KEY ( cweb_codigoconsulta, cweb_numero_id_consulta, cweb_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_cuota_estimada_mensual_web ADD CONSTRAINT fk_cuota_estimada_mensual_web_cab_consulta FOREIGN KEY ( cweb_codigoconsulta, cweb_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                44.-Tabla Garantias personales codeudores operaciones no vigentes
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_gar_personales_no_vigentes (
    gpng_codigoconsulta     NUMBER NOT NULL,
    gpng_numero_id_consulta VARCHAR2(13) NOT NULL,
    gpng_tipodeudor         VARCHAR2(60),
    gpng_fechaconcesion     DATE,
    gpng_fechaeliminacin    DATE,
    gpng_numerodocumento    VARCHAR2(13),
    gpng_nombresujeto       VARCHAR2(300),
    gpng_institucion        VARCHAR2(60),
    gpng_numerooperacion    VARCHAR2(22),
    gpng_valoroperacion     NUMBER(15, 2),
    gpng_fechacancelacin    DATE,
    gpng_fechacorteinv      DATE,
    gpng_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_gar_personales_no_vigentes ADD CONSTRAINT pk_gar_personales_no_vigentes PRIMARY KEY ( gpng_codigoconsulta, gpng_numero_id_consulta, gpng_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_gar_personales_no_vigentes ADD CONSTRAINT fk_gar_personales_no_vigentes_cab_consulta FOREIGN KEY ( gpng_codigoconsulta, gpng_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                         45.-Tabla Indicador COVID0
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_indicador_covid (
    icov_codigoconsulta     NUMBER NOT NULL,
    icov_numero_id_consulta VARCHAR2(13) NOT NULL,
    icov_fecha              VARCHAR2(10),
    icov_escenario1         NUMBER,
    icov_incomepredictor    NUMBER(15, 2),
    icov_cuotafinanciera    VARCHAR2(100),
    icov_indicadorcovid     VARCHAR2(16),
    icov_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_indicador_covid ADD CONSTRAINT pk_indicador_covid PRIMARY KEY ( icov_codigoconsulta, icov_numero_id_consulta, icov_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_indicador_covid ADD CONSTRAINT fk_indicador_covid_cab_consulta FOREIGN KEY ( icov_codigoconsulta, icov_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                         46.-Tabla DetalleDeudaActualReportadaRFR360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_detalle_deuda_reportada_rfr (
    drfr_codigoconsulta     NUMBER NOT NULL,
    drfr_numero_id_consulta VARCHAR2(13) NOT NULL,
    drfr_institucion        VARCHAR2(200),
    drfr_fechacorte         VARCHAR2(10),
    drfr_tiporiesgo         VARCHAR2(15),
    drfr_tipocredito        VARCHAR2(15),
    drfr_cupo_montooriginal NUMBER(15, 2),
    drfr_fechaapertura      VARCHAR2(10),
    drfr_fechavencimiento   VARCHAR2(10),
    drfr_calif_propia       VARCHAR2(1),
    drfr_totalvencer        NUMBER(15, 2),
    drfr_ndi                NUMBER(15, 2),
    drfr_totalvencido       NUMBER(15, 2),
    drfr_demanda_judicial   NUMBER(15, 2),
    drfr_cartera_castigada  NUMBER(15, 2),
    drfr_saldodeuda         NUMBER(15, 2),
    drfr_cuotamensual       NUMBER(15, 2),
    drfr_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_detalle_deuda_reportada_rfr ADD CONSTRAINT pk_detalle_deuda_reportada_rfr PRIMARY KEY ( drfr_codigoconsulta, drfr_numero_id_consulta, drfr_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_detalle_deuda_reportada_rfr ADD CONSTRAINT fk_detalle_deuda_reportada_rfr_cab_consulta FOREIGN KEY ( drfr_codigoconsulta, drfr_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                         47.-Tabla DetalleDeudaActualReportadaSBS360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_detalle_deuda_reportada_sbs (
    dsbs_codigoconsulta     NUMBER NOT NULL,
    dsbs_numero_id_consulta VARCHAR2(13) NOT NULL,
    dsbs_institucion        VARCHAR2(80),
    dsbs_fechacorte         VARCHAR2(10),
    dsbs_tiporiesgo         VARCHAR2(60),
    dsbs_tipocredito        VARCHAR2(25),
    dsbs_cupo_montooriginal NUMBER(15, 2),
    dsbs_fechaapertura      VARCHAR2(10),
    dsbs_fechavencimiento   VARCHAR2(10),
    dsbs_calif_propia       VARCHAR2(1),
    dsbs_totalvencer        NUMBER(15, 2),
    dsbs_ndi                NUMBER(15, 2),
    dsbs_totalvencido       NUMBER(15, 2),
    dsbs_demanda_judicial   NUMBER(15, 2),
    dsbs_cartera_castigada  NUMBER(15, 2),
    dsbs_saldodeuda         NUMBER(15, 2),
    dsbs_cuotamensual       NUMBER(15, 2),
    dsbs_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_detalle_deuda_reportada_sbs ADD CONSTRAINT pk_detalle_deuda_reportada_sbs PRIMARY KEY ( dsbs_codigoconsulta, dsbs_numero_id_consulta, dsbs_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_detalle_deuda_reportada_sbs ADD CONSTRAINT fk_detalle_deuda_reportada_sbs_cab_consulta FOREIGN KEY ( dsbs_codigoconsulta, dsbs_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                         48.-Tabla DetalleDeudaActualReportadaSICOM360
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_det_deuda_reportada_sicom (
    ddrs_codigoconsulta     NUMBER NOT NULL,
    ddrs_numero_id_consulta VARCHAR2(13) NOT NULL,
    ddrs_institucion        VARCHAR2(200),
    ddrs_fechacorte         VARCHAR2(10),
    ddrs_tiporiesgo         VARCHAR2(15),
    ddrs_tipocredito        VARCHAR2(15),
    ddrs_cupo_montooriginal NUMBER(15, 2),
    ddrs_fechaapertura      VARCHAR2(10),
    ddrs_fechavencimiento   VARCHAR2(10),
    ddrs_calif_propia       VARCHAR2(1),
    ddrs_totalvencer        NUMBER(15, 2),
    ddrs_ndi                NUMBER(15, 2),
    ddrs_totalvencido       NUMBER(15, 2),
    ddrs_demanda_judicial   NUMBER(15, 2),
    ddrs_cartera_castigada  NUMBER(15, 2),
    ddrs_saldodeuda         NUMBER(15, 2),
    ddrs_cuotamensual       NUMBER(15, 2),
    ddrs_numeroregistro     NUMBER
);
---Constraints
ALTER TABLE equifax.datamodel_cab_consulta_det_deuda_reportada_sicom ADD CONSTRAINT pk_det_deuda_reportada_sicom PRIMARY KEY ( ddrs_codigoconsulta, ddrs_numero_id_consulta, ddrs_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_det_deuda_reportada_sicom ADD CONSTRAINT fk_det_deuda_reportada_sicom_cab_consulta FOREIGN KEY ( ddrs_codigoconsulta, ddrs_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                        49.-Tabla Evolucion Historica y Dist Endeudamiento RFR
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_evo_his_endeudamiento_rfr (
    erfr_codigoconsulta               NUMBER NOT NULL,
    erfr_numero_id_consulta           VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_evo_his_endeudamiento_rfr ADD CONSTRAINT pk_evo_his_endeudamiento_rfr PRIMARY KEY ( erfr_codigoconsulta, erfr_numero_id_consulta, erfr_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_evo_his_endeudamiento_rfr ADD CONSTRAINT fk_evo_his_endeudamiento_rfr_cab_consulta FOREIGN KEY ( erfr_codigoconsulta, erfr_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                                    50.-Tabla Evolucion Historica y Dist Endeudamiento SICOM
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_evo_his_endeudamiento_sicom (
    esic_codigoconsulta               NUMBER NOT NULL,
    esic_numero_id_consulta           VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_evo_his_endeudamiento_sicom ADD CONSTRAINT pk_evo_his_endeudamiento_sicom PRIMARY KEY ( esic_codigoconsulta, esic_numero_id_consulta, esic_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_evo_his_endeudamiento_sicom ADD CONSTRAINT fk_evo_his_endeudamiento_sicom_cab_consulta FOREIGN KEY ( esic_codigoconsulta, esic_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
                            51.-Tabla Factores que influyen ScoreV4 - Scorev4 - B (IMPORTANTE)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_factores_influyen_scorev4 (
    scv4_codigoconsulta                       NUMBER NOT NULL,
    scv4_numero_id_consulta                   VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_factores_influyen_scorev4 ADD CONSTRAINT pk_factores_influyen_scorev4 PRIMARY KEY ( scv4_codigoconsulta, scv4_numero_id_consulta, scv4_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_factores_influyen_scorev4 ADD CONSTRAINT fk_factores_influyen_scorev4_cab_consulta FOREIGN KEY ( scv4_codigoconsulta, scv4_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );

/*------------------------------------------------------------------------------------------------------------------------
     52.-Tabla Recursivo analisis operaciones deuda historica Educativo 360 (ObtenerNivelDetalleOperacionesYEntidades)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE equifax.datamodel_cab_consulta_analisis_ope_deuda_hist_edu (
    aedu_codigoconsulta         NUMBER NOT NULL,
    aedu_numero_id_consulta     VARCHAR2(13) NOT NULL,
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
ALTER TABLE equifax.datamodel_cab_consulta_analisis_ope_deuda_hist_edu ADD CONSTRAINT pk_analisis_ope_deuda_hist_edu PRIMARY KEY ( aedu_codigoconsulta, aedu_numero_id_consulta, aedu_numeroregistro );
ALTER TABLE equifax.datamodel_cab_consulta_analisis_ope_deuda_hist_edu ADD CONSTRAINT fk_analisis_ope_deuda_hist_edu_cab_consulta FOREIGN KEY ( aedu_codigoconsulta, aedu_numero_id_consulta )REFERENCES equifax.datamodel_cab_consulta ( ccon_codigoconsulta, ccon_numero_id_consulta );




----Borrado de tablas
--drop table equifax.datamodel_cab_consulta_historicoscore;
--drop table equifax.datamodel_cab_consulta;

describe conf_canal;