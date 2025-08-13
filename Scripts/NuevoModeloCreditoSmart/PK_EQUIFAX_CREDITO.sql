CREATE OR REPLACE package COOPCREA.PK_EQUIFAX_CREDITO is

  -- Author  : RICARDO VELASTEGUI
  -- Created : 21/10/2022 16:28:54
  -- Purpose : MODULO DE CREDITOS EQUIFAX

  -- Public type declarations
  TYPE ref_cursor IS REF CURSOR;

   PROCEDURE P_GRABAR_EQUI_CRED_CONSULTA(p_idConsulta in number,
                              p_xmlRequest in clob,
                              p_xmlResult in clob,
                              p_mensajeError in varchar2,
                              p_NumeroIdentificacion in varchar2,
                              p_codigoUsuario in number,
                              p_codigoCanal in varchar2,
                              p_ERROR OUT VARCHAR2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_IDENTIFICACION_CONSULTADA(p_idConsulta in number,
                              p_NombreSujeto in varchar2,
                              p_TipoDocumentoDobleInfo in varchar2,
                              p_NumeroDocumentoDobleInfo in varchar2,
                              p_ERROR OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_IDENTIFICACION_CONSULTADA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_SEGMENTACION_CREA(p_idConsulta in number,
                              p_ResultadoEvaluacion in number,
                              p_SegmentacionCliente in varchar2,
                              p_ScoreDeudor in number,
                              p_RiesgoAcumulado in number,
                              p_ScoreSobreendeudamiento in number,
                              p_TipoConsulta in varchar2,
                              p_ScoreConyugue in number,
                              p_IngresoValidado in varchar2,
                              p_NivelIngresos in varchar2,
                              p_MontoAprobado in number,
                              p_Plazo in number,
                              p_TasaInteres in number,
                              p_CuotaMensual in number,
                              p_CapacidadPago in number,
                              p_TipoModelo in varchar2,
                              p_TipoClienteTitular in varchar2,
                              p_TipoClienteConyuge in varchar2,
                              p_Garantia in varchar2,
                              p_IngresaApp in varchar2,
                              p_ERROR OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_SEGMENTACION_CREA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_POLITICAS(p_idConsulta in number,
                              p_Politica in varchar2,
                              p_Valor in varchar2,
                              p_Decision in varchar2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_POLITICAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_AHORRO_ENCAJE_CREA(p_idConsulta in number,
                              p_Descripcion in varchar2,
                              p_Valor in varchar2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_AHORRO_ENCAJE_CREA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_PERSONAS_INHABILITADAS(p_idConsulta in number,
                              p_NumeroDocumentoInv in varchar2,
                              p_NombreSujetoInv in varchar2,
                              p_FechaInhabilitacion in date,
                              p_TiempoInhabilitacion in number,
                              p_Accion in varchar2,
                              p_MotivoInv in varchar2,
                              p_CodigoInhabilitado in varchar2,
                              p_NumeroProtestos in number,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_PERSONAS_INHABILITADAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_OFERTA_SUGERENCIA(p_idConsulta in number,
                              p_Detalle in varchar2,
                              p_Monto in number,
                              p_Plazo in number,
                              p_Cuota in number,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_OFERTA_SUGERENCIA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

   --================================================================
   --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_SUJETO_AL_DIA_INFOCOM(p_idConsulta in number,
                              p_Institucion in varchar2,
                              p_FechaCorte in varchar2,
                              p_Mensaje in varchar2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_SUJETO_AL_DIA_INFOCOM(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

    --================================================================
    --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS(p_idConsulta in number,
                              p_Titulo in varchar2,
                              p_TituloWSInv in varchar2,
                              p_PorVencer in number,
                              p_NoDevengaInt in number,
                              p_Vencido in number,
                              p_Total in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

    --================================================================
    --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL(p_idConsulta in number,
                              p_Pago in number,
                              p_NumeroCreditosComercial in number,
                              p_TotalVencido in number,
                              p_TotalDemanda in number,
                              p_TotalCartera in number,
                              p_Total in number,
                              p_DemandaJudicial in number,
                              p_NumeroCreditosIece in number,
                              p_Error OUT VARCHAR2);

     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

   --================================================================
   --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO(p_idConsulta in number,
                              p_Indicador in varchar2,
                              p_Valor in number,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

   --================================================================
   --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR(p_idConsulta in number,
                              p_PrincipalAcreedor in varchar2,
                              p_Porcentaje in number,
                              p_Error OUT VARCHAR2);

     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_VENCIDO_MAS_RECIENTE(p_idConsulta in number,
                              p_FechaCorte in DATE,
                              p_Institucion in varchar2,
                              p_ValorTotalVencido in number,
                              p_Error OUT VARCHAR2);

     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_VENCIDO_MAS_RECIENTE(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);  

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_OPERACION_MAS_RECIENTE(p_idConsulta in number,
                              p_Institucion in varchar2,
                              p_ValorOperacion in number,
                              p_FechaConcesion in VARCHAR2,
                              p_FechaCancelacion in VARCHAR2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_OPERACION_MAS_RECIENTE(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_TENDENCIA_DEUDA(p_idConsulta in number,
                              p_Deuda_3 in number,
                              p_Deuda_1 in number,
                              p_Disminucion in number,
                              p_Porcentaje in number,
                              p_Error OUT VARCHAR2);

     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_TENDENCIA_DEUDA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN(p_idConsulta in number,
                              p_FechaCorte in varchar2,
                              p_Institucion in varchar2,
                              p_CodigoInstitucionInv in number,
                              p_TotalPorVencer in number,
                              p_PorVencer0a1 in number,
                              p_PorVencer1a3 in number,
                              p_PorVencer3a6 in number,
                              p_PorVencer6a12 in number,
                              p_PorVencer12 in number,
                              p_Error OUT VARCHAR2);  

     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

   --================================================================
   --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2(p_idConsulta in number,
                              p_Indicador in varchar2,
                              p_Valor in varchar2,
                              p_Fecha in DATE,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

   --================================================================
   --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE(p_idConsulta in number,
                              p_Titulo in varchar2,
                              p_PrimeraFecha in varchar2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SICOM(p_idConsulta in number,
                              p_Institucion in varchar2,
                              p_FechaCorte in VARCHAR2,
                              p_TipoDeudor in varchar2,
                              p_Total in number,
                              p_PorVencer in number,
                              p_NoDevengaInt in number,
                              p_Vencido in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_DiasVencido in number,
                              p_CodigoInstitucionInv in number,
                              p_CodTipoDeudorInv in varchar2,
                              p_NumeroDocumentoInv in varchar2,
                              p_NombreSujetoInv in varchar2,
                              p_Error OUT VARCHAR2);


     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SICOM(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_Institucion in VARCHAR2,
                              p_TipoDeudor in VARCHAR2,
                              p_CodTipoCreditoInv in VARCHAR2,
                              p_TipoCredito in VARCHAR2,
                              p_Calificacion in VARCHAR2,
                              p_PorVencer IN NUMBER,
                              p_NoDevengaInt IN NUMBER,
                              p_Vencido IN NUMBER,
                              p_DemandaJudicial IN NUMBER,
                              p_CarteraCastigada IN NUMBER,
                              p_Total IN NUMBER,
                              p_DiasVencido IN NUMBER,
                              p_MayorPlazoVencidoInv in VARCHAR2,
                              p_SaldoTotalInv in NUMBER,
                              p_CodTipoDeudorInv in VARCHAR2,
                              p_NumeroDocumentoInv in VARCHAR2,
                              p_NombreSujetoInv in VARCHAR2,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Institucion in VARCHAR2,
                              p_CodigoTipoDeudorInv in VARCHAR2,
                              p_TipoDeudor in VARCHAR2,
                              p_CodigoTipoCreditoInv in VARCHAR2,
                              p_TipoCredito in VARCHAR2,
                              p_CodigoCausalVinculacionInv in varchar2,
                              p_CausalVinculacion in varchar2,
                              p_Calificacion in VARCHAR2,
                              p_CalificacionHomologada in varchar2,
                              p_TotalVencer IN NUMBER,
                              p_NoDevengaInt IN NUMBER,
                              p_TotalVencido IN NUMBER,
                              p_DemandaJudicial IN NUMBER,
                              p_CarteraCastigada IN NUMBER,
                              p_SaldoDeuda IN NUMBER,
                              p_AcuerdoConcordato in VARCHAR2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES(p_idConsulta in number,
                              p_TipoDeudor in VARCHAR2,
                              p_NombreTitular in VARCHAR2,
                              p_IdentificacionTitular in VARCHAR2,
                              p_NumeroOperacion in VARCHAR2,
                              p_Institucion in VARCHAR2,
                              p_DeudaTotal IN NUMBER,
                              p_CodigoInstitucionParam in NUMBER,
                              p_OperacionParam in VARCHAR2,
                              p_TipoDocumentoTitularParam in VARCHAR2,
                              p_NumeroDocumentoTitularParam in VARCHAR2,
                              p_FechaCorteParam in varchar2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES(p_idConsulta in number,
                              p_TipoDeudor in VARCHAR2,
                              p_FechaConcesion in VARCHAR2,
                              p_FechaEliminacion in VARCHAR2,
                              p_NumeroDocumento in VARCHAR2,
                              p_NombreSujeto in VARCHAR2,
                              p_Institucion in VARCHAR2,
                              p_NumeroOperacion in VARCHAR2,
                              p_ValorOperacion IN NUMBER,
                              p_FechaCancelacion in VARCHAR2,
                              p_FechaCorteInv in VARCHAR2,
                              p_Error OUT VARCHAR2);

     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS(p_idConsulta in number,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Institucion in VARCHAR2,
                              p_Vinculacion in VARCHAR2,
                              p_Causal in VARCHAR2,
                              p_Error OUT VARCHAR2);

     PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO(p_idConsulta in number,
                              p_NombreCliente in VARCHAR2,
                              p_Mes1 in VARCHAR2,
                              p_Mes2 in VARCHAR2,
                              p_Mes3 in VARCHAR2,
                              p_Mes4 in VARCHAR2,
                              p_Mes5 in VARCHAR2,
                              p_Mes6 in VARCHAR2,
                              p_Mes7 in VARCHAR2,
                              p_Mes8 in VARCHAR2,
                              p_Mes9 in VARCHAR2,
                              p_Mes10 in VARCHAR2,
                              p_Mes11 in VARCHAR2,
                              p_Mes12 in VARCHAR2,
                              p_ResaltadaInv in VARCHAR2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_Total in NUMBER,
                              p_Vencidos in NUMBER,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_SCORE_3_VG(p_idConsulta in number,
                              p_Score in NUMBER,
                              p_Porcentaje in NUMBER,
                              p_RiesgoInv in NUMBER,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_SCORE_3_VG(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_WSONUMEROTARJETASVIGENTES(p_idConsulta in number,
                              p_NumeroTarjetas IN NUMBER,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_WSONUMEROTARJETASVIGENTES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_NOM_INSTITUCION in VARCHAR2,
                              p_TIPO_DEUDOR in VARCHAR2,
                              p_VAL_X_VENCER in NUMBER,
                              p_VAL_VENCIDO in NUMBER,
                              p_VAL_NDI in VARCHAR2,
                              p_VAL_DEM_JUDICIAL in NUMBER,
                              p_VAL_CART_CASTIGADA in NUMBER,
                              p_NUM_DIAS_VENCIDO_ACTUALIZADO in NUMBER,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_NOM_INSTITUCION in VARCHAR2,
                              p_NOM_TIPO_CRED in VARCHAR2,
                              p_TIPO_DEUDOR in VARCHAR2,
                              p_COD_CALIFICACION_ORIGEN in VARCHAR2,
                              p_VAL_X_VENCER in NUMBER,
                              p_VAL_VENCIDO in NUMBER,
                              p_VAL_NDI in VARCHAR2,
                              p_VAL_DEM_JUDICIAL in NUMBER,
                              p_VAL_CART_CASTIGADA in NUMBER,
                              p_NUM_DIAS_VENCIDO_ACTUALIZADO in NUMBER,
                              p_Error OUT VARCHAR2);

   PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_DEUDA_HISTORICA(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_FechaCorteParam in VARCHAR2,
                              p_PorVencer in number,
                              p_NoDevengaInt IN NUMBER,
                              p_Vencido0a1 in number,
                              p_Vencido1a2 in number,
                              p_Vencido2a3 in number,
                              p_Vencido3a6 in number,
                              p_Vencido6a9 in number,
                              p_Vencido9a12 in number,
                              p_Vencido12a24 in number,
                              p_Vencido24 in number,
                              p_Vencido36 in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_SaldoDeuda in number,
                              p_tipoDeudaParam in VARCHAR2,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_DEUDA_HISTORICA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS(p_idConsulta in number,
                              p_Titulo in varchar2,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Vencido0a1 in number,
                              p_Vencido1a2 in number,
                              p_Vencido2a3 in number,
                              p_Vencido3a6 in number,
                              p_Vencido6a9 in number,
                              p_Vencido9a12 in number,
                              p_Vencido12a24 in number,
                              p_Vencido24 in number,
                              p_Vencido36 in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_Total in number,
                              p_Error OUT VARCHAR2);

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2);

  --================================================================
  --================================================================                    

    PROCEDURE P_PROCESAR_EQUI_CRED_RESUMEN_SOCIO(p_idConsulta in number,
                              p_Error OUT VARCHAR2
                              );

  --=========================================================
  --=========================================================
  PROCEDURE P_DATOS_PRODUCTO_V2(Pn_CodigoEmpresa  in number,
                                Pn_CodigoProducto in number,
                                Pn_CodigoSocio    in number,
                                Pn_TipoCredito    in number,--1=NORMAL, 2=NOVADO
                                C_DATOS_PRODUCTO  out ref_cursor,
                                Pv_Error          out varchar2);

  --=========================================================
  --=========================================================
                                
   PROCEDURE P_CONSULTA_DATOS_PLAZO ( Pn_MontoSolicitado in number,
                                       C_DATOS_PLAZO    out ref_cursor,
                                       Pv_Error          out varchar2);

  --=========================================================
  --=========================================================

  PROCEDURE P_CONSULTA_RANGOS_DATOS_MAXIMOS_CREDITO ( Pn_MontoSolicitado in number,
                                       C_DATOS_PLAZO    out ref_cursor,
                                       Pv_Error          out varchar2); 

  --=========================================================
  --=========================================================
                                      
  PROCEDURE P_CONSULTA_EQUIFAX_LINCRE (Pn_CodigoEmpresa   in number,
                                       Pn_CodigoSocio     in number, 
                                       Pn_MontoSolicitado in number,
                                       C_DATOS_EQUIFAX    out ref_cursor);
                                      
--=========================================================
--=========================================================

 PROCEDURE P_GUARDA_CRED_LINEA_TEMP(Pn_CodigoEmpresa          in number,
                                    Pv_cuenta                  in varchar2,
                                    Pn_CodigoProducto          in number,
                                    Pn_CodigoSocio             in number,
                                    Pn_MontoSolicitado         in number,
                                    Pn_PlazoNumCuotas          in number,
                                    Pv_ObsDestEcon             in varchar2,
                                    Pv_tipoAmortizacion        in varchar2,
                                    Pv_tipo_garantia           in varchar2,
                                    Pn_codigo_prod_garantia    in number,
                                    Pn_num_ref_garantia         in number,
                                    Pn_NumeroCredito           out number,
                                    PV_ID_DISPOSITIVO          in varchar2,
                                    PV_PLATAFORMA              in varchar2,
                                    Pv_mensaje                 out varchar2,
                                    pv_error                   out varchar2,
                                    PD_FECHA_PRIM_PAGO         IN DATE DEFAULT sysdate,
                                    Pn_NumeroCreditoAnterior1  in number default 0,
                                    Pn_NumeroCreditoAnterior2  in number default 0);
                                   
--=========================================================
--=========================================================
                                   
  PROCEDURE P_VERIFICA_REQUISITOS(Pn_CodigoEmpresa  in number,
                                  Pn_CodigoProducto in number,
                                  Pn_CodigoSocio    in number,
                                  Pn_TipoCredito    in number,--1=NORMAL, 2=NOVADO
                                  Pn_score          in number, 
                                  C_APROBACION_REQ  out ref_cursor,
                                  Pv_dictamen       out varchar2, --C=CUMPLE, N=NO CUMPLE
                                  Pv_mensaje        out varchar2, 
                                  PV_ERROR          out varchar2,
                                  pn_cant_solicita  in number default 0);
                                 
--=========================================================
--=========================================================
 
  PROCEDURE P_CONSULTA_RESUMEN_SOCIO (Pn_CodigoSocio     in number,
                                          C_DATOS_EQUIFAX    out ref_cursor,
                                          pv_error           out varchar2);
                                      
end PK_EQUIFAX_CREDITO;

--============================================================================;