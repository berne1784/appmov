------------------------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 15-FEBRERO-2023
-- Descripcion: Nuevas tablas para guardar información de Equifax 360 para Modelo de TC
------------------------------------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                                        DROP TABLES
*--------------------------------------------------------------------------------------------------------------------------*/
--drop table coopcrea.eq360_det_deu_act_rep_infocom;
--drop table coopcrea.eq360_score_v4_v10_res;

/*--------------------------------------------------------------------------------------------------------------------------
                                1.- Recursivo Composicion estructura de vencimiento 3600
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_comp_estructura_ven (
    id_codigo_consulta     NUMBER NOT NULL,
    numero_id_consultada   VARCHAR2(13) NOT NULL,
    fechacorte             VARCHAR2(30),
    institucion            VARCHAR2(200),
    porvencer              NUMBER(16, 2),
    vencido                NUMBER(16, 2),
    nodevengaint           NUMBER(16, 2),
    saldodeuda             NUMBER(16, 2),
    demandajudicial        NUMBER(16, 2),
    carteracastigada       NUMBER(16, 2),
    codigoinstitucionparam NUMBER,
    acuerdoconcordatorio   VARCHAR2(200),
    institucionparam       VARCHAR2(200),
    opcion                 VARCHAR2(15),
    opcionparam            VARCHAR2(15),
    num_reg                NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_comp_estructura_ven ADD CONSTRAINT FK_COM_EST_VEN_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_comp_estructura_ven.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_comp_estructura_ven.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                                2.- Ultima consulta al reporte
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_ultima_consulta_reporte (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    usuario              VARCHAR2(50),
    fechaultimaconsulta  VARCHAR2(30),
    mensajeerror         VARCHAR2(300),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_ultima_consulta_reporte ADD CONSTRAINT FK_ULTIMA_CONSULTA_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_ultima_consulta_reporte.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_ultima_consulta_reporte.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                                3.- Indicador COVID 360 V2
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_indicador_covid360 (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    indicadorcovid       NUMBER,
    ingreso              NUMBER(16, 2),
    cuotafinanciera      NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_indicador_covid360 ADD CONSTRAINT FK_INDICADOR_COVID_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_indicador_covid360.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_indicador_covid360.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                                4.- Historico Score 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_historico_score (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    retroactivo          VARCHAR2(50),
    score                NUMBER,
    gmin                 NUMBER,
    gmax                 NUMBER,
    ymin                 NUMBER,
    ymax                 NUMBER,
    rmin                 NUMBER,
    rmax                 NUMBER,
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_historico_score ADD CONSTRAINT FK_HISTORICO_SCORE_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_historico_score.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_historico_score.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            5.- Historico Vencidos Comercial 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_historico_vencidos_comercial (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    retroactivo          VARCHAR2(50),
    saldovencido         NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_historico_vencidos_comercial ADD CONSTRAINT FK_HISTORICO_COMERCIAL_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_historico_vencidos_comercial.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_historico_vencidos_comercial.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            6.- Historico Endeudamiento Financiero 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_historico_endeudamiento_financiero (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    retroactivo          VARCHAR2(50),
    saldototal           NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_historico_endeudamiento_financiero ADD CONSTRAINT FK_HISTORICO_ENDFINAN_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_historico_endeudamiento_financiero.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_historico_endeudamiento_financiero.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            7.- Historico Endeudamiento Comercial 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_historico_endeudamiento_comercial (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    retroactivo          VARCHAR2(50),
    saldototal           NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_historico_endeudamiento_comercial ADD CONSTRAINT FK_HISTORICO_ENDCOM_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_historico_endeudamiento_comercial.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_historico_endeudamiento_comercial.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            8.- Historico Vencidos Financiero 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_historico_vencidos_financiero (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    retroactivo          VARCHAR2(50),
    saldovencido         NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_historico_vencidos_financiero ADD CONSTRAINT FK_HISTORICO_VENFINAN_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_historico_vencidos_financiero.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_historico_vencidos_financiero.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            9.- Historico Cuota Estimada 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_historico_cuota_estimada (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    orden                NUMBER,
    retroactivo          VARCHAR2(50),
    cuotamensual         NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_historico_cuota_estimada ADD CONSTRAINT FK_HISTORICO_COUTAESTIMADA_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_historico_cuota_estimada.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_historico_cuota_estimada.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            10.- Historico Acreedores 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_historico_acreedores (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    retroactivo          VARCHAR2(50),
    acreedores           NUMBER,
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_historico_acreedores ADD CONSTRAINT FK_HISTORICO_ACREEDORES_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_historico_acreedores.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_historico_acreedores.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            11.- Analisis de Saldos por Vencer 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_analisis_saldos_por_vencer (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    periodooperacion     VARCHAR2(50),
    cantidadoperaciones  NUMBER,
    saldosporvencer      NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_analisis_saldos_por_vencer ADD CONSTRAINT FK_ANALISIS_POR_VENCER_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_analisis_saldos_por_vencer.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_analisis_saldos_por_vencer.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            12.- Informacion SRI 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_informacion_sri (
    id_codigo_consulta         NUMBER NOT NULL,
    numero_id_consultada       VARCHAR2(13) NOT NULL,
    nombre                     VARCHAR2(150),
    actividad                  VARCHAR2(300),
    ruc                        VARCHAR2(13),
    direccion                  VARCHAR2(100),
    estadocontribuyente        VARCHAR2(50),
    clasecontribuyente         VARCHAR2(50),
    codigociiu                 VARCHAR2(30),
    fechainicioactividades     VARCHAR2(30),
    fechasuspencionactividades VARCHAR2(30),
    numeroestablecimiento      NUMBER(4),
    obligado                   VARCHAR2(2),
    nombrefantasiacomercial    VARCHAR2(100),
    num_reg                    NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_informacion_sri ADD CONSTRAINT FK_INFO_SRI_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_informacion_sri.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_informacion_sri.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            13.- Resumen Protestos y Morosidades 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_resumen_protestos_morosidades (
    id_codigo_consulta     NUMBER NOT NULL,
    numero_id_consultada   VARCHAR2(13) NOT NULL,
    morosidades            NUMBER,
    protestos              NUMBER,
    montototalmorosidades  NUMBER(16, 2),
    totalnumerooperaciones NUMBER,
    num_reg                NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_resumen_protestos_morosidades ADD CONSTRAINT FK_RES_PROTYMOROSIDADES_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_resumen_protestos_morosidades.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_resumen_protestos_morosidades.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            14.- Datos Resumen Informe 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_datos_resumen_informe (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    montototalopeimpagos NUMBER(16, 2),
    numtotalopeimpagos   NUMBER,
    tipo                 VARCHAR2(30),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_datos_resumen_informe ADD CONSTRAINT FK_DATOSRESUMEN_INFORME_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_datos_resumen_informe.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_datos_resumen_informe.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                        15.- Recursivo Composicion estructura de vencimiento 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_rec_comp_estructura_ven (
    id_codigo_consulta     NUMBER NOT NULL,
    numero_id_consultada   VARCHAR2(13) NOT NULL,
    fechacorte             VARCHAR2(30),
    institucion            VARCHAR2(200),
    porvencer              NUMBER(16, 2),
    vencido                NUMBER(16, 2),
    nodevangaint           NUMBER(16, 2),
    saldodeuda             NUMBER(16, 2),
    demandajudicial        NUMBER(16, 2),
    carteracastigada       NUMBER(16, 2),
    codigoinstitucionparam NUMBER,
    acuerdoconcordatorio   VARCHAR2(100),
    institucionparam       VARCHAR2(200),
    opcion                 VARCHAR2(20),
    opcionparam            VARCHAR2(20),
    num_reg                NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_rec_comp_estructura_ven ADD CONSTRAINT FK_REC_COMP_ESTRUCTURA_VEN_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_rec_comp_estructura_ven.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_rec_comp_estructura_ven.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                        16.- Ultimas 10 operaciones canceladas
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_ult_10operaciones_canceladas (
    id_codigo_consulta     NUMBER NOT NULL,
    numero_id_consultada   VARCHAR2(13) NOT NULL,
    codigoinstitucioninv   NUMBER,
    institucion            VARCHAR2(150),
    numerooperaciones      VARCHAR2(30),
    valororiginal          NUMBER(16, 2),
    codformacancelacioninv VARCHAR2(3),
    formacancelacion       VARCHAR2(30),
    fechacancelacion       VARCHAR2(30),
    num_reg                NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_ult_10operaciones_canceladas ADD CONSTRAINT FK_ULT_OPER_CANCELADAS_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_ult_10operaciones_canceladas.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_ult_10operaciones_canceladas.numero_id_consultada IS 'Numero de cedula de la persona consultada';

---Modificado: 21/03/2023
ALTER TABLE COOPCREA.eq360_ult_10operaciones_canceladas MODIFY formacancelacion VARCHAR2( 100 );

/*--------------------------------------------------------------------------------------------------------------------------
                                        17.- WSO Graficar Evolucion Deuda
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_wso_graficar_evo_deuda (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    fechacorte           VARCHAR2(30),
    total                NUMBER(16, 2),
    vencidos             NUMBER(16, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_wso_graficar_evo_deuda ADD CONSTRAINT FK_WSO_EVO_GRAFICA_DEU_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_wso_graficar_evo_deuda.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_wso_graficar_evo_deuda.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            18.- Sujeto Al Dia Infocom
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_sujeto_al_dia_infocom (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    institucion          VARCHAR2(150),
    fechacorte           VARCHAR2(30),
    mensaje              VARCHAR2(300),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_sujeto_al_dia_infocom ADD CONSTRAINT FK_SUJETO_ALDIA_INFOCOM_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_sujeto_al_dia_infocom.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_sujeto_al_dia_infocom.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            19.- Grafico evolucion total y vencida2
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_grafica_evo_total_vencida (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    mesesatrasparam      NUMBER,
    tipodeudaparam       VARCHAR2(5),
    tienedatos           NUMBER(4),
    nombrereporte        VARCHAR2(100),
    nombretipodeudorinv  VARCHAR2(20),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_grafica_evo_total_vencida ADD CONSTRAINT FK_GRAF_EVO_TOT_VEN_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_grafica_evo_total_vencida.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_grafica_evo_total_vencida.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            20.- DetalleDeudaActualReportadaRFR360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_det_deu_act_rep_rfr360 (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    institucion          VARCHAR2(100),
    fecha_de_corte       VARCHAR2(30),
    tipo_riesgo          VARCHAR2(20),
    tipo_credito         VARCHAR2(30),
    cupo_monto_original  NUMBER(15, 2),
    fecha_apertura       VARCHAR2(30),
    fecha_vencimiento    VARCHAR2(30),
    calif_propia         VARCHAR2(5),
    total_vencer         NUMBER(15, 2),
    ndi                  NUMBER(15, 2),
    total_vencido        NUMBER(15, 2),
    dem_jud              NUMBER(15, 2),
    cart_cast            NUMBER(15, 2),
    saldo_deuda          NUMBER(15, 2),
    cuota_mensual        NUMBER(15, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_det_deu_act_rep_rfr360 ADD CONSTRAINT FK_DET_DEU_ACT_REP_RFR_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_det_deu_act_rep_rfr360.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_det_deu_act_rep_rfr360.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            21.- DetalleDeudaActualReportadaSBS360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_det_deu_act_rep_sbs360 (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    institucion          VARCHAR2(100),
    fecha_de_corte       VARCHAR2(30),
    tipo_riesgo          VARCHAR2(20),
    tipo_credito         VARCHAR2(30),
    cupo_monto_original  NUMBER(15, 2),
    fecha_apertura       VARCHAR2(30),
    fecha_vencimiento    VARCHAR2(30),
    calif_propia         VARCHAR2(5),
    total_vencer         NUMBER(15, 2),
    ndi                  NUMBER(15, 2),
    total_vencido        NUMBER(15, 2),
    dem_jud              NUMBER(15, 2),
    cart_cast            NUMBER(15, 2),
    saldo_deuda          NUMBER(15, 2),
    cuota_mensual        NUMBER(15, 2),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_det_deu_act_rep_sbs360 ADD CONSTRAINT FK_DET_DEU_ACT_REP_SBS_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_det_deu_act_rep_sbs360.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_det_deu_act_rep_sbs360.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                        22.- Recursivo Detalle distribucion endeudamiento Educativo 3600 (Revisar con Santiago)
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_det_dis_endeudamiento_educativo (
    id_codigo_consulta     NUMBER NOT NULL,
    numero_id_consultada   VARCHAR2(13) NOT NULL,
    fechacorte             VARCHAR2(30),
    fechacorteparam        VARCHAR2(30),
    codigoinstitucionparam NUMBER,
    institucion            VARCHAR2(150),
    tipocreditoparam       VARCHAR2(10),
    saldodeuda             NUMBER(16, 2),
    demandajudicial        NUMBER(16, 2),
    carteracastigada       NUMBER(16, 2),
    titular                NUMBER(16, 2),
    garante                NUMBER(16, 2),
    codeudor               NUMBER(16, 2),
    tarjetacredito         NUMBER(16, 2),
    acuerdoconcordatorio   VARCHAR2(50),
    detalle                VARCHAR2(20),
    resaltadainv           VARCHAR2(3),
    opcion                 VARCHAR2(10),
    opcionparam            VARCHAR2(10),
    num_reg                NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_det_dis_endeudamiento_educativo ADD CONSTRAINT FK_DET_DIS_END_EDUCATIVO_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_det_dis_endeudamiento_educativo.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_det_dis_endeudamiento_educativo.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            23.- Evolucion Historica y Dist Endeudamiento SICOM
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_evo_hist_dist_endeudamiento (
    id_codigo_consulta           NUMBER NOT NULL,
    numero_id_consultada         VARCHAR2(13) NOT NULL,
    fechacorte                   VARCHAR2(30),
    nom_institucion              VARCHAR2(150),
    tipo_deudor                  VARCHAR2(50),
    val_x_vencer                 NUMBER(16, 2),
    val_vencido                  NUMBER(16, 2),
    val_ndi                      NUMBER(16, 2),
    val_dem_judicial             NUMBER(16, 2),
    val_cart_castigada           NUMBER(16, 2),
    num_dias_vencido_actualizado NUMBER,
    num_reg                      NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_evo_hist_dist_endeudamiento ADD CONSTRAINT FK_EVO_HIST_DISENDEUDAMIENTO_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_evo_hist_dist_endeudamiento.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_evo_hist_dist_endeudamiento.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                            24.- Factores que influyen ScoreV4 (REVISAR)
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_fact_influyen_scorev4 (
    id_codigo_consulta       NUMBER NOT NULL,
    numero_id_consultada     VARCHAR2(13) NOT NULL,
    segmento                 VARCHAR2(5),
    cupotarjetacredito       NUMBER(16, 2),
    tiempodesdeprimercredito NUMBER,
    utilizaciontc            NUMBER(16, 2),
    deudatotal               NUMBER(16, 2),
    maximomontootorgado      NUMBER(16, 2),
    diadeatraso              NUMBER,
    ratiodeudareciente       NUMBER(6, 2),
    tiemposinoperaciones     NUMBER,
    ratiodeudavencida        NUMBER(6, 2),
    presenciaconsultas       NUMBER,
    presenciamora            NUMBER,
    num_reg                  NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_fact_influyen_scorev4 ADD CONSTRAINT FK_FACTS_INFLUYEN_SCOREV4_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_fact_influyen_scorev4.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_fact_influyen_scorev4.numero_id_consultada IS 'Numero de cedula de la persona consultada';

---Modicado: 21/03/2023
ALTER TABLE coopcrea.eq360_fact_influyen_scorev4 ADD cantidadoperacionessinmora NUMBER DEFAULT 0;

ALTER TABLE coopcrea.eq360_fact_influyen_scorev4 ADD cantidadoperacionesconmora NUMBER DEFAULT 0;

ALTER TABLE coopcrea.eq360_fact_influyen_scorev4 ADD valordeudasvencidas NUMBER(16, 2) DEFAULT 0;

ALTER TABLE coopcrea.eq360_fact_influyen_scorev4 ADD valordeudascastigadasdemandajudicial NUMBER DEFAULT 0;

/*--------------------------------------------------------------------------------------------------------------------------
                                        25.- Creditos otorgados 12 ultimos meses Educativo 3600
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_cred_otgds_12ult_meses_edu (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    codigoinstitucioninv NUMBER,
    institucion          VARCHAR2(150),
    estadooperacion      VARCHAR2(30),
    tipocredito          VARCHAR2(30),
    valoroperacion       NUMBER(16, 2),
    titular              NUMBER(16, 2),
    codeudor             NUMBER(16, 2),
    garante              NUMBER(16, 2),
    fechaconcesion       VARCHAR2(30),
    fechavencimiento     VARCHAR2(30),
    codestadoopinv       VARCHAR2(3),
    codtipocreditoinv    VARCHAR2(3),
    codtipodeudorinv     VARCHAR2(3),
    codcalificacioninv   VARCHAR2(50),
    num_reg              NUMBER
);
-----FK
ALTER TABLE COOPCREA.eq360_cred_otgds_12ult_meses_edu ADD CONSTRAINT FK_CRED_12ULTMESES_EDUCATIVO_CABCONSULTAS FOREIGN KEY (id_codigo_consulta, numero_id_consultada) REFERENCES COOPCREA.eq360_cabecera_consultas (id_codigo_consulta, numero_id_consultada);
-----Comentarios
COMMENT ON COLUMN COOPCREA.eq360_cred_otgds_12ult_meses_edu.id_codigo_consulta IS 'Codigo que retorna al realizar la consulta';
COMMENT ON COLUMN COOPCREA.eq360_cred_otgds_12ult_meses_edu.numero_id_consultada IS 'Numero de cedula de la persona consultada';

/*--------------------------------------------------------------------------------------------------------------------------
                                        SE AGREGA CAMPOS EN coopcrea.eq360_cabecera_consultas
*--------------------------------------------------------------------------------------------------------------------------*/
alter table coopcrea.eq360_cabecera_consultas add xmlrequest clob DEFAULT EMPTY_CLOB();
alter table coopcrea.eq360_cabecera_consultas add xmlresponse clob DEFAULT EMPTY_CLOB();

--Comentarios
COMMENT ON COLUMN coopcrea.eq360_cabecera_consultas.xmlrequest IS 'Guarda el xml de solicitud al realizar la consulta del Buro de Credito TC';
COMMENT ON COLUMN coopcrea.eq360_cabecera_consultas.xmlresponse IS 'Guarda el xml de respuesta al realizar la consulta del Buro de Credito TC';


/*--------------------------------------------------------------------------------------------------------------------------
                                        REPROCESO DE CONSULTA Y GUARDAR INFORMACION EQ360 TC
*--------------------------------------------------------------------------------------------------------------------------*/
----Fecha: 22/02/2023
select * from coopcrea.eq360_cabecera_consultas 
where trunc(fecha_consulta) between to_date('22/02/2023','dd/mm/yyyy') and sysdate;

----Solicitudes Aprobadas
select count(1)--cab.* 
from coopcrea.eq360_cabecera_consultas cab
where fecha_consulta = (select max(fecha_consulta) from coopcrea.eq360_cabecera_consultas where numero_id_consultada = cab.numero_id_consultada)
and codigo_socio = (select codigo_socio from tc_solicitud_tc where estado_cred='D' and codigo_socio = cab.codigo_socio)
order by cab.fecha_consulta;

select * from eq360_cabecera_consultas where codigo_socio = 264043;

select * from tc_solicitud_tc where estado_cred='A';

select * from socios where mcli_numero_id='0105367189';

select *
from coopcrea.eq360_cabecera_consultas
where length(xmlrequest) > 0;


DESCRIBE coopcrea.eq360_cabecera_consultas;
/*--------------------------------------------------------------------------------------------------------------------------
                                        TABLA QUE GUARDA LAS TRAMAS DE CONSULTAS EQUIFAX 360
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_tramas_consultas (
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    tipo_identificacion  VARCHAR2(1),
    es_socio             VARCHAR2(1),
    codigo_socio         NUMBER(15),
    codigo_empresa       NUMBER(4),
    codigo_agencia       NUMBER(4),
    codigo_sucursal      NUMBER(4),
    codigo_usuario       NUMBER(5),
    nombre_maquina       VARCHAR2(100),
    fecha_consulta       DATE,
    codigo_canal         NUMBER NOT NULL,
    xmlrequest           CLOB DEFAULT empty_clob(),
    xmlresponse          CLOB DEFAULT empty_clob(),
    estado               NUMBER(1) DEFAULT 0
        CONSTRAINT ck_estado_tramas_eq360 CHECK ( estado IN ( 1, 0 ) ) --Si procesa la trama de respuesta. 1=Si, 0=No
);
---Primary Key
ALTER TABLE COOPCREA.eq360_tramas_consultas ADD CONSTRAINT PK_TRAMAS_EQ360 PRIMARY KEY (id_codigo_consulta, codigo_socio, numero_id_consultada, fecha_consulta);


--DROP TABLE eq360_tramas_consultas;

--Verifica las tramas consultadas del Socio
select count(*) as contador 
from eq360_tramas_consultas 
where numero_id_consultada='1900627397' and codigo_socio=264043;

select * from eq360_tramas_consultas order by id_codigo_consulta;
/*--------------------------------------------------------------------------------------------------------------------------
                                TABLA AUDITORIA REPROCESO CONSULTAS EQUIFAX 360 - BATCH
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.eq360_audi_reprocesa_consultas (
    num_reg              NUMBER NOT NULL,
    id_codigo_consulta   NUMBER NOT NULL,
    numero_id_consultada VARCHAR2(13) NOT NULL,
    codigo_socio         NUMBER,
    es_socio             VARCHAR2(1)
        CONSTRAINT ck_es_socio CHECK ( es_socio IN ( 'S', 'C', 'N' ) ),
    fecha_sistema        TIMESTAMP,
    mensaje_reproceso    VARCHAR2(4000),
    json_request         VARCHAR2(1000),
    json_response        VARCHAR2(4000),
    codigo_canal         NUMBER
);
--CONSTRAINT PRIMARY KEY
ALTER TABLE coopcrea.eq360_audi_reprocesa_consultas ADD CONSTRAINT pk_audi_reprocesa_eq360 PRIMARY KEY (num_reg, id_codigo_consulta, numero_id_consultada, fecha_sistema);

--drop table eq360_audi_reprocesa_consultas;
select * from coopcrea.eq360_audi_reprocesa_consultas order by id_codigo_consulta, fecha_sistema;

