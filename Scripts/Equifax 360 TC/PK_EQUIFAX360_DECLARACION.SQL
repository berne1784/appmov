CREATE OR REPLACE package COOPCREA.PK_EQUIFAX_360 is

  -- Author  : USER
  -- Created : 15/3/2022 10:06:05
  -- Purpose : 
  
  TYPE ref_cursor IS REF CURSOR;
    
  PROCEDURE P_DATOS_SOCIO(pn_codigo_socio    in number,
                          C_DATOS_SOCIO      out ref_cursor,
                          pv_error           out varchar2);

  --================================================================
  --================================================================
  PROCEDURE P_DATOS_SOCIO_CONSULTA(pn_codigo_socio         in number,
                                   pv_cedula_consulta      in varchar2,
                                   C_DATOS                 out ref_cursor,
                                   C_RESULT_SEG_S          out ref_cursor,
                                   C_RESULT_SEG_C          out ref_cursor,
                                   C_CALI_DET_TARJ_S       out ref_cursor,
                                   C_CALI_DET_TARJ_C       out ref_cursor,
                                   C_RESULT_POLI_S         out ref_cursor,
                                   C_RESULT_POLI_C         out ref_cursor,
                                   pv_error                out varchar2);
                                   
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_CAB_CONSULTAS_EQ360(pn_id_codigo_consulta           in number,
                                          pv_numero_id_consultada         in varchar2,
                                          pv_tipo_identificacion          in varchar2,
                                          pv_es_socio                     in varchar2,
                                          pn_codigo_socio                 in number,
                                          pn_codigo_empresa               in number,
                                          pn_codigo_agencia               in number,
                                          pn_codigo_sucursal              in number,
                                          pn_codigo_usuario               in number,
                                          pv_nombre_maquina               in varchar2,
                                          pv_error                        out varchar2,
	                                        pn_codigo_canal                 in number default 4,
                                          pv_xmlrequest                   IN CLOB DEFAULT EMPTY_CLOB(),
                                          pv_xmlresponse                  IN CLOB DEFAULT EMPTY_CLOB());

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_IDEN_CONSULTADA(pn_id_codigo_consulta           in number,
                                      pv_numero_id_consultada         in varchar2,
                                      pv_nombresujeto                 in varchar2,
                                      pv_tipodocumentodobleinfo       in varchar2,
                                      pv_numerodocumentodobleinfo     in varchar2,     
                                      pn_num_reg                      in number,
                                      pv_error                        out varchar2);

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_RESULT_SEGMENTACION(pn_id_codigo_consulta           in number,
                                          pv_numero_id_consultada         in varchar2,
                                          pv_resultadoevaluacion          in varchar2,
                                          pv_modelo                       in varchar2,
                                          pv_segmentacion                 in varchar2,
                                          pv_ingresos                     in varchar2,
                                          pv_restagastofinanciero         in varchar2,
                                          pv_scoredeudor                  in varchar2,
                                          pv_scoresobreendeudamiento      in varchar2,
                                          pv_incomepredictor              in varchar2,
                                          pv_niveldeingreso               in varchar2,
                                          pv_ingresovalidado              in varchar2,
                                          pv_capacidadpago                in varchar2,
                                          pv_tipodeproducto               in varchar2,
                                          pv_cupoaprobado                 in varchar2,
                                          pv_gastofinanciero              in varchar2,
                                          pn_num_reg                      in number,
                                          pv_error                        out varchar2);

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_RESULT_POLITICAS(pn_id_codigo_consulta           in number,
                                       pv_numero_id_consultada         in varchar2,
                                       pv_politica                     in varchar2,
                                       pv_valor                        in varchar2,
                                       pv_decision                     in varchar2,
                                       pn_num_reg                      in number,
                                       pv_error                        out varchar2);

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_CALI_DET_TARJ(pn_id_codigo_consulta                in number,
                                    pv_numero_id_consultada              in varchar2,
                                    pv_institucion                       in varchar2,
                                    pv_emisor                            in varchar2,
                                    pn_antiguedad                        in number,
                                    pn_cupo                              in number,
                                    pn_saldoactual                       in number,
                                    pn_saldopromedioultimos6meses        in number,
                                    pn_porcentajeusotarjeta              in number,
                                    pn_porcerelaciondeudatcdeudatotal    in number,
                                    pv_numerotarjetainv                  in varchar2,
                                    pn_num_reg                           in number,
                                    pv_error                             out varchar2);
                                                                              
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_SCORE_V4_V10(pn_id_codigo_consulta           in number,
                                   pv_numero_id_consultada         in varchar2,
                                   pn_score                        in number,
                                   pn_totalacum                    in number,
                                   pn_tasademalosacum              in number,
                                   pn_scoremin                     in number,
                                   pn_scoremax                     in number,
                                   pv_fechainicial                 in varchar2,
                                   pv_fechafinal                   in varchar2,
                                   pn_num_reg                      in number,
                                   pv_error                        out varchar2);
                                   
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_MANEJO_CTA_CTE(pn_id_codigo_consulta           in number,
                                     pv_numero_id_consultada         in varchar2,
                                     pv_numerodocumentoinv           in varchar2,
                                     pv_nombresujetoinv              in varchar2,
                                     pv_fechainhabilitacion          in varchar2,
                                     pn_tiempoinhabilitacion         in number,
                                     pv_accion                       in varchar2,
                                     pv_motivoinv                    in varchar2,
                                     pv_codigoinhabilitado           in varchar2,
                                     pn_numeroprotestos              in number,
                                     pn_num_reg                      in number,
                                     pv_error                        out varchar2);
                                     
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_DEU_REP_INFOCOM(pn_id_codigo_consulta           in number,
                                      pv_numero_id_consultada         in varchar2,
                                      pv_institucion                  in varchar2,
                                      pv_fechacorte                   in varchar2,
                                      pv_tipodeudor                   in varchar2,
                                      pn_total                        in number,
                                      pn_porvencer                    in number,
                                      pn_nodevengaint                 in number,
                                      pn_vencido                      in number,
                                      pn_demandajudicial              in number,
                                      pn_carteracastigada             in number,
                                      pn_diasvencido                  in number,
                                      pn_codigoinstitucioninv         in number,
                                      pv_codtipodeudorinv             in varchar2,             
                                      pv_numerodocumentoinv           in varchar2,
                                      pv_nombresujetoinv              in varchar2,
                                      pn_num_reg                      in number,
                                      pv_error                        out varchar2);
                                        
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_DEUDA_REP_SEG_SOCIAL(pn_id_codigo_consulta           in number,
                                           pv_numero_id_consultada         in varchar2,
                                           pv_fechacorte                   in varchar2,
                                           pn_codigoinstitucioninv         in number,
                                           pv_institucion                  in varchar2,
                                           pn_codigotipodeudorinv          in number,
                                           pv_tipodeudor                   in varchar2,
                                           pv_codigotipocreditoinv         in varchar2,
                                           pv_tipocredito                  in varchar2,
                                           pv_codigocausalvinculacioninv   in varchar2,
                                           pv_causalvinculacion            in varchar2,
                                           pv_calificacion                 in varchar2,
                                           pv_calificacionhomologada       in varchar2,
                                           pn_totalvencer                  in number,
                                           pn_nodevengaint                 in number,
                                           pn_totalvencido                 in number,
                                           pn_demandajudicial              in number,
                                           pn_carteracastigada             in number,
                                           pn_saldodeuda                   in number,
                                           pv_acuerdoconcordato            in varchar2,
                                           pn_num_reg                      in number,
                                           pv_error                        out varchar2);
                                           
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_ANALI_SALDOS_VEN_SF(pn_id_codigo_consulta           in number,
                                          pv_numero_id_consultada         in varchar2,
                                          pv_fechacorte                   in varchar2,
                                          pv_institucion                  in varchar2,
                                          pn_codigoinstitucioninv         in number,
                                          pn_totalporvencer               in number,
                                          pn_porvencer0a1                 in number,
                                          pn_porvencer1a3                 in number,
                                          pn_porvencer3a6                 in number,
                                          pn_porvencer6a12                in number,
                                          pn_porvencer12                  in number,
                                          pn_num_reg                      in number,
                                          pv_error                        out varchar2);

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_VAL_DEUDA_TOT_3_SEG(pn_id_codigo_consulta           in number,
                                          pv_numero_id_consultada         in varchar2,
                                          pv_titulo                       in varchar2,
                                          pv_titulowsinv                  in varchar2,
                                          pn_porvencer                    in number,
                                          pn_nodevengaint                 in number,
                                          pn_vencido                      in number,
                                          pn_total                        in number,
                                          pn_demandajudicial              in number,
                                          pn_carteracastigada             in number,
                                          pn_num_reg                      in number,
                                          pv_error                        out varchar2);

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_CUOTA_EST_MEN_WEB(pn_id_codigo_consulta           in number,
                                        pv_numero_id_consultada         in varchar2,
                                        pn_pago                         in number,
                                        pn_numerocreditoscomercial      in number,
                                        pn_totalvencido                 in number,
                                        pn_totaldemanda                 in number,
                                        pn_totalcartera                 in number,
                                        pn_numerocreditosiece           in number,
                                        pn_numerooperacionesexcluidas   in number,
                                        pn_num_reg                      in number,
                                        pv_error                        out varchar2);

  --==Mantiene historial crediticio desde
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_MANT_HISTO_CRED(pn_id_codigo_consulta           in number,
                                          pv_numero_id_consultada     in varchar2,
                                          pv_titulo                   in varchar2,
                                          pv_primerafecha             in varchar2,
                                          pn_num_reg                  in number,
                                          pv_error                    out varchar2);
                                          
  --==Directo(Titular y Codeudor) Perido Marzo 2018 a Marzo 2021
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_IDEN_PER_RIESGO_DIR(pn_id_codigo_consulta       in number,
                                          pv_numero_id_consultada     in varchar2,
                                          pv_indicador                in varchar2,
                                          pv_valor                    in varchar2,
                                          pv_fecha                    in varchar2,
                                          pn_num_reg                  in number,
                                          pv_error                    out varchar2);
                                          
  --==Directo (Titular y Codeudor) periodo 6 ultimos meses de Octubre 2020 a Marzo 2021
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_IDEN_PER_RIES_DIR_6M(pn_id_codigo_consulta       in number,
                                          pv_numero_id_consultada     in varchar2,
                                          pv_indicador                in varchar2,
                                          pv_valor                    in varchar2,
                                          pv_fecha                    in varchar2,
                                          pn_num_reg                  in number,
                                          pv_error                    out varchar2);

  --=====================================================================================
  --=====================================================================================
  --==DEUDA HISTORICA PERIODO MARZO
  PROCEDURE P_GUARDAR_DEUDA_HISTORICA(pn_id_codigo_consulta           in number,
                                      pv_numero_id_consultada         in varchar2,
                                      pv_fechacorte                   in varchar2,
                                      pv_fechacorteparam              in varchar2,
                                      pn_porvencer                    in number,
                                      pn_nodevengaint                 in number,
                                      pn_vencido0a1                   in number,
                                      pn_vencido1a2                   in number,
                                      pn_vencido2a3                   in number,
                                      pn_vencido3a6                   in number,
                                      pn_vencido6a9                   in number,
                                      pn_vencido9a12                  in number,
                                      pn_vencido12a24                 in number,
                                      pn_vencido24                    in number,
                                      pn_vencido36                    in number,
                                      pn_demandajudicial              in number,
                                      pn_carteracastigada             in number,
                                      pn_saldodeuda                   in number,
                                      pv_tipodeudaparam               in varchar2,
                                      pn_num_reg                      in number,
                                      pv_error                        out varchar2);

  --==Codeudor y garantias personales de operaciones vigentes a Marzo 2021
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_GAR_PER_CODEU_OP_VI(pn_id_codigo_consulta             in number,
                                          pv_numero_id_consultada           in varchar2,
                                          pv_tipodeudor                     in varchar2,
                                          pv_nombretitular                  in varchar2,
                                          pv_identificaciontitular          in varchar2,
                                          pv_numerooperacion                in varchar2,
                                          pv_institucion                    in varchar2,
                                          pn_deudatotal                     in number,
                                          pv_codigoinstitucionparam         in varchar2,
                                          pv_operacionparam                 in varchar2,
                                          pv_codigotipodeudorparam          in varchar2,
                                          pv_tipodocumentotitularparam      in varchar2,          
                                          pv_numerodocumentotitularparam    in varchar2,
                                          pv_fechacorteparam                in varchar2,
                                          pn_num_reg                        in number,
                                          pv_error                          out varchar2);
                                          
  --==Codeudores y grantias personales de operaciones no vigentes historicas
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_GAR_PER_OPE_NO_VIG(pn_id_codigo_consulta             in number,
                                         pv_numero_id_consultada           in varchar2,
                                         pv_tipodeudor                     in varchar2,
                                         pv_fechaconcesion                 in varchar2,
                                         pv_fechaeliminacin                in varchar2,
                                         pv_numerodocumento                in varchar2,
                                         pv_nombresujeto                   in varchar2,
                                         pv_institucion                    in varchar2,
                                         pv_numerooperacion                in varchar2,
                                         pn_valoroperacion                 in number,
                                         pv_fechacancelacin                in varchar2,
                                         pv_fechacorteinv                  in varchar2,
                                         pn_num_reg                        in number,
                                         pv_error                          out varchar2);                                                                                    

  --==Vinculacion a Instituciones Financieras Periodo marzo 2018 a marzo 2021. Directo
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_VIN_INS_FINAN(pn_id_codigo_consulta             in number,
                                    pv_numero_id_consultada           in varchar2,
                                    pn_codigoinstitucioninv           in number,
                                    pv_institucion                    in varchar2,
                                    pv_vinculacion                    in varchar2,
                                    pv_causal                         in varchar2,
                                    pn_num_reg                        in number,
                                    pv_error                          out varchar2);

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_ENTIDADES_CONSULTA(pn_id_codigo_consulta           in number,
                                         pv_numero_id_consultada         in varchar2,
                                         pv_nombrecliente                in varchar2,
                                         pv_mes1                         in varchar2,
                                         pv_mes2                         in varchar2,
                                         pv_mes3                         in varchar2,
                                         pv_mes4                         in varchar2,
                                         pv_mes5                         in varchar2,
                                         pv_mes6                         in varchar2,
                                         pv_mes7                         in varchar2,
                                         pv_mes8                         in varchar2,
                                         pv_mes9                         in varchar2,
                                         pv_mes10                        in varchar2,
                                         pv_mes11                        in varchar2,
                                         pv_mes12                        in varchar2,
                                         pv_resaltadainv                 in varchar2,
                                         pn_num_reg                      in number,
                                         pv_error                        out varchar2);

  --==REPORTE==--
  --================================================================
  --================================================================
  PROCEDURE P_REPORTE_EQUIFAX360(pn_id_codigo_consulta     in number,
                                 pv_cedula_consulta        in varchar2,
                                 C_ID_CONSULTADA           out ref_cursor,
                                 C_SCORE_V4                out ref_cursor,
                                 C_RESU_SEG                out ref_cursor,
                                 C_RESU_POLITICAS          out ref_cursor,
                                 C_DET_TARJ                out ref_cursor,
                                 pv_error                  out varchar2);
  
  --==Se guarda las tables restantes de la consulta a Equifax 360 para el Modelo de TC==--
  --==Fecha: 15/02/2023==--
  --==Agregado por: Adrian Carchipulla==--
  
  --==Recursivo Composicion estructura de vencimiento 3600==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_re_comp_estructura_ven_3600 (
                                pn_id_codigo_consulta     IN NUMBER,
                                pv_numero_id_consultada   IN VARCHAR2,
                                pv_fechacorte             IN VARCHAR2,
                                pv_institucion            IN VARCHAR2,
                                pn_porvencer              IN NUMBER,
                                pn_vencido                IN NUMBER,
                                pn_nodevengaint           IN NUMBER,
                                pn_saldodeuda             IN NUMBER,
                                pn_demandajudicial        IN NUMBER,
                                pn_carteracastigada       IN NUMBER,
                                pn_codigoinstitucionparam IN NUMBER,
                                pv_acuerdoconcordatorio   IN VARCHAR2,
                                pv_institucionparam       IN VARCHAR2,
                                pv_opcion                 IN VARCHAR2,
                                pv_opcionparam            IN VARCHAR2,
                                pn_num_reg                IN NUMBER,
                                pv_error                  OUT VARCHAR2);
                                
  --==Ultima consulta al reporte==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_ultima_consulta_reporte (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_usuario              IN VARCHAR2,
                                    pv_fechaultimaconsulta  IN VARCHAR2,
                                    pv_mensajeerror         IN VARCHAR2,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Indicador COVID 360 V2==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_indicador_covid360 (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pn_indicadorcovid       IN NUMBER,
                                    pn_ingreso              IN NUMBER,
                                    pn_cuotafinanciera      IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Historico Score 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_score (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_score                IN NUMBER,
                                    pn_gmin                 IN NUMBER,
                                    pn_gmax                 IN NUMBER,
                                    pn_ymin                 IN NUMBER,
                                    pn_ymax                 IN NUMBER,
                                    pn_rmin                 IN NUMBER,
                                    pn_rmax                 IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                         
  --==Historico Vencidos Comercial 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_vencidos_comercial (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldovencido         IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Historico Endeudamiento Financiero 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_endeudamiento_financiero (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldototal           IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Historico Endeudamiento Comercial 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_endeudamiento_comercial (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldototal           IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Historico Vencidos Financiero 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_vencidos_financiero (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldovencido         IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);                                    
                                    
  --==Historico Cuota Estimada 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_cuota_estimada (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pn_orden                IN NUMBER,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_coutamensual         IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);

  --==Historico Acreedores 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_acreedores (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_acreedores           IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Analisis de Saldos por Vencer 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_analisis_saldos_x_vencer (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_periodooperacion     IN VARCHAR2,
                                    pn_cantidadoperaciones  IN NUMBER,
                                    pn_saldosporvencer      IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Informacion SRI 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_informacion_sri (
                                    pn_id_codigo_consulta         IN NUMBER,
                                    pv_numero_id_consultada       IN VARCHAR2,
                                    pv_nombre                     IN VARCHAR2,
                                    pv_actividad                  IN VARCHAR2,
                                    pv_ruc                        IN VARCHAR2,
                                    pv_direccion                  IN VARCHAR2,
                                    pv_estadocontribuyente        IN VARCHAR2,
                                    pv_clasecontribuyente         IN VARCHAR2,
                                    pv_codigociiu                 IN VARCHAR2,
                                    pv_fechainicioactividades     IN VARCHAR2,
                                    pv_fechasuspencionactividades IN VARCHAR2,
                                    pn_numeroestablecimiento      IN NUMBER,
                                    pv_obligado                   IN VARCHAR2,
                                    pv_nombrefantasiacomercial    IN VARCHAR2,
                                    pn_num_reg                    IN NUMBER,
                                    pv_error                      OUT VARCHAR2);

  --==Resumen Protestos y Morosidades 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_resumen_protestos_morosidades (
                                    pn_id_codigo_consulta     IN NUMBER,
                                    pv_numero_id_consultada   IN VARCHAR2,
                                    pn_morosidades            IN NUMBER,
                                    pn_protestos              IN NUMBER,
                                    pn_montototalmorosidades  IN NUMBER,
                                    pn_totalnumerooperaciones IN NUMBER,
                                    pn_num_reg                IN NUMBER,
                                    pv_error                  OUT VARCHAR2);  
                                    
  --==Datos Resumen Informe 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_datos_resumen_informe (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pn_montototalopeimpagos IN NUMBER,
                                    pn_numtotalopeimpagos   IN NUMBER,
                                    pv_tipo                 IN VARCHAR2,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Recursivo Composicion estructura de vencimiento 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_re_comp_estructura_ven (
                                    pn_id_codigo_consulta     IN NUMBER,
                                    pv_numero_id_consultada   IN VARCHAR2,
                                    pv_fechacorte             IN VARCHAR2,
                                    pv_institucion            IN VARCHAR2,
                                    pn_porvencer              IN NUMBER,
                                    pn_vencido                IN NUMBER,
                                    pn_nodevangaint           IN NUMBER,
                                    pn_saldodeuda             IN NUMBER,
                                    pn_demandajudicial        IN NUMBER,
                                    pn_carteracastigada       IN NUMBER,
                                    pn_codigoinstitucionparam IN NUMBER,
                                    pv_acuerdoconcordatorio   IN VARCHAR2,
                                    pv_institucionparam       IN VARCHAR2,
                                    pv_opcion                 IN VARCHAR2,
                                    pv_opcionparam            IN VARCHAR2,
                                    pn_num_reg                IN NUMBER,
                                    pv_error                  OUT VARCHAR2);

  --==Ultimas 10 operaciones canceladas==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_ultimas_10operaciones_canceladas (
                                    pn_id_codigo_consulta     IN NUMBER,
                                    pv_numero_id_consultada   IN VARCHAR2,
                                    pn_codigoinstitucioninv   IN NUMBER,
                                    pv_institucion            IN VARCHAR2,
                                    pv_numerooperaciones      IN VARCHAR2,
                                    pn_valororiginal          IN NUMBER,
                                    pv_codformacancelacioninv IN VARCHAR2,
                                    pv_formacancelacion       IN VARCHAR2,
                                    pv_fechacancelacion       IN VARCHAR2,
                                    pn_num_reg                IN NUMBER,
                                    pv_error                  OUT VARCHAR2);
                                    
  --==WSO Graficar Evolucion Deuda==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_wso_graficar_evo_deuda (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_fechacorte           IN VARCHAR2,
                                    pn_total                IN NUMBER,
                                    pn_vencidos             IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Sujeto Al Dia Infocom==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_sujeto_al_dia_infocom (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_institucion          IN VARCHAR2,
                                    pv_fechacorte           IN VARCHAR2,
                                    pv_mensaje              IN VARCHAR2,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Grafico evolucion total y vencida2==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_grafico_evo_total_vencida (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pn_mesesatrasparam      IN NUMBER,
                                    pv_tipodeudaparam       IN VARCHAR2,
                                    pn_tienedatos           IN NUMBER,
                                    pv_nombrereporte        IN VARCHAR2,
                                    pv_nombretipodeudorinv  IN VARCHAR2,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==DetalleDeudaActualReportadaRFR360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_det_deuda_act_rep_rfr360 (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_institucion          IN VARCHAR2,
                                    pv_fecha_de_corte       IN VARCHAR2,
                                    pv_tipo_riesgo          IN VARCHAR2,
                                    pv_tipo_credito         IN VARCHAR2,
                                    pn_cupo_monto_original  IN NUMBER,
                                    pv_fecha_apertura       IN VARCHAR2,
                                    pv_fecha_vencimiento    IN VARCHAR2,
                                    pv_calif_propia         IN VARCHAR2,
                                    pn_total_vencer         IN NUMBER,
                                    pn_ndi                  IN NUMBER,
                                    pn_total_vencido        IN NUMBER,
                                    pn_dem_jud              IN NUMBER,
                                    pn_cart_cast            IN NUMBER,
                                    pn_saldo_deuda          IN NUMBER,
                                    pn_cuota_mensual        IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==DetalleDeudaActualReportadaSBS360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_det_deuda_act_rep_sbs360 (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_institucion          IN VARCHAR2,
                                    pv_fecha_de_corte       IN VARCHAR2,
                                    pv_tipo_riesgo          IN VARCHAR2,
                                    pv_tipo_credito         IN VARCHAR2,
                                    pn_cupo_monto_original  IN NUMBER,
                                    pv_fecha_apertura       IN VARCHAR2,
                                    pv_fecha_vencimiento    IN VARCHAR2,
                                    pv_calif_propia         IN VARCHAR2,
                                    pn_total_vencer         IN NUMBER,
                                    pn_ndi                  IN NUMBER,
                                    pn_total_vencido        IN NUMBER,
                                    pn_dem_jud              IN NUMBER,
                                    pn_cart_cast            IN NUMBER,
                                    pn_saldo_deuda          IN NUMBER,
                                    pn_cuota_mensual        IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                    
  --==Recursivo Detalle distribucion endeudamiento Educativo 3600==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_re_det_dist_endeudamiento_educativo (
                                    pn_id_codigo_consulta     IN NUMBER,
                                    pv_numero_id_consultada   IN VARCHAR2,
                                    pv_fechacorte             IN VARCHAR2,
                                    pv_fechacorteparam        IN VARCHAR2,
                                    pn_codigoinstitucionparam IN NUMBER,
                                    pv_institucion            IN VARCHAR2,
                                    pv_tipocreditoparam       IN VARCHAR2,
                                    pn_saldodeuda             IN NUMBER,
                                    pn_demandajudicial        IN NUMBER,
                                    pn_carteracastigada       IN NUMBER,
                                    pn_titular                IN NUMBER,
                                    pn_garante                IN NUMBER,
                                    pn_codeudor               IN NUMBER,
                                    pn_tarjetacredito         IN NUMBER,
                                    pv_acuerdoconcordatorio   IN VARCHAR2,
                                    pv_detalle                IN VARCHAR2,
                                    pv_resaltadainv           IN VARCHAR2,
                                    pv_opcion                 IN VARCHAR2,
                                    pv_opcionparam            IN VARCHAR2,
                                    pn_num_reg                IN NUMBER,
                                    pv_error                  OUT VARCHAR2);
                                    
  --==Evolucion Historica y Dist Endeudamiento SICOM==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_evo_historico_dist_endeudamiento (
                                    pn_id_codigo_consulta           IN NUMBER,
                                    pv_numero_id_consultada         IN VARCHAR2,
                                    pv_fechacorte                   IN VARCHAR2,
                                    pv_nom_institucion              IN VARCHAR2,
                                    pv_tipo_deudor                  IN VARCHAR2,
                                    pn_val_x_vencer                 IN NUMBER,
                                    pn_val_vencido                  IN NUMBER,
                                    pn_val_ndi                      IN NUMBER,
                                    pn_val_dem_judicial             IN NUMBER,
                                    pn_val_cart_castigada           IN NUMBER,
                                    pn_num_dias_vencido_actualizado IN NUMBER,
                                    pn_num_reg                      IN NUMBER,
                                    pv_error                        OUT VARCHAR2);
                                    
  --==Factores que influyen ScoreV4==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_fac_influyen_scorev4 (
                                    pn_id_codigo_consulta       IN NUMBER,
                                    pv_numero_id_consultada     IN VARCHAR2,
                                    pv_segmento                 IN VARCHAR2,
                                    pn_cupotarjetacredito       IN NUMBER,
                                    pn_tiempodesdeprimercredito IN NUMBER,
                                    pn_utilizaciontc            IN NUMBER,
                                    pn_deudatotal               IN NUMBER,
                                    pn_maximomontootorgado      IN NUMBER,
                                    pn_diadeatraso              IN NUMBER,
                                    pn_ratiodeudareciente       IN NUMBER,
                                    pn_tiemposinoperaciones     IN NUMBER,
                                    pn_ratiodeudavencida        IN NUMBER,
                                    pn_presenciaconsultas       IN NUMBER,
                                    pn_presenciamora            IN NUMBER,
                                    pn_num_reg                  IN NUMBER,
                                    pn_cantidadoperacionessinmora           IN NUMBER,
                                    pn_cantidadoperacionesconmora           IN NUMBER,
                                    pn_valordeudasvencidas                  IN NUMBER,
                                    pn_valordeudascastigadasdemandajudicial IN NUMBER,
                                    pv_error                    OUT VARCHAR2);
                                    
  --==Creditos otorgados 12 ultimos meses Educativo 3600==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_cred_otgds_12ult_meses_educativo (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pn_codigoinstitucioninv IN NUMBER,
                                    pv_institucion          IN VARCHAR2,
                                    pv_estadooperacion      IN VARCHAR2,
                                    pv_tipocredito          IN VARCHAR2,
                                    pn_valoroperacion       IN NUMBER,
                                    pn_titular              IN NUMBER,
                                    pn_codeudor             IN NUMBER,
                                    pn_garante              IN NUMBER,
                                    pv_fechaconcesion       IN VARCHAR2,
                                    pv_fechavencimiento     IN VARCHAR2,
                                    pv_codestadoopinv       IN VARCHAR2,
                                    pv_codtipocreditoinv    IN VARCHAR2,
                                    pv_codtipodeudorinv     IN VARCHAR2,
                                    pv_codcalificacioninv   IN VARCHAR2,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2);
                                            
  --Agregado por Adrian Carchipulla, el 20/03/2022
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_TRAMAS_CONSULTAS_EQ360(pn_id_codigo_consulta           in number,
                                          pv_numero_id_consultada         in varchar2,
                                          pv_tipo_identificacion          in varchar2,
                                          pv_es_socio                     in varchar2,
                                          pn_codigo_socio                 in number,
                                          pn_codigo_empresa               in number,
                                          pn_codigo_agencia               in number,
                                          pn_codigo_sucursal              in number,
                                          pn_codigo_usuario               in number,
                                          pv_nombre_maquina               in varchar2,
                                          pv_error                        out varchar2,
	                                      pn_codigo_canal                 in number default 4,
	                                      pv_xmlrequest                   IN CLOB DEFAULT EMPTY_CLOB(),
                                          pv_xmlresponse                  IN CLOB DEFAULT EMPTY_CLOB());      

  ---Almacena la tabla: DetalleDeudaActualReportadaSICOM360
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_DET_DEUDA_ACT_REP_SICOM360(
                                            pn_id_codigo_consulta           in number,
                                            pv_numero_id_consultada         in varchar2,
                                            pv_institucion                  in varchar2,
                                            pv_fecha_corte                  in varchar2,
                                            pv_tipo_riesgo                  in varchar2,
                                            pv_tipo_credito                 in varchar2,
                                            pn_cupo_monto_original          in number,
                                            pn_fecha_apertura               in varchar2,
                                            pn_fecha_vencimiento            in varchar2,
                                            pn_calif_propia                 in varchar2,
                                            pn_total_vencer                 in number,
                                            pn_ndi                          in number,
                                            pn_total_vencido                in number,
                                            pn_dem_jud                      in number,
                                            pn_cart_cast                    in number,
                                            pn_saldo_deuda                  in number,
                                            pn_cuota_mensual                in number,
                                            pn_num_reg                      IN number,
                                            pv_error                        out varchar2);                                 
                                    
end PK_EQUIFAX_360;
