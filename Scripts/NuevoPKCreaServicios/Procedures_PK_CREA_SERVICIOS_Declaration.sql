CREATE OR REPLACE PACKAGE COOPCREA.pk_crea_servicios IS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 13-01-2023
  -- Purpose : CONTIENE TODO LO REFERENTE A CREA VIRTUAL Y APP
  
    -- Public type declarations
    TYPE ref_cursor IS REF CURSOR;

  --===========================================================================
  --=========================================================================== 
    PROCEDURE p_estado_economico (
        pn_codigo_empresa     IN NUMBER,
        pn_codigo_socio       IN NUMBER,
        pn_cod_suc_pertenece  OUT NUMBER,
        pv_nom_suc_pertenece  OUT VARCHAR,
        pn_cod_age_pertenece  OUT NUMBER,
        pv_nom_age_pertenece  OUT VARCHAR,
        pv_numero_id          OUT VARCHAR,
        pv_cambia_sucursal    OUT VARCHAR,
        pv_mensaje_cambio_suc OUT VARCHAR,
        pv_nombre_socio       OUT VARCHAR,
        c_cuentas             OUT ref_cursor,
        c_creditos            OUT ref_cursor,
        c_inversiones         OUT ref_cursor,
        c_ahorro_movil        OUT ref_cursor,
        c_garantias           OUT ref_cursor,
        c_tarjetascredito     OUT ref_cursor,
        pv_mensajeria         OUT VARCHAR2
    );
                                   
  --===========================================================================
  --=========================================================================== 
    PROCEDURE p_cuentas_transa_web (
        pn_codigo_socio   NUMBER,
        pv_tipo           VARCHAR2, --T=TRANSF. R=RETIROS. O=Otros aplica para obtener las cuentas del menor de edad
        datos_prod_cursor OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
   
   
   --===========================================================================
   --===========================================================================
    PROCEDURE P_OBTENER_USUARIO_APLICACION(pv_usuario    IN varchar2,
                                          pv_rol         IN varchar2,
                                          --pv_cedula      IN varchar2,
                                          C_DATOS        out ref_cursor,
                                          pv_error       out varchar2);

END pk_crea_servicios;