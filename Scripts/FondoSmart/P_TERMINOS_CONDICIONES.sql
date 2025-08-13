PROCEDURE P_TERMINOS_CONDICIONES(pn_codigo_socio in number,
                                   pn_cuenta_socio in number,
                                   pn_plazo_meses  in number,
                                   pv_tasa_interes IN varchar2,
                                   c_contrato      out ref_cursor,
                                   pv_error        out varchar2)
  IS
    lv_contrato clob:='';
    lv_nombre_socio varchar2(100):='';
    lv_id_socio     varchar2(15):=0;
    LV_EMAIL_SOCIO   VARCHAR2(200):= '';
    LV_CELULAR_SOCIO   VARCHAR2(10):= '';
  BEGIN
	-- 18/04/2023 Actualiza contrato antes 12 ahora 21
    select contrato 
    into lv_contrato
    from web_configuracion
    where codigo=21 and estado = 'A';
    
    select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres, mcli_numero_id, EMAIL
    into lv_nombre_socio, lv_id_socio, LV_EMAIL_SOCIO
    from socios
    where codigo_socio = pn_codigo_socio;
    
   SELECT NUMERO INTO LV_CELULAR_SOCIO from COOPCREA.SOCIOS_NUMEROS_CEL WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO AND num_reg = 1;
    
    SELECT REPLACE(LV_CONTRATO, '&DIAS_CONTRATO&', to_char(current_date, 'dd')) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&MES_CONTRATO&', to_char(current_date, 'Month','nls_date_language=spanish')) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&ANIO_CONTRATO&', to_char(current_date, 'YYYY')) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&NOMBRE_SOCIO&', lv_nombre_socio) INTO LV_CONTRATO
    FROM DUAL;    
    
    SELECT REPLACE(LV_CONTRATO, '&ID_SOCIO&', lv_id_socio) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&PLAZO_MESES&', pn_plazo_meses) INTO LV_CONTRATO
    FROM DUAL;
    
    SELECT REPLACE(LV_CONTRATO, '&NUMERO_CUENTA_SOCIO&', pn_cuenta_socio) INTO LV_CONTRATO
    FROM DUAL;   
   
    SELECT REPLACE(LV_CONTRATO, '&TASA_INTERES&', pv_tasa_interes) INTO LV_CONTRATO
    FROM DUAL;     
    
    open c_contrato for
    select lv_contrato contrato
    from dual;
    
  exception when others then
    pv_error:= 'Error general. Terminos y Condiciones FondoSmart. ' || sqlerrm;
  END P_TERMINOS_CONDICIONES;