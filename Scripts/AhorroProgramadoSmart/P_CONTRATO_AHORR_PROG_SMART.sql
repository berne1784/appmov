-- Declaracion

  PROCEDURE P_CONTRATO_AHORR_PROG_SMART(PN_CODIGO_SOCIO    IN NUMBER,
                                   PN_NUMERO_CUENTA        IN NUMBER,
                                   PN_APORTE_PERIODICO     IN NUMBER, 
                                   PV_APORTE_PERIODICO_LET IN VARCHAR2,
                                   PN_TASA_INTERES         IN NUMBER,
                                   PN_NUM_CUOTAS           IN NUMBER,
                                   PN_TOTAL_MESES          IN NUMBER,
                                   PV_DIAS                 IN VARCHAR2,
                                   C_CONTRATO              OUT ref_cursor,
                                   PV_ERROR                OUT VARCHAR2);  

-- Procedimiento
 
   PROCEDURE P_CONTRATO_AHORR_PROG_SMART(PN_CODIGO_SOCIO    IN NUMBER,
                                   PN_NUMERO_CUENTA        IN NUMBER,
                                   PN_APORTE_PERIODICO     IN NUMBER, 
                                   PV_APORTE_PERIODICO_LET IN VARCHAR2,
                                   PN_TASA_INTERES         IN NUMBER,
                                   PN_NUM_CUOTAS           IN NUMBER,
                                   PN_TOTAL_MESES          IN NUMBER,
                                   PV_DIAS                 IN VARCHAR2,
                                   C_CONTRATO              OUT ref_cursor,
                                   PV_ERROR                OUT VARCHAR2)
  IS
    LV_NOMBRE_SOCIO   VARCHAR2(200):= '';
    LV_EMAIL_SOCIO   VARCHAR2(200):= '';
    LV_CELULAR_SOCIO   VARCHAR2(10):= '';
    LV_ID             VARCHAR2(13):= '';
    LN_ANIO           NUMBER:=0;
    LV_MES            VARCHAR2(10):= '';
    LN_DIAS           NUMBER:=0;
    LD_CURRENT_DATE   DATE:= CURRENT_DATE;
    LV_CONTRATO       CLOB:= '';
  BEGIN
    SELECT CONTRATO INTO LV_CONTRATO
    FROM WEB_CONFIGURACION WHERE CODIGO = 23;
    
    SELECT CASE WHEN SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES 
    ELSE MCLI_RAZON_SOCIAL END NOMBRE, 
    MCLI_NUMERO_ID, EMAIL
    INTO LV_NOMBRE_SOCIO, LV_ID, LV_EMAIL_SOCIO
    FROM SOCIOS 
    WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO;
   
    SELECT NUMERO INTO LV_CELULAR_SOCIO from COOPCREA.SOCIOS_NUMEROS_CEL WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO AND num_reg = 1;
    
    select TO_CHAR(LD_CURRENT_DATE, 'DD') INTO LN_DIAS from dual;    
    select TO_CHAR(LD_CURRENT_DATE, 'YYYY') INTO LN_ANIO from dual;      
    select TO_CHAR(LD_CURRENT_DATE, 'Month', 'NLS_DATE_LANGUAGE = spanish') INTO LV_MES from dual;
    
    SELECT REPLACE(LV_CONTRATO, '&DIAS&', LN_DIAS) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '$MES$', LV_MES) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&ANIO&', TO_CHAR(LN_ANIO)) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&NOMBRE_SOCIO&', TO_CHAR(LV_NOMBRE_SOCIO)) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&CEDULA&', TO_CHAR(LV_ID)) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&TASA_INTERES&', TO_CHAR(PN_TASA_INTERES)) INTO LV_CONTRATO
    FROM DUAL;            
    
    SELECT REPLACE(LV_CONTRATO, '&NUMERO_CUENTA&', TO_CHAR(PN_NUMERO_CUENTA)) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&APORTE_PERIODICO&', TO_CHAR(PN_APORTE_PERIODICO)) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&NUMERO_CUOTAS&', TO_CHAR(PN_NUM_CUOTAS)) INTO LV_CONTRATO
    FROM DUAL;     
    
    SELECT REPLACE(LV_CONTRATO, '&NUMERO_MESES&', TO_CHAR(PN_TOTAL_MESES)) INTO LV_CONTRATO
    FROM DUAL; 
   
    SELECT REPLACE(LV_CONTRATO, '&EMAIL&', TO_CHAR(LV_EMAIL_SOCIO)) INTO LV_CONTRATO
    FROM DUAL; 
   
    SELECT REPLACE(LV_CONTRATO, '&CELULAR&', TO_CHAR(LV_CELULAR_SOCIO)) INTO LV_CONTRATO
    FROM DUAL;
   
    SELECT REPLACE(LV_CONTRATO, '&DIASDEPOSITO&', TO_CHAR(PV_DIAS)) INTO LV_CONTRATO
    FROM DUAL; 

    
    open c_contrato for
    select lv_contrato contrato
    from dual;
    
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:= 'ERROR GENERAL... ' || SQLERRM;
  END P_CONTRATO_AHORR_PROG_SMART;  