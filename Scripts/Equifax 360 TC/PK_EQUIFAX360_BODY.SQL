CREATE OR REPLACE package body COOPCREA.PK_EQUIFAX_360 is

--

  PROCEDURE P_DATOS_SOCIO(pn_codigo_socio    in number,
                          C_DATOS_SOCIO      out ref_cursor,
                          pv_error           out varchar2)
  IS
  BEGIN      
      OPEN C_DATOS_SOCIO FOR
        select s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || s.mcli_nombres nombres_socio, 
               s.codigo_identificacion, s.mcli_numero_id, s.codigo_estado_civil,
               (select codigo_identificacion 
               from socios_datos_conyuges
               where codigo_socio=s.codigo_socio) codigo_id_conyuge,
               (select codigo_numero_id 
               from socios_datos_conyuges
               where codigo_socio=s.codigo_socio) numero_id_conyuge,
               (select mcli_apellidos || ' ' || mcli_nombres 
               from socios_datos_conyuges
               where codigo_socio=s.codigo_socio) nombres_conyuge
        from socios s
        where s.codigo_socio = pn_codigo_socio;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de obteber los datos del socio: ' || sqlerrm;      
  END P_DATOS_SOCIO;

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
                                   pv_error                out varchar2)
  IS
    lv_cedula_conyuge      varchar2(13);
    ln_score_conyuge       number:=0;
    ln_id_consulta_conyuge number:=0;
    ln_id_codigo_consulta  number:=0;
  BEGIN
    begin
      select codigo_numero_id
      into lv_cedula_conyuge
      from socios_datos_conyuges
      where codigo_socio=pn_codigo_socio;
    exception when no_data_found then
      lv_cedula_conyuge:='';
    end;
    
    begin
      select id_codigo_consulta 
      into ln_id_codigo_consulta
      from EQ360_CABECERA_CONSULTAS sc
      where sc.numero_id_consultada=pv_cedula_consulta
      and sc.fecha_consulta = (select max(fecha_consulta) from EQ360_CABECERA_CONSULTAS
      where numero_id_consultada =pv_cedula_consulta);
    exception when others then
      ln_id_codigo_consulta:=0;
    end;
    
    if length(lv_cedula_conyuge)<>0 then
      begin
        select (select score from EQ360_SCORE_V4_V10
                where id_codigo_consulta = sc.id_codigo_consulta
                and numero_id_consultada = sc.numero_id_consultada) score, id_codigo_consulta
        into ln_score_conyuge, ln_id_consulta_conyuge 
        from EQ360_CABECERA_CONSULTAS sc
        where sc.numero_id_consultada=lv_cedula_conyuge
        and sc.fecha_consulta = (select max(fecha_consulta) from EQ360_CABECERA_CONSULTAS
        where numero_id_consultada =lv_cedula_conyuge);
      exception when no_data_found then
        ln_score_conyuge:=0;
        ln_id_consulta_conyuge:=0;
      end;
    end if;  
    
     
    OPEN C_DATOS FOR
      select sc.id_codigo_consulta, 
             sc.tipo_identificacion, 
             sc.numero_id_consultada,
             sc.es_socio,
             (select score from EQ360_SCORE_V4_V10
              where id_codigo_consulta = sc.id_codigo_consulta
              and numero_id_consultada = sc.numero_id_consultada) score,
      (select nombresujeto 
      from EQ360_ID_CONSULTADA ic
      where ic.id_codigo_consulta = sc.id_codigo_consulta
      and ic.numero_id_consultada = sc.numero_id_consultada) nombre_sujeto,
      ln_score_conyuge score_conyuge, ln_id_consulta_conyuge id_consulta_conyuge ,sc.fecha_consulta
      from EQ360_CABECERA_CONSULTAS sc
      where sc.numero_id_consultada=pv_cedula_consulta
      and sc.fecha_consulta = (select max(fecha_consulta) from EQ360_CABECERA_CONSULTAS
      where numero_id_consultada =pv_cedula_consulta);
      
    OPEN C_RESULT_SEG_S FOR
      select * from EQ360_RESULTADO_SEGMENTACION sc
      where sc.id_codigo_consulta=ln_id_codigo_consulta
      order by sc.num_reg;
      
    OPEN C_RESULT_SEG_C FOR
      select * from EQ360_RESULTADO_SEGMENTACION sc
      where sc.id_codigo_consulta=ln_id_consulta_conyuge;
      
    OPEN C_CALI_DET_TARJ_S FOR
      select * from EQ360_CALI_DETALLE_TARJETAS sc
      where sc.id_codigo_consulta=ln_id_codigo_consulta
      order by sc.num_reg;

    OPEN C_CALI_DET_TARJ_C FOR
      select * from EQ360_CALI_DETALLE_TARJETAS sc
      where sc.id_codigo_consulta=ln_id_consulta_conyuge;
      
    OPEN C_RESULT_POLI_S FOR
      select * from EQ360_RESULTADO_POLITICAS sc
      where sc.id_codigo_consulta=ln_id_codigo_consulta
      order by sc.num_reg;

    OPEN C_RESULT_POLI_C FOR
      select * from EQ360_RESULTADO_POLITICAS sc
      where sc.id_codigo_consulta=ln_id_consulta_conyuge;
          
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de obteber los datos del socio: ' || sqlerrm;      
  END P_DATOS_SOCIO_CONSULTA;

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
                                          pv_xmlresponse                  IN CLOB DEFAULT EMPTY_CLOB())
  IS
  BEGIN
    insert into EQ360_CABECERA_CONSULTAS
    values( pn_id_codigo_consulta,--        NUMBER not null,
            pv_numero_id_consultada,--      VARCHAR2(13) not null,
            pv_tipo_identificacion,--       VARCHAR2(1),
            pv_es_socio,--                  VARCHAR2(1),
            pn_codigo_socio,--              NUMBER(15),
            pn_codigo_empresa,--            NUMBER(4),
            pn_codigo_agencia,--            NUMBER(4),
            pn_codigo_sucursal,--           NUMBER(4),
            pn_codigo_usuario,--            NUMBER(5),
            pv_nombre_maquina,--            VARCHAR2(100),
            sysdate, --fecha_consulta            DATE
            pn_codigo_canal,
            pv_xmlrequest,
            pv_xmlresponse                 
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. CAB_EQTC '||sqlerrm;
    return;
  END P_GUARDAR_CAB_CONSULTAS_EQ360;

  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_IDEN_CONSULTADA(pn_id_codigo_consulta           in number,
                                      pv_numero_id_consultada         in varchar2,
                                      pv_nombresujeto                 in varchar2,
                                      pv_tipodocumentodobleinfo       in varchar2,
                                      pv_numerodocumentodobleinfo     in varchar2,     
                                      pn_num_reg                      in number,
                                      pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_ID_CONSULTADA
    values( pn_id_codigo_consulta,--       NUMBER not null,
            pv_numero_id_consultada,--     VARCHAR2(13) not null,
            pv_nombresujeto,--             VARCHAR2(200),
            pv_tipodocumentodobleinfo,--   VARCHAR2(1),
            pv_numerodocumentodobleinfo,-- VARCHAR2(13),
            pn_num_reg --                  NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. IDEN_CONSULTADA '||sqlerrm;
    return;
  END P_GUARDAR_IDEN_CONSULTADA;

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
                                          pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_RESULTADO_SEGMENTACION
    values( pn_id_codigo_consulta,--       NUMBER not null,
            pv_numero_id_consultada,--     VARCHAR2(13) not null,
            pv_resultadoevaluacion,--     VARCHAR2(300),
            pv_modelo,--                  VARCHAR2(300),
            pv_segmentacion,--            VARCHAR2(300),
            pv_ingresos,--                VARCHAR2(300),
            pv_restagastofinanciero,--    VARCHAR2(300),
            pv_scoredeudor,--             VARCHAR2(300),
            pv_scoresobreendeudamiento,-- VARCHAR2(300),
            pv_incomepredictor,--         VARCHAR2(300),
            pv_niveldeingreso,--          VARCHAR2(300),
            pv_ingresovalidado,--         VARCHAR2(300),
            pv_capacidadpago,--           VARCHAR2(300),
            pv_tipodeproducto,--          VARCHAR2(300),
            pv_cupoaprobado,--            VARCHAR2(300),
            pv_gastofinanciero,--         VARCHAR2(300),
            pn_num_reg --                  NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. RESULTADOS_SEGMENTACION '||sqlerrm;
    return;
  END P_GUARDAR_RESULT_SEGMENTACION;
  
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_RESULT_POLITICAS(pn_id_codigo_consulta           in number,
                                       pv_numero_id_consultada         in varchar2,
                                       pv_politica                     in varchar2,
                                       pv_valor                        in varchar2,
                                       pv_decision                     in varchar2,
                                       pn_num_reg                      in number,
                                       pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_RESULTADO_POLITICAS
    values( pn_id_codigo_consulta,--       NUMBER not null,
            pv_numero_id_consultada,--     VARCHAR2(13) not null,
            pv_politica,--             VARCHAR2(300),
            pv_valor,--                VARCHAR2(300),
            pv_decision,--             VARCHAR2(300),
            pn_num_reg --                  NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. RESULTADO POLITICAS '||sqlerrm;
    return;
  END P_GUARDAR_RESULT_POLITICAS;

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
                                    pv_error                             out varchar2)
  IS
  BEGIN
    insert into EQ360_CALI_DETALLE_TARJETAS
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_institucion,--                         VARCHAR2(80),
            pv_emisor,--                              VARCHAR2(80),
            pn_antiguedad,--                          NUMBER,
            pn_cupo,--                                NUMBER(16,2),
            pn_saldoactual,--                         NUMBER(16,2),
            pn_saldopromedioultimos6meses,--          NUMBER(16,2),
            pn_porcentajeusotarjeta,--                NUMBER(16,2),
            pn_porcerelaciondeudatcdeudatotal,-- NUMBER(16,2),
            pv_numerotarjetainv,--                    VARCHAR2(60),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. EQ360_CALI_DETALLE_TARJETAS '||sqlerrm;
    return;
  END P_GUARDAR_CALI_DET_TARJ;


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
                                   pv_error                        out varchar2)
  IS
    ln_score      number:=0;
  BEGIN
    
    if pn_score = -999999 then
      ln_score:=0;
    else
      ln_score:=pn_score;
    end if;
    
    insert into EQ360_SCORE_V4_V10
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            ln_score,--                NUMBER,
            pn_totalacum,--            NUMBER,
            pn_tasademalosacum,--      NUMBER(15,2),
            pn_scoremin,--             NUMBER(15,2),
            pn_scoremax,--             NUMBER(15,2),
            pv_fechainicial,--         DATE,
            pv_fechafinal,--           DATE,
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. SCORE_V4_V10_EQTC '||sqlerrm;
    return;
  END P_GUARDAR_SCORE_V4_V10;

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
                                     pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_MANEJO_CTA_CORRIENTES
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,--, VARCHAR2(13) not null,
            pv_numerodocumentoinv,--   VARCHAR2(13),
            pv_nombresujetoinv,--      VARCHAR2(100),
            pv_fechainhabilitacion,--  VARCHAR2(30),
            pn_tiempoinhabilitacion,-- NUMBER,
            pv_accion,--               VARCHAR2(100),
            pv_motivoinv,--            VARCHAR2(200),
            pv_codigoinhabilitado,--   VARCHAR2(2),
            pn_numeroprotestos,--      NUMBER,
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_MANEJO_CTA_CTE_TC '||sqlerrm;
    return;
  END P_GUARDAR_MANEJO_CTA_CTE;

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
                                      pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_DEUDA_REP_INFOCOM
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,--, VARCHAR2(13) not null,
            pv_institucion,--          VARCHAR2(200),
            pv_fechacorte,--           VARCHAR2(30),
            pv_tipodeudor,--           VARCHAR2(15),
            pn_total,--                NUMBER(16,2),
            pn_porvencer,--            NUMBER(16,2),
            pn_nodevengaint,--         NUMBER(16,2),
            pn_vencido,--              NUMBER(16,2),
            pn_demandajudicial,--      NUMBER(16,2),
            pn_carteracastigada,--     NUMBER(16,2),
            pn_diasvencido,--          NUMBER,
            pn_codigoinstitucioninv,-- NUMBER,
            pv_codtipodeudorinv,--     VARCHAR2(1),
            pv_numerodocumentoinv,--   VARCHAR2(13),
            pv_nombresujetoinv,--      VARCHAR2(200),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_DEU_REP_INFOCOM '||sqlerrm;
    return;
  END P_GUARDAR_DEU_REP_INFOCOM;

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
                                           pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_DEUDA_REP_SEG_SOCIAL
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,--, VARCHAR2(13) not null,
            pv_fechacorte,--                 VARCHAR2(50),
            pn_codigoinstitucioninv,--       NUMBER,
            pv_institucion,--                VARCHAR2(100),
            pn_codigotipodeudorinv,--        NUMBER,
            pv_tipodeudor,--                 VARCHAR2(60),
            pv_codigotipocreditoinv,--       VARCHAR2(2),
            pv_tipocredito,--                VARCHAR2(50),
            pv_codigocausalvinculacioninv,-- VARCHAR2(4),
            pv_causalvinculacion,--          VARCHAR2(50),
            pv_calificacion,--               VARCHAR2(1),
            pv_calificacionhomologada,--     VARCHAR2(1),
            pn_totalvencer,--                NUMBER(16,2),
            pn_nodevengaint,--               NUMBER(16,2),
            pn_totalvencido,--               NUMBER(16,2),
            pn_demandajudicial,--            NUMBER(16,2),
            pn_carteracastigada,--           NUMBER(16,2),
            pn_saldodeuda,--                 NUMBER(16,2),
            pv_acuerdoconcordato,--          VARCHAR2(1),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. EQ360_DEUDA_REP_SEG_SOCIAL '||sqlerrm;
    return;
  END P_GUARDAR_DEUDA_REP_SEG_SOCIAL;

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
                                          pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_ANALISIS_SALDOS_VEN_SF
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_fechacorte,--           VARCHAR2(30),
            pv_institucion,--          VARCHAR2(100),
            pn_codigoinstitucioninv,-- NUMBER(15,2),
            pn_totalporvencer,--       NUMBER(15,2),
            pn_porvencer0a1,--         NUMBER(15,2),
            pn_porvencer1a3,--         NUMBER(15,2),
            pn_porvencer3a6,--         NUMBER(15,2),
            pn_porvencer6a12,--        NUMBER(15,2),
            pn_porvencer12,--          NUMBER(15,2),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_ANALI_SALDOS_VEN_SF_360 '||sqlerrm;
    return;
  END P_GUARDAR_ANALI_SALDOS_VEN_SF;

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
                                          pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_VAL_DEUDA_TOT_3_SEG
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,--, VARCHAR2(13) not null,
            pv_titulo,--               VARCHAR2(100),
            pv_titulowsinv,--          VARCHAR2(100),
            pn_porvencer,--            NUMBER(15,2),
            pn_nodevengaint,--         NUMBER(15,2),
            pn_vencido,--              NUMBER(15,2),
            pn_total,--                NUMBER(15,2),
            pn_demandajudicial,--      NUMBER(15,2),
            pn_carteracastigada,--     NUMBER(15,2),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. HISTORICO_CUOTA_ESTIMADA_360 '||sqlerrm;
    return;
  END P_GUARDAR_VAL_DEUDA_TOT_3_SEG;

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
                                        pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_CUOTA_EST_MEN_WEB
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,--, VARCHAR2(13) not null,
            pn_pago,--                       NUMBER(15,2),
            pn_numerocreditoscomercial,--    NUMBER,
            pn_totalvencido,--               NUMBER(15,2),
            pn_totaldemanda,--               NUMBER(15,2),
            pn_totalcartera,--               NUMBER(15,2),
            pn_numerocreditosiece,--         NUMBER,
            pn_numerooperacionesexcluidas,-- NUMBER,
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. CUOTA_EST_MEN_WEB_360 '||sqlerrm;
    return;
  END P_GUARDAR_CUOTA_EST_MEN_WEB;

  --==Mantiene historial crediticio desde
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_MANT_HISTO_CRED(pn_id_codigo_consulta           in number,
                                          pv_numero_id_consultada     in varchar2,
                                          pv_titulo                   in varchar2,
                                          pv_primerafecha             in varchar2,
                                          pn_num_reg                  in number,
                                          pv_error                    out varchar2)
  IS
  BEGIN
    insert into EQ360_MANT_HISTO_CRED
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_titulo,--               VARCHAR2(50),
            pv_primerafecha,--         VARCHAR2(30),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_MANT_HISTO_CRED_360 '||sqlerrm;
    return;
  END P_GUARDAR_MANT_HISTO_CRED;

  --==Directo(Titular y Codeudor) Perido Marzo 2018 a Marzo 2021
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_IDEN_PER_RIESGO_DIR(pn_id_codigo_consulta       in number,
                                          pv_numero_id_consultada     in varchar2,
                                          pv_indicador                in varchar2,
                                          pv_valor                    in varchar2,
                                          pv_fecha                    in varchar2,
                                          pn_num_reg                  in number,
                                          pv_error                    out varchar2)
  IS
  BEGIN
    insert into EQ360_IDEN_PERFIL_RIESGO_DIREC
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_indicador,--            VARCHAR2(30),
            pv_valor,--                VARCHAR2(100),
            pv_fecha,--                VARCHAR2(30),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_MANT_HISTO_CRED_360 '||sqlerrm;
    return;
  END P_GUARDAR_IDEN_PER_RIESGO_DIR;

  --==Directo (Titular y Codeudor) periodo 6 ultimos meses de Octubre 2020 a Marzo 2021
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_IDEN_PER_RIES_DIR_6M(pn_id_codigo_consulta       in number,
                                          pv_numero_id_consultada     in varchar2,
                                          pv_indicador                in varchar2,
                                          pv_valor                    in varchar2,
                                          pv_fecha                    in varchar2,
                                          pn_num_reg                  in number,
                                          pv_error                    out varchar2)
  IS
  BEGIN
    insert into EQ360_IDEN_PER_RIE_DIR_6MESES
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_indicador,--            VARCHAR2(30),
            pv_valor,--                VARCHAR2(100),
            pv_fecha,--                VARCHAR2(30),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_MANT_HISTO_CRED_360 '||sqlerrm;
    return;
  END P_GUARDAR_IDEN_PER_RIES_DIR_6M;  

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
                                      pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_DEUDA_HISTORICA
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,--, VARCHAR2(13) not null,
            pv_fechacorte,--           VARCHAR2(30),
            pv_fechacorteparam,--      VARCHAR2(30),
            pn_porvencer,--            NUMBER(15,2),
            pn_nodevengaint,--         NUMBER(15,2),
            pn_vencido0a1,--           NUMBER(15,2),
            pn_vencido1a2,--           NUMBER(15,2),
            pn_vencido2a3,--           NUMBER(15,2),
            pn_vencido3a6,--           NUMBER(15,2),
            pn_vencido6a9,--           NUMBER(15,2),
            pn_vencido9a12,--          NUMBER(15,2),
            pn_vencido12a24,--         NUMBER(15,2),
            pn_vencido24,--            NUMBER(15,2),
            pn_vencido36,--            NUMBER(15,2),
            pn_demandajudicial,--      NUMBER(15,2),
            pn_carteracastigada,--     NUMBER(15,2),
            pn_saldodeuda,--           NUMBER(15,2),
            pv_tipodeudaparam,--       VARCHAR2(10),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_DEUDA_HISTORICA_360 '||sqlerrm;
    return;
  END P_GUARDAR_DEUDA_HISTORICA;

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
                                          pv_error                          out varchar2)
  IS
  BEGIN
    insert into EQ360_GAR_PER_CODEU_OP_VI
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_tipodeudor,--                  VARCHAR2(60),
            pv_nombretitular,--               VARCHAR2(300),
            pv_identificaciontitular,--       VARCHAR2(13),
            pv_numerooperacion,--             VARCHAR2(22),
            pv_institucion,--                 VARCHAR2(60),
            pn_deudatotal,--                  NUMBER(15,2),
            pv_codigoinstitucionparam,--      NUMBER(15,2),
            pv_operacionparam,--              VARCHAR2(22),
            pv_codigotipodeudorparam,--       VARCHAR2(1),
            pv_tipodocumentotitularparam,--   VARCHAR2(1),
            pv_numerodocumentotitularparam,-- VARCHAR2(13),
            pv_fechacorteparam,--             VARCHAR2(30),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_GAR_PER_CODEU_OP_VI_360 '||sqlerrm;
    return;
  END P_GUARDAR_GAR_PER_CODEU_OP_VI;  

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
                                         pv_error                          out varchar2)
  IS
  BEGIN
    insert into EQ360_GAR_PER_OPE_NO_VIGENTES
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_tipodeudor,--           VARCHAR2(60),
            pv_fechaconcesion,--       VARCHAR2(30),
            pv_fechaeliminacin,--      VARCHAR2(30),
            pv_numerodocumento,--      VARCHAR2(13),
            pv_nombresujeto,--         VARCHAR2(300),
            pv_institucion,--          VARCHAR2(60),
            pv_numerooperacion,--      VARCHAR2(22),
            pn_valoroperacion,--       NUMBER(15,2),
            pv_fechacancelacin,--      VARCHAR2(30),
            pv_fechacorteinv,--        VARCHAR2(30),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_GAR_PER_OPE_NO_VIG_360 '||sqlerrm;
    return;
  END P_GUARDAR_GAR_PER_OPE_NO_VIG;  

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
                                    pv_error                          out varchar2)
  IS
  BEGIN
    insert into EQ360_VINCULACION_INS_FINAN
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pn_codigoinstitucioninv,-- NUMBER(15,2),
            pv_institucion,--          VARCHAR2(60),
            pv_vinculacion,--          VARCHAR2(30),
            pv_causal,--               VARCHAR2(200),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. P_GUARDAR_VIN_INS_FINAN_360 '||sqlerrm;
    return;
  END P_GUARDAR_VIN_INS_FINAN;  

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
                                         pv_error                        out varchar2)
  IS
  BEGIN
    insert into EQ360_ENTIDADES_CONSULTA
    values( pn_id_codigo_consulta,--   NUMBER not null,
            pv_numero_id_consultada,-- VARCHAR2(13) not null,
            pv_nombrecliente,--        VARCHAR2(200),
            pv_mes1,--                 VARCHAR2(10),
            pv_mes2,--                 VARCHAR2(10),
            pv_mes3,--                 VARCHAR2(10),
            pv_mes4,--                 VARCHAR2(10),
            pv_mes5,--                 VARCHAR2(10),
            pv_mes6,--                 VARCHAR2(10),
            pv_mes7,--                 VARCHAR2(10),
            pv_mes8,--                 VARCHAR2(10),
            pv_mes9,--                 VARCHAR2(10),
            pv_mes10,--                VARCHAR2(10),
            pv_mes11,--               VARCHAR2(10),
            pv_mes12,--                VARCHAR2(10),
            pv_resaltadainv,--         VARCHAR2(10),
            pn_num_reg --              NUMBER
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. ENTIDADES_CONSULTA_360 '||sqlerrm;
    return;
  END P_GUARDAR_ENTIDADES_CONSULTA;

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
                                 pv_error                  out varchar2)
  IS
  BEGIN 
    --return;
    OPEN C_ID_CONSULTADA FOR
       select cc.id_codigo_consulta, cc.numero_id_consultada,
             cc.tipo_identificacion, cc.es_socio, 
             cc.codigo_socio,cc.codigo_usuario,
             (select su.usu_apellidos || ' ' || su.usu_nombres 
             from sifv_usuarios_sistema su
             where su.codigo_usuario = cc.codigo_usuario) nombres_usuario,
             cc.fecha_consulta,
             (select ic.nombresujeto from EQ360_ID_CONSULTADA ic
             where ic.id_codigo_consulta = cc.id_codigo_consulta
             and ic.numero_id_consultada = cc.numero_id_consultada) nombresujeto,
             cc.codigo_sucursal, f_nombre_sucursal(cc.codigo_sucursal) nombre_sucursal
      from EQ360_CABECERA_CONSULTAS cc
      where cc.id_codigo_consulta = pn_id_codigo_consulta
      and numero_id_consultada = pv_cedula_consulta;
    
    OPEN C_SCORE_V4 FOR  
      select * from EQ360_SCORE_V4_V10
      where id_codigo_consulta = pn_id_codigo_consulta
      and numero_id_consultada = pv_cedula_consulta; 

    OPEN C_RESU_SEG FOR
      select * from EQ360_RESULTADO_SEGMENTACION
      where id_codigo_consulta = pn_id_codigo_consulta
      and numero_id_consultada = pv_cedula_consulta;  

    OPEN C_RESU_POLITICAS FOR
      select * from EQ360_RESULTADO_POLITICAS
      where id_codigo_consulta = pn_id_codigo_consulta
      and numero_id_consultada = pv_cedula_consulta;  

    OPEN C_DET_TARJ FOR
      select * from EQ360_CALI_DETALLE_TARJETAS
      where id_codigo_consulta = pn_id_codigo_consulta
      and numero_id_consultada = pv_cedula_consulta;  

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de obtener la informacion del reporte: ' || sqlerrm;      
  END P_REPORTE_EQUIFAX360;
  
  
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
                                pv_error                  OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_comp_estructura_ven
        values(
            pn_id_codigo_consulta,     --NUMBER,
            pv_numero_id_consultada,   --VARCHAR2,
            pv_fechacorte,             --VARCHAR2,
            pv_institucion,            --VARCHAR2,
            pn_porvencer,              --NUMBER,
            pn_vencido,                --NUMBER,
            pn_nodevengaint,           --NUMBER,
            pn_saldodeuda,             --NUMBER,
            pn_demandajudicial,        --NUMBER,
            pn_carteracastigada,       --NUMBER,
            pn_codigoinstitucionparam, --NUMBER,
            pv_acuerdoconcordatorio,   --VARCHAR2,
            pv_institucionparam,       --VARCHAR2,
            pv_opcion,                 --VARCHAR2,
            pv_opcionparam,            --VARCHAR2,
            pn_num_reg                --NUMBER,
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_re_comp_estructura_ven_3600 '||sqlerrm;
    return;
    END p_guardar_re_comp_estructura_ven_3600;
    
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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_ultima_consulta_reporte
        values (
            pn_id_codigo_consulta,   --NUMBER,
            pv_numero_id_consultada, --VARCHAR2,
            pv_usuario,              --VARCHAR2,
            pv_fechaultimaconsulta,  --VARCHAR2,
            pv_mensajeerror,         --VARCHAR2,
            pn_num_reg               --NUMBER,
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_ultima_consulta_reporte '||sqlerrm;
    return;                                
    END p_guardar_ultima_consulta_reporte;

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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_indicador_covid360
        values (
            pn_id_codigo_consulta,   --NUMBER NOT NULL,
            pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
            pn_indicadorcovid,       --NUMBER,
            pn_ingreso,              --NUMBER(16, 2),
            pn_cuotafinanciera,      --NUMBER(16, 2),
            pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_indicador_covid360 '||sqlerrm;
    return;                                
    END p_guardar_indicador_covid360;
    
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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_historico_score
        values(
            pn_id_codigo_consulta,   --NUMBER NOT NULL,
            pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
            pv_retroactivo,          --VARCHAR2(50),
            pn_score,                --NUMBER,
            pn_gmin,                 --NUMBER,
            pn_gmax,                 --NUMBER,
            pn_ymin,                 --NUMBER,
            pn_ymax,                 --NUMBER,
            pn_rmin,                 --NUMBER,
            pn_rmax,                 --NUMBER,
            pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_historico_score '||sqlerrm;
    return;     
    END p_guardar_historico_score;
    
  --==Historico Vencidos Comercial 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_vencidos_comercial (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldovencido         IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_historico_vencidos_comercial
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_retroactivo,          ---VARCHAR2(50),
                pn_saldovencido,         --NUMBER(16, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_historico_vencidos_comercial '||sqlerrm;
    return;   
    END p_guardar_historico_vencidos_comercial;
    
  --==Historico Endeudamiento Financiero 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_endeudamiento_financiero (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldototal           IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_historico_endeudamiento_financiero
        values(
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_retroactivo,          --VARCHAR2(50),
                pn_saldototal,           --NUMBER(16, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_historico_endeudamiento_financiero '||sqlerrm;
    return;                                   
    END p_guardar_historico_endeudamiento_financiero;
    
  --==Historico Endeudamiento Comercial 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_endeudamiento_comercial (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldototal           IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2)
        IS
    BEGIN
        insert into eq360_historico_endeudamiento_comercial
        values(
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_retroactivo,          --VARCHAR2(50),
                pn_saldototal,           --NUMBER(16, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_historico_endeudamiento_comercial '||sqlerrm;
    return;                                   
    END p_guardar_historico_endeudamiento_comercial;
    
  --==Historico Vencidos Financiero 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_vencidos_financiero (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_saldovencido         IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_historico_vencidos_financiero
        values(
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_retroactivo,          --VARCHAR2(50),
                pn_saldovencido,         --NUMBER(16, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_historico_vencidos_financiero '||sqlerrm;
    return;                                   
    END p_guardar_historico_vencidos_financiero;
    
  --==Historico Cuota Estimada 360 ==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_cuota_estimada (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pn_orden                IN NUMBER,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_coutamensual         IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_historico_cuota_estimada
        values(
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pn_orden,                --NUMBER,
                pv_retroactivo,          --VARCHAR2(50),
                pn_coutamensual,         --NUMBER(16, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_historico_cuota_estimada '||sqlerrm;
    return;                                  
    END p_guardar_historico_cuota_estimada;
    
  --==Historico Acreedores 360==--
  --=====================================================================================
  --=====================================================================================
    PROCEDURE p_guardar_historico_acreedores (
                                    pn_id_codigo_consulta   IN NUMBER,
                                    pv_numero_id_consultada IN VARCHAR2,
                                    pv_retroactivo          IN VARCHAR2,
                                    pn_acreedores           IN NUMBER,
                                    pn_num_reg              IN NUMBER,
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_historico_acreedores
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_retroactivo,          --VARCHAR2(50),
                pn_acreedores,           --NUMBER,
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_historico_acreedores '||sqlerrm;
    return;                                    
    END p_guardar_historico_acreedores;
    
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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_analisis_saldos_por_vencer
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_periodooperacion,     --VARCHAR2(50),
                pn_cantidadoperaciones,  --NUMBER,
                pn_saldosporvencer,      --NUMBER(16, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_analisis_saldos_x_vencer '||sqlerrm;
    return;                                      
    END p_guardar_analisis_saldos_x_vencer;
    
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
                                    pv_error                      OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_informacion_sri
        values (
                pn_id_codigo_consulta,         --NUMBER NOT NULL,
                pv_numero_id_consultada,       --VARCHAR2(13) NOT NULL,
                pv_nombre,                     --VARCHAR2(150),
                pv_actividad,                  --VARCHAR2(300),
                pv_ruc,                        --VARCHAR2(13),
                pv_direccion,                  --VARCHAR2(100),
                pv_estadocontribuyente,        --VARCHAR2(50),
                pv_clasecontribuyente ,        --VARCHAR2(50),
                pv_codigociiu,                 --VARCHAR2(30),
                pv_fechainicioactividades,     --VARCHAR2(30),
                pv_fechasuspencionactividades, --VARCHAR2(30),
                pn_numeroestablecimiento,      --NUMBER(4),
                pv_obligado,                   --VARCHAR2(2),
                pv_nombrefantasiacomercial,    --VARCHAR2(100),
                pn_num_reg                     --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_informacion_sri '||sqlerrm;
    return;                                      
    END p_guardar_informacion_sri;    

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
                                    pv_error                  OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_resumen_protestos_morosidades
        values (
                pn_id_codigo_consulta,     --NUMBER NOT NULL,
                pv_numero_id_consultada,   --VARCHAR2(13) NOT NULL,
                pn_morosidades,            --NUMBER,
                pn_protestos,              --NUMBER,
                pn_montototalmorosidades,  --NUMBER(16, 2),
                pn_totalnumerooperaciones, --NUMBER,
                pn_num_reg                 --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_resumen_protestos_morosidades '||sqlerrm;
    return;                                                                            
    END p_guardar_resumen_protestos_morosidades; 
    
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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_datos_resumen_informe
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pn_montototalopeimpagos, --NUMBER(16, 2),
                pn_numtotalopeimpagos,   --NUMBER,
                pv_tipo,                 --VARCHAR2(30),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_datos_resumen_informe '||sqlerrm;
    return;                                           
    END p_guardar_datos_resumen_informe;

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
                                    pv_error                  OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_rec_comp_estructura_ven
        values(
                pn_id_codigo_consulta,     --NUMBER NOT NULL,
                pv_numero_id_consultada,   --VARCHAR2(13) NOT NULL,
                pv_fechacorte,             --VARCHAR2(30),
                pv_institucion,            --VARCHAR2(200),
                pn_porvencer,              --NUMBER(16, 2),
                pn_vencido,                --NUMBER(16, 2),
                pn_nodevangaint,           --NUMBER(16, 2),
                pn_saldodeuda,             --NUMBER(16, 2),
                pn_demandajudicial,        --NUMBER(16, 2),
                pn_carteracastigada,       --NUMBER(16, 2),
                pn_codigoinstitucionparam, --NUMBER,
                pv_acuerdoconcordatorio,   --VARCHAR2(100),
                pv_institucionparam,       --VARCHAR2(200),
                pv_opcion,                 --VARCHAR2(20),
                pv_opcionparam,            --VARCHAR2(20),
                pn_num_reg                 --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_datos_resumen_informe '||sqlerrm;
    return;
    END p_guardar_re_comp_estructura_ven;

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
                                    pv_error                  OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_ult_10operaciones_canceladas
        values(
                pn_id_codigo_consulta,     --NUMBER NOT NULL,
                pv_numero_id_consultada,   --VARCHAR2(13) NOT NULL,
                pn_codigoinstitucioninv,   --NUMBER,
                pv_institucion,            --VARCHAR2(150),
                pv_numerooperaciones,      --VARCHAR2(30),
                pn_valororiginal,          --NUMBER(16, 2),
                pv_codformacancelacioninv, --VARCHAR2(3),
                pv_formacancelacion,       --VARCHAR2(30),
                pv_fechacancelacion,       --VARCHAR2(30),
                pn_num_reg                 --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_ultimas_10operaciones_canceladas '||sqlerrm;
    return;                                
    END p_guardar_ultimas_10operaciones_canceladas;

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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_wso_graficar_evo_deuda
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_fechacorte,           --VARCHAR2(30),
                pn_total,                --NUMBER(16, 2),
                pn_vencidos,             --NUMBER(16, 2),
                pn_num_reg               --NUMBER
        );                         
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_wso_graficar_evo_deuda '||sqlerrm;
    return;      
    END p_guardar_wso_graficar_evo_deuda;   
    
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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
    insert into eq360_sujeto_al_dia_infocom
    values (
            pn_id_codigo_consulta,   --NUMBER NOT NULL,
            pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
            pv_institucion,          --VARCHAR2(150),
            pv_fechacorte,           --VARCHAR2(30),
            pv_mensaje,              --VARCHAR2(300),
            pn_num_reg               --NUMBER
    );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_sujeto_al_dia_infocom '||sqlerrm;
    return;                                          
    END p_guardar_sujeto_al_dia_infocom;    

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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_grafica_evo_total_vencida
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pn_mesesatrasparam,      --NUMBER,
                pv_tipodeudaparam,       --VARCHAR2(5),
                pn_tienedatos,           --NUMBER(4),
                pv_nombrereporte,        --VARCHAR2(100),
                pv_nombretipodeudorinv,  --VARCHAR2(5),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_grafico_evo_total_vencida '||sqlerrm;
    return;                                     
    END p_guardar_grafico_evo_total_vencida;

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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_det_deu_act_rep_rfr360
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_institucion,          --VARCHAR2(100),
                pv_fecha_de_corte,       --VARCHAR2(30),
                pv_tipo_riesgo,          --VARCHAR2(20),
                pv_tipo_credito,         --VARCHAR2(30),
                pn_cupo_monto_original,  --NUMBER(15, 2),
                pv_fecha_apertura,       --VARCHAR2(30),
                pv_fecha_vencimiento,    --VARCHAR2(30),
                pv_calif_propia,         --VARCHAR2(5),
                pn_total_vencer,         --NUMBER(15, 2),
                pn_ndi,                  --NUMBER(15, 2),
                pn_total_vencido,        --NUMBER(15, 2),
                pn_dem_jud,              --NUMBER(15, 2),
                pn_cart_cast,            --NUMBER(15, 2),
                pn_saldo_deuda,          --NUMBER(15, 2),
                pn_cuota_mensual,        --NUMBER(15, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_det_deuda_act_rep_rfr360 '||sqlerrm;
    return;                                    
    END p_guardar_det_deuda_act_rep_rfr360;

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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_det_deu_act_rep_sbs360
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pv_institucion,          --VARCHAR2(100),
                pv_fecha_de_corte,       --VARCHAR2(30),
                pv_tipo_riesgo,          --VARCHAR2(20),
                pv_tipo_credito,         --VARCHAR2(30),
                pn_cupo_monto_original,  --NUMBER(15, 2),
                pv_fecha_apertura,       --VARCHAR2(30),
                pv_fecha_vencimiento,    --VARCHAR2(30),
                pv_calif_propia,         --VARCHAR2(5),
                pn_total_vencer,         --NUMBER(15, 2),
                pn_ndi,                  --NUMBER(15, 2),
                pn_total_vencido,        --NUMBER(15, 2),
                pn_dem_jud,              --NUMBER(15, 2),
                pn_cart_cast,            --NUMBER(15, 2),
                pn_saldo_deuda,          --NUMBER(15, 2),
                pn_cuota_mensual,        --NUMBER(15, 2),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_det_deuda_act_rep_sbs360 '||sqlerrm;
    return;                                    
    END p_guardar_det_deuda_act_rep_sbs360;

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
                                    pv_error                  OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_det_dis_endeudamiento_educativo
        values (
                pn_id_codigo_consulta,     --NUMBER NOT NULL,
                pv_numero_id_consultada,   --VARCHAR2(13) NOT NULL,
                pv_fechacorte,             --VARCHAR2(30),
                pv_fechacorteparam,        --VARCHAR2(30),
                pn_codigoinstitucionparam, --NUMBER,
                pv_institucion,            --VARCHAR2(150),
                pv_tipocreditoparam,       --VARCHAR2(10),
                pn_saldodeuda,             --NUMBER(16, 2),
                pn_demandajudicial,        --NUMBER(16, 2),
                pn_carteracastigada,       --NUMBER(16, 2),
                pn_titular,                --NUMBER(16, 2),
                pn_garante,                --NUMBER(16, 2),
                pn_codeudor,               --NUMBER(16, 2),
                pn_tarjetacredito,         --NUMBER(16, 2),
                pv_acuerdoconcordatorio,   --VARCHAR2(50),
                pv_detalle,                --VARCHAR2(20),
                pv_resaltadainv,           --VARCHAR2(3),
                pv_opcion,                 --VARCHAR2(10),
                pv_opcionparam,            --VARCHAR2(10),
                pn_num_reg                 --NUMBER
        );                               
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. eq360_det_dis_endeudamiento_educativo '||sqlerrm;
    return;    
    END p_guardar_re_det_dist_endeudamiento_educativo;
  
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
                                    pv_error                        OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_evo_hist_dist_endeudamiento
        values (
                pn_id_codigo_consulta,           --NUMBER NOT NULL,
                pv_numero_id_consultada,         --VARCHAR2(13) NOT NULL,
                pv_fechacorte,                   --VARCHAR2(30),
                pv_nom_institucion,              --VARCHAR2(150),
                pv_tipo_deudor,                  --VARCHAR2(50),
                pn_val_x_vencer,                 --NUMBER(16, 2),
                pn_val_vencido,                  --NUMBER(16, 2),
                pn_val_ndi,                      --NUMBER(16, 2),
                pn_val_dem_judicial,             --NUMBER(16, 2),
                pn_val_cart_castigada,           --NUMBER(16, 2),
                pn_num_dias_vencido_actualizado, --NUMBER,
                pn_num_reg                       --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_evo_historico_dist_endeudamiento '||sqlerrm;
    return;                                       
    END p_guardar_evo_historico_dist_endeudamiento;   
    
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
                                    pv_error                    OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_fact_influyen_scorev4
        values (
                pn_id_codigo_consulta,       --NUMBER NOT NULL,
                pv_numero_id_consultada,     --VARCHAR2(13) NOT NULL,
                pv_segmento,                 --VARCHAR2(5),
                pn_cupotarjetacredito,       --NUMBER(16, 2),
                pn_tiempodesdeprimercredito, --NUMBER,
                pn_utilizaciontc,            --NUMBER(16, 2),
                pn_deudatotal,               --NUMBER(16, 2),
                pn_maximomontootorgado,      --NUMBER(16, 2),
                pn_diadeatraso,              --NUMBER,
                pn_ratiodeudareciente,       --NUMBER(6, 2),
                pn_tiemposinoperaciones,     --NUMBER,
                pn_ratiodeudavencida,        --NUMBER(6, 2),
                pn_presenciaconsultas,       --NUMBER,
                pn_presenciamora,            --NUMBER,
                pn_num_reg,                   --NUMBER
                pn_cantidadoperacionessinmora, --NUMBER,
                pn_cantidadoperacionesconmora,           --NUMBER,
                pn_valordeudasvencidas,                  --NUMBER(16, 2),
                pn_valordeudascastigadasdemandajudicial --NUMBER,
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. p_guardar_fac_influyen_scorev4 '||sqlerrm;
    return;                                       
    END p_guardar_fac_influyen_scorev4;
    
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
                                    pv_error                OUT VARCHAR2)
    IS
    BEGIN
        insert into eq360_cred_otgds_12ult_meses_edu
        values (
                pn_id_codigo_consulta,   --NUMBER NOT NULL,
                pv_numero_id_consultada, --VARCHAR2(13) NOT NULL,
                pn_codigoinstitucioninv, --NUMBER,
                pv_institucion,          --VARCHAR2(150),
                pv_estadooperacion,      --VARCHAR2(30),
                pv_tipocredito,          --VARCHAR2(30),
                pn_valoroperacion,       --NUMBER(16, 2),
                pn_titular,              --NUMBER(16, 2),
                pn_codeudor,             --NUMBER(16, 2),
                pn_garante,              --NUMBER(16, 2),
                pv_fechaconcesion,       --VARCHAR2(30),
                pv_fechavencimiento,     --VARCHAR2(30),
                pv_codestadoopinv,       --VARCHAR2(3),
                pv_codtipocreditoinv,    --VARCHAR2(3),
                pv_codtipodeudorinv,     --VARCHAR2(3),
                pv_codcalificacioninv,   --VARCHAR2(50),
                pn_num_reg               --NUMBER
        );
    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. eq360_cred_otgds_12ult_meses_edu '||sqlerrm;
    return;                                                 
    END p_guardar_cred_otgds_12ult_meses_educativo;
    
  --Agregado por Adrian Carchipulla, el 20/03/2022
  --=====================================================================================
  --=====================================================================================
  PROCEDURE P_GUARDAR_TRAMAS_CONSULTAS_EQ360(pn_id_codigo_consulta        in number,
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
                                          pv_xmlresponse                  IN CLOB DEFAULT EMPTY_CLOB())
  IS
  BEGIN
    insert into EQ360_TRAMAS_CONSULTAS
    (
	    	id_codigo_consulta,
	    	numero_id_consultada,
	    	tipo_identificacion,
	    	es_socio,
	    	codigo_socio,
	    	codigo_empresa,
	    	codigo_agencia,
	    	codigo_sucursal,
	    	codigo_usuario,
	    	nombre_maquina,
	    	fecha_consulta,
	    	codigo_canal,
	    	xmlrequest,
	    	xmlresponse
    )
    values( pn_id_codigo_consulta,--        NUMBER not null,
            pv_numero_id_consultada,--      VARCHAR2(13) not null,
            pv_tipo_identificacion,--       VARCHAR2(1),
            pv_es_socio,--                  VARCHAR2(1),
            pn_codigo_socio,--              NUMBER(15),
            pn_codigo_empresa,--            NUMBER(4),
            pn_codigo_agencia,--            NUMBER(4),
            pn_codigo_sucursal,--           NUMBER(4),
            pn_codigo_usuario,--            NUMBER(5),
            pv_nombre_maquina,--            VARCHAR2(100),
            sysdate, --fecha_consulta            DATE
            pn_codigo_canal,
            pv_xmlrequest,
            pv_xmlresponse                
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. TRAMAS_EQ360 '||sqlerrm;
    return;
  END P_GUARDAR_TRAMAS_CONSULTAS_EQ360;

  ---Almacena la tabla: DetalleDeudaActualReportadaSICOM360
  ---Agregado el: 28/03/2023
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
                                            pv_error                        out varchar2)
  IS
  BEGIN 
    insert into coopcrea.eq360_det_deu_act_rep_infocom(
        ID_CODIGO_CONSULTA,   --NOT NULL NUMBER        
        NUMERO_ID_CONSULTADA, --NOT NULL VARCHAR2(13)  
        INSTITUCION,                   --VARCHAR2(100) 
        FECHA_DE_CORTE,                --VARCHAR2(30)  
        TIPO_RIESGO,                   --VARCHAR2(20)  
        TIPO_CREDITO,                  --VARCHAR2(30)  
        CUPO_MONTO_ORIGINAL,           --NUMBER(15,2)  
        FECHA_APERTURA,                --VARCHAR2(30)  
        FECHA_VENCIMIENTO,             --VARCHAR2(30)  
        CALIF_PROPIA,                  --VARCHAR2(5)   
        TOTAL_VENCER,                  --NUMBER(15,2)  
        NDI,                           --NUMBER(15,2)  
        TOTAL_VENCIDO,                 --NUMBER(15,2)  
        DEM_JUD,                       --NUMBER(15,2)  
        CART_CAST,                     --NUMBER(15,2)  
        SALDO_DEUDA,                   --NUMBER(15,2)  
        CUOTA_MENSUAL,                 --NUMBER(15,2)  
        NUM_REG                        --NUMBER 
      )
    values(
        pn_id_codigo_consulta,
        pv_numero_id_consultada,
        pv_institucion,
        pv_fecha_corte,
        pv_tipo_riesgo,
        pv_tipo_credito,
        pn_cupo_monto_original,
        pn_fecha_apertura,
        pn_fecha_vencimiento,
        pn_calif_propia,
        pn_total_vencer,
        pn_ndi,
        pn_total_vencido,
        pn_dem_jud,
        pn_cart_cast,
        pn_saldo_deuda,
        pn_cuota_mensual,
        pn_num_reg
      );

    EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. DET_DEUDA_ACT_REP_SICOM360 '||sqlerrm;
    return;
  END P_GUARDAR_DET_DEUDA_ACT_REP_SICOM360;  
        
end PK_EQUIFAX_360;
