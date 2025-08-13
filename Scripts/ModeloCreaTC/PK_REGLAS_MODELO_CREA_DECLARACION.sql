CREATE OR REPLACE PACKAGE COOPCREA.pk_reglas_modelo_crea AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 31-05-2023
    TYPE ref_cursor IS REF CURSOR;

  --===========================================================================
  --===========================================================================
    PROCEDURE p_datos_socios_modelo_tc (
        pn_codigo_empresa   IN NUMBER,
        pn_codigo_socio     IN VARCHAR2,
        c_datos_socio       OUT ref_cursor,
        c_socio_vinculado   OUT ref_cursor,
        c_socio_sentenciado OUT ref_cursor,
        pv_error            OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================
    PROCEDURE p_verifica_polizas_disp_socio (
        pn_codigosocio     IN NUMBER,
        pv_dispone_polizas OUT VARCHAR2,
        pv_error           OUT VARCHAR2
    );
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_valida_prod_capta (
        pn_codigosocio     IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pv_tiene_producto  OUT VARCHAR2,
        pn_saldocuenta     OUT NUMBER,
        pv_error           OUT VARCHAR2
    );
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_guardar_auditoria_reglas_modelo (
        pn_codigo_socio         IN NUMBER,
        pn_codigo_empresa       IN NUMBER,
        pn_codigo_producto      IN NUMBER,
        pn_codigo_requisito     IN NUMBER,
        pv_parametros           IN VARCHAR2,--Parametros de entrada para validar la regla
        pv_descripcion_regla    IN VARCHAR2,
        pv_cumple_regla         IN VARCHAR2,
        pv_respuesta_regla      IN CLOB,
        pn_codigo_canal         IN NUMBER,
        pv_error                OUT VARCHAR2,
        pn_id_consulta          IN NUMBER,
        pv_identificacion_socio IN VARCHAR2 DEFAULT NULL,
        pv_codigo_referencia    IN VARCHAR2 DEFAULT NULL,
        pn_cumple_requisitos    IN NUMBER DEFAULT 0,
        pn_codigo_suc_usuario   IN NUMBER DEFAULT 0,
        pv_modulo               IN varchar DEFAULT NULL,
        pn_contador             IN NUMBER DEFAULT 0
    );
   
  --===========================================================================
  --===========================================================================   
    PROCEDURE p_valida_credito_tradicional_smart (
        pn_codigoempresa IN NUMBER,
        pn_codigosocio   IN NUMBER,
        c_datos_creditos OUT ref_cursor,
        pv_error         OUT VARCHAR2
    );
   
  --===========================================================================
  --===========================================================================   
    PROCEDURE p_verifica_mora_creditos_smart (
        pn_codigoempresa IN NUMBER,
        pn_codigosocio   IN NUMBER,
        pv_historial     OUT VARCHAR2,
        c_creditos       OUT ref_cursor,
        pv_error         OUT VARCHAR2,
        pn_ultimosmeses  IN NUMBER DEFAULT 60
    );

  --===========================================================================
  --===========================================================================                                                           
    PROCEDURE p_verifica_mora_creditos (
        pn_codigoempresa IN NUMBER,
        pn_codigosocio   IN NUMBER,
        pv_historial     OUT VARCHAR2,
        c_creditos       OUT ref_cursor,
        pv_error         OUT VARCHAR2,
        pn_ultimosmeses  IN NUMBER DEFAULT 60
    );  
                                                         
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_verifica_mora_tarjetas (
        pn_codigoempresa      IN NUMBER,
        pn_codigosocio        IN NUMBER,
        pn_dias_mora          OUT NUMBER,
        pn_dias_mora_promedio OUT NUMBER,
        pv_historial          OUT VARCHAR2,
        pv_error              OUT VARCHAR2,
        pn_ultimosmeses       IN NUMBER DEFAULT 60
    );   
   
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_verifica_sociedad_conyugal (
        pn_codigosocio           IN NUMBER,
        pn_codigo_socio_conyugue OUT NUMBER,
        pv_error                 OUT VARCHAR2
    );  
                                                         
  --===========================================================================
  --===========================================================================                                                            
    FUNCTION f_num_historico_cuotas_vencidas (
        pn_fecha_genera   IN DATE,
        pn_numero_credito IN NUMBER
    ) RETURN NUMBER;

  --===========================================================================
  --===========================================================================
    PROCEDURE p_datos_socios_modelo_credito (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        c_datos_socio     OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_datos_personas_modelo_credito (
        pn_codigo_empresa IN NUMBER,
        pv_identificacion IN VARCHAR2,
        c_datos_socio     OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
   
  --===========================================================================
  --===========================================================================
    PROCEDURE p_socios_bloqueado_producto (
        pn_codigo_empresa  IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pn_codigo_socio    IN VARCHAR2,
        pv_es_bloqueado    OUT VARCHAR2,
        pv_error           OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================
    PROCEDURE p_requisitos_producto_notificaciones (
        pn_codigo_empresa  IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pn_paso            IN NUMBER,
        pn_subproducto     IN NUMBER DEFAULT 0,
        c_requisitos       OUT ref_cursor,
        pv_error           OUT VARCHAR2
    );
    
  	--=========================================================
 	--=========================================================

    PROCEDURE p_valida_credito_tradicional (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pn_cuota_minima   IN NUMBER,
        pv_cumple         OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    );
                                         
	--=========================================================
 	--=========================================================
    PROCEDURE p_valida_garantias_socio (
        pn_codigo_socio IN NUMBER,
        pv_cumple       OUT VARCHAR2,
        pv_error        OUT VARCHAR2
    );

                                         
    --=========================================================
 	--=========================================================
    PROCEDURE p_valida_cartera_castigada (
        pn_id_consulta IN NUMBER,
        pv_cumple      OUT VARCHAR2,
        pv_error       OUT VARCHAR2
    );
      
    --===========================================================================
	--===========================================================================
    PROCEDURE p_creditos_smart_vigentes (
        pn_codigo_empresa    IN NUMBER,
        pn_codigo_socio      IN NUMBER,
        c_creditos_socio     OUT ref_cursor,
        pv_error             OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_guardar_respuesta_modelo_tc (
        pn_codigo_socio    IN NUMBER,
        pn_solicitud       IN NUMBER,
        pn_codigo_equifax  IN NUMBER,
        pn_cupo_asignado   IN NUMBER,
        pn_score           IN NUMBER,
        pn_codigo_usuario  IN NUMBER,
        pn_veredicto       IN NUMBER,
        pn_codigo_canal    IN NUMBER,
        pn_rating_code     IN NUMBER,
        pv_codigo_terminal IN VARCHAR2,
        pv_error           OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_obtiene_cupo_tc_conyuge (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_cupo           OUT NUMBER,
        pv_tiene_tarjeta  OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    );
     
    --===========================================================================
  	--===========================================================================
    PROCEDURE p_guardar_auditoria_procesos_modelo (
        pv_codigo_referencia    IN VARCHAR2,
        pn_codigo_socio         IN NUMBER DEFAULT 0,
        pv_identificacion_socio IN VARCHAR2 DEFAULT NULL,
        pn_codigo_producto      IN NUMBER,
        pv_trama_input          IN VARCHAR2,
        pv_trama_output         IN VARCHAR2,
        pn_total_score          IN NUMBER,
        pv_calificacion_score   IN VARCHAR2,
        pv_cumple_proceso       IN VARCHAR2,
        pv_es_socio             IN VARCHAR2,
        pv_nombre_proceso       IN VARCHAR2,
        pn_monto_total          IN NUMBER,
        pn_codigo_equifax       IN NUMBER,
        pv_mensaje_respuesta    IN VARCHAR2,
        pv_obervacion           IN VARCHAR2 DEFAULT NULL,
        pv_error                OUT VARCHAR2
    );
   
   --===========================================================================
   --===========================================================================    
    PROCEDURE p_verifica_dias_mora_credito (
        pn_numero_credito      IN NUMBER,
        pn_cuotas_credito      IN NUMBER,
        pn_dias_mora           IN NUMBER,
        pn_total_dias_mora     OUT NUMBER,
        pn_total_dias_promedio OUT NUMBER,
        pn_numero_cuota        OUT NUMBER,
        pv_error               OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_verifica_demandas_dinero (
        pv_identificacion IN VARCHAR2,
        pv_tiene_demanda  OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    );

    --===========================================================================
    --===========================================================================
    PROCEDURE p_creditos_vigentes_socio (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_total_creditos OUT NUMBER,
        pv_error          OUT VARCHAR2
    );
   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_verifica_capacidad_pago_socio (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_ingreso_total  IN NUMBER,
        pn_cuota_estimada IN NUMBER,
        pn_capacidad_pago OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    );
   

    --===========================================================================
    --===========================================================================
    PROCEDURE p_verifica_capacidad_pago_persona (
        pv_identificacion IN VARCHAR2,
        pn_ingreso_total  IN NUMBER,
        pn_cuota_estimada IN NUMBER,
        pn_capacidad_pago OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    );
   
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_parametros_credito_tradicional (
        pn_codigo_producto IN NUMBER,
        pn_tasa_credito    OUT NUMBER,
        c_plazos           OUT ref_cursor,
        pv_error           OUT VARCHAR2
    );
   
    --=========================================================
 	--=========================================================
    PROCEDURE p_valida_deuda_infocom (
        pn_id_consulta   IN NUMBER,
        pn_monto_maximo  IN NUMBER,
        pn_deuda_infocom OUT NUMBER,
        pv_cumple        OUT VARCHAR2,
        pv_error         OUT VARCHAR2
    );
    --=========================================================
 	--=========================================================
    PROCEDURE p_ver_listas_control (
        pn_codigo_socio IN NUMBER,
        pv_cedula       IN VARCHAR2,
        pv_nombres      IN VARCHAR2,
        pv_apellidos    IN VARCHAR2,
        pv_modulo       IN VARCHAR2,
        pv_mensaje      OUT VARCHAR2,
        pv_error        OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_creditos_menor_cuantia (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_creditos_socio  OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
   
    --===========================================================================
  	--===========================================================================    
    PROCEDURE p_generar_id_consulta (
        pn_id_consulta           OUT NUMBER,
        pv_error                 OUT VARCHAR2
    ); 
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_valida_capacidad_pago_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_cedula         IN VARCHAR2,
        pn_rci            OUT NUMBER,
        pv_error          OUT VARCHAR2
    );
   
    
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_cuentas_socio (
        pn_codigo_persona   IN NUMBER,
        pv_tipo_cuenta		IN VARCHAR2,
        pn_total            OUT NUMBER,
        pv_error            OUT VARCHAR2
    );
   
      
    --===========================================================================
    --===========================================================================
     PROCEDURE p_calcula_flujo_caja (
        pn_codigo_socio   IN NUMBER,
        pn_minimo		  IN NUMBER,
        pn_total          OUT NUMBER,
        pv_cumple         OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_patrimonio (
        pn_codigo_socio   IN NUMBER,
        pn_minimo		  IN NUMBER,
        pn_total          OUT NUMBER,
        pv_cumple         OUT VARCHAR2,
        pv_error          OUT VARCHAR2
    );
	
   	--===========================================================================
    --===========================================================================
   
     PROCEDURE p_calcula_patrimonio_inmuebles (
        pn_codigo_persona   IN NUMBER,
        pn_minimo		  	IN NUMBER,
        pn_total          	OUT NUMBER,
        pv_cumple         	OUT VARCHAR2,
        pv_error          	OUT VARCHAR2
    );

   	--===========================================================================
    --===========================================================================
    --***					  Modelo Credio Smart V3						**---
   	--===========================================================================
    --===========================================================================
  
   PROCEDURE p_datos_modelo_credito_smart (
        pn_codigo_persona   IN NUMBER,
        pv_identificacion   IN VARCHAR2,
        c_datos_socio       OUT ref_cursor,
        c_datos_equifax     OUT ref_cursor,
        pv_error            OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
   
     PROCEDURE p_dpf_vigente_socio (
        pn_codigo_persona   IN NUMBER,
        c_datos_dpf         OUT ref_cursor,
        pv_error            OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
   
     PROCEDURE p_certificados_vigente_socio (
        pn_codigo_persona   	  IN NUMBER,
        c_datos_certificado       OUT ref_cursor,
        pv_error                  OUT VARCHAR2
    );
   
   
   
   --===========================================================================
   --CRÉDITOS SMART SIN GARANTÍA: 
   --Políticas sobre datos personales y de apertura de cuenta
   --===========================================================================
   
    --===========================================================================
    --===========================================================================
     PROCEDURE p_documento_apertura (
        pn_codigo_persona   IN NUMBER,
        pv_cumple           OUT VARCHAR2,
        pv_error            OUT VARCHAR2
    );

    --===========================================================================
    --===========================================================================
    PROCEDURE p_historial_Equifax (
        pv_identificacion    IN VARCHAR2,
        pn_id_consulta       IN NUMBER,
        c_datos_score        OUT ref_cursor,
        c_datos_acreedor     OUT ref_cursor,
        pv_error             OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
     PROCEDURE p_score_equifax360 (
        pv_identificacion   IN VARCHAR2,
        pn_score            OUT NUMBER,
        pv_error            OUT VARCHAR2
    );
   
    --===========================================================================
	--===========================================================================
    PROCEDURE p_cartera_demanda_equifax360 (
        pv_identificacion   IN VARCHAR2,
        c_deudas_socio      OUT ref_cursor,
        pv_error            OUT VARCHAR2
    );
   
   --===========================================================================
   --===========================================================================
   
    PROCEDURE p_historial_pagos_crea (
        pn_codigo_persona   IN NUMBER,
        pn_ultimpos_meses   IN NUMBER,
        pn_min_operaciones  IN NUMBER,
        pn_min_cuotas       IN NUMBER,
        pv_cumple           OUT VARCHAR2,
        pv_error            OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_operaciones_credito_socio (
        pn_codigo_persona   IN NUMBER,
        pn_meses            IN NUMBER,
        c_creditos          OUT ref_cursor,
        pv_error            OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_calcula_ingresos_gastos_socio (
        pn_codigo_persona   IN NUMBER,
        pv_tipo_cuenta		IN VARCHAR2,
        pv_cuentas   		IN VARCHAR2,
        pn_total            OUT NUMBER,
        pv_error            OUT VARCHAR2
    );
   
   	--===========================================================================
    --===========================================================================
   
	PROCEDURE p_calcula_otros_ingresos_socio (
        pn_codigo_persona   IN NUMBER,
        pn_total            OUT NUMBER,
        pv_error            OUT VARCHAR2
    );
   
    --===========================================================================
    --===========================================================================
    PROCEDURE p_cuota_estimada_equifax360 (
        pv_identificacion    IN VARCHAR2,
        pn_id_consulta       IN NUMBER,
        pn_total            OUT NUMBER,
        pv_error             OUT VARCHAR2
    );
   
   --===========================================================================
   --===========================================================================
   
    PROCEDURE p_cuotas_creditos_vigentes (
        pn_codigo_persona   IN NUMBER,
        pn_min_cuotas       IN NUMBER,
        pv_cumple           OUT VARCHAR2,
        pv_error            OUT VARCHAR2
    );
   
   
END pk_reglas_modelo_crea;