CREATE OR REPLACE PACKAGE COOPCREA.pk_servicios_web_tc AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 09-05-2022
    TYPE ref_cursor IS REF CURSOR;

  --===========================================================================
  --=========================================================================== 
    PROCEDURE p_consulta_parametro_sistema_por_canal (
        pn_codigo_empresa       IN NUMBER,
        pv_id_parametro_sistema IN VARCHAR2,
        pn_codigo_canal         IN NUMBER, --1=MOVIL, 2=ATM, 3=WEB, 4=VENTANILLA
        pn_codigo_producto      IN NUMBER,
        c_datos                 OUT ref_cursor,
        pv_error                OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================    

    PROCEDURE p_verifica_tc_socios (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_datos_socio (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_nombreplastico_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_direcciones_socio (
        pv_tipo_direccion IN VARCHAR2,
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_guardar_lugarentregatc (
        pn_codigo_empresa         IN NUMBER,
        pn_codigo_socio           IN NUMBER,
        pv_codigo_lugar           IN VARCHAR2,
        pv_calle_prin             IN VARCHAR2,
        pv_numero_casa            IN VARCHAR2,
        pv_calle_sec              IN VARCHAR2,
        pv_referencia             IN VARCHAR2,
        pv_codigo_lugar_direccion IN VARCHAR2,
        pn_numero_solicitud       IN NUMBER,
        pv_error                  OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_update_codigo_cliente_captec (
        pn_codigo_cliente IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pv_cedula         IN VARCHAR2,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_obtener_codigo_cliente_captec (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pv_cedula         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_obtener_agencias (
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_obtener_nombre_canal (
        pn_codigo_canal IN NUMBER,
        c_datos         OUT ref_cursor,
        pv_error        OUT VARCHAR2
    );

  ---SE AGREGA 12/07/2022: PARA SERVICIOS DE TC
  --===============================================================
  --===============================================================

    PROCEDURE p_datos_tarjeta_activa (
        pn_codigo_empresa    IN NUMBER,
        pv_id_numero_tarjeta IN VARCHAR2,
        c_datos              OUT ref_cursor,
        pv_error             OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_validar_socio (
        pn_codigo_empresa IN NUMBER,
        pv_cedula         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_valida_consulta_equifax (
        pv_cedula IN VARCHAR2,
        c_datos   OUT ref_cursor,
        pv_error  OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_contrato_tc (
        pv_codigo_lugar   IN VARCHAR2,
        pv_tipo_direccion IN VARCHAR2,
        pn_codigo_socio   IN NUMBER,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_datos_solicitud_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===============================================================
  --===============================================================
    PROCEDURE p_requisitos_solicitud_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_valida_solicitud_socio (
        pn_codigo_socio    IN NUMBER,
        pn_codigo_empresa  IN NUMBER,
        pn_tiene_solicitud OUT NUMBER
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_obtiene_fexpiracion_tc (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_id_tarjeta     IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_obtener_html (
        pn_codigo_doc IN NUMBER,
        c_contrato    OUT ref_cursor,
        pv_error      OUT VARCHAR2
    );

  --===============================================================
  --===============================================================
    PROCEDURE p_obtener_paises (
        c_datos  OUT ref_cursor,
        pv_error OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_obtener_movimientos_tc (
        pv_finicio      IN VARCHAR2,
        pv_ffinal       IN VARCHAR2,
        pn_codigo_socio IN NUMBER,
        c_datos         OUT ref_cursor,
        pv_error        OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_graba_calificacion_equifax (
        pn_codigo_empresa         IN NUMBER,
        pn_codigo_socio           IN NUMBER,
        pn_numero_solicitud       IN NUMBER,
        pv_resultado_evaluacion   IN VARCHAR2,
        pv_modelo                 IN VARCHAR2,
        pv_segmentacion           IN VARCHAR2,
        pv_ingresos               IN VARCHAR2,
        pv_resta_gasto_financiero IN VARCHAR2,
        pv_capacidad_pago         IN VARCHAR2,
        pv_modelo_tarjeta         IN VARCHAR2,
        pv_cupo_sugerido          IN VARCHAR2,
        pn_score_deudor           IN NUMBER,
        pv_codigoerror            OUT VARCHAR2
    );
    
  --===============================================================
  --===============================================================
    PROCEDURE p_datos_solicitud_negada (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
   
   
   --===================================================================
   --===================================================================
    PROCEDURE P_ConsultaSeguroPendiente_SEL (
        pn_codigo_socio   IN NUMBER,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
   --===================================================================
   --===================================================================
    PROCEDURE P_ActualizaSeguroDesgravamen_UPD (
        pn_codigo_socio       IN NUMBER,
        pn_codigo_canal       IN NUMBER,
        pv_ip_registro        IN VARCHAR2,
        pv_imei               IN VARCHAR2,
        pv_sistema_op         IN VARCHAR2,
        pv_dispositivo        IN VARCHAR2,
        pv_observaciones      IN VARCHAR2,
        pv_error              OUT VARCHAR2
    );
   
   --===================================================================
   --===================================================================
    PROCEDURE P_ConsultaContratoSeguroDesgravamen_SEL (
        pn_codigo_socio   IN NUMBER,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
   
   --===================================================================
   --===================================================================
        PROCEDURE P_GuardarSeguroDegravamen_INS (
        pn_codigo_socio       IN NUMBER,
        pn_numero_solicitud   IN NUMBER,
        pn_codigo_canal       IN NUMBER,
        pv_ip_registro        IN VARCHAR2,
        pv_imei               IN VARCHAR2,
        pv_sistema_op         IN VARCHAR2,
        pv_dispositivo        IN VARCHAR2,
        pv_observaciones      IN VARCHAR2,
        pv_error              OUT VARCHAR2
    );
   
  --===================================================================
  --===================================================================
    PROCEDURE p_graba_acta_tecnica_sol_tc (
        pn_codigo_empresa   IN NUMBER,
        pn_codigo_socio     IN NUMBER,
        pn_numero_solicitud IN NUMBER,
        pv_obs_general      IN VARCHAR2,
        pn_codigo_usuario   IN NUMBER,
        pn_cupo_aprobado    IN NUMBER,
        pv_codigoerror      OUT VARCHAR2
    );

  --===============================================================
  --===============================================================

    PROCEDURE p_obtener_agencias_ciudad (
        pn_codigo_empresa IN NUMBER,
        pn_codigo_ciudad IN NUMBER,
        pn_codigo_provincia IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
   
END pk_servicios_web_tc;