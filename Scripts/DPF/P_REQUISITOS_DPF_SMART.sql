--======================================================================
  --======================================================================
  PROCEDURE P_REQUISITOS_DPF_SMART(pn_codigo_socio   in number,
                                   c_requisitos      out ref_cursor,
                                   pv_error          out Varchar2 )
  IS
   ld_mcli_fecnaci         date;
   ln_codigo_requisito     number:=0;
   ln_anios                number:=0;
   lv_cumple               varchar2(1);
   lv_codident               varchar2(1);
   lv_descripcion          varchar2(500);
   lv_mensaje              varchar2(1000);
   lv_mostrar_pantalla     varchar2(1);
  BEGIN
    begin
      delete from dpf_web_temp_cumple_req
      where codigo_socio=pn_codigo_socio;
    exception when others then
      pv_error:='Error al momento de eliminar los requisitos del socio...' || sqlerrm;
      return;
    end;  
  
    begin
      select mcli_fecnaci, codigo_identificacion
      into ld_mcli_fecnaci, lv_codident
      from socios
      where codigo_socio=pn_codigo_socio;
    exception when others then
      pv_error:='Error al momento de obtener la fecha de nacimiento del socio...' || sqlerrm;
      return;
    end;
    
   IF lv_codident ='R' THEN  
    ln_codigo_requisito:=1;
    lv_descripcion:='EDAD DEL SOCIO';
    lv_mostrar_pantalla:='S';
     lv_cumple:='S';
      lv_mensaje:='';
   ELSE 
    begin
      select F_CALCULA_EDAD_ANIOS(ld_mcli_fecnaci,trunc(sysdate))
      into ln_anios 
      from dual; 
    exception when others then
      pv_error:='Error al momento de obtener la edad del socio...' || sqlerrm;
      return;
    end;
    
   
    ln_codigo_requisito:=1;
    lv_descripcion:='EDAD DEL SOCIO';
    lv_mostrar_pantalla:='S';
    if ln_anios >= 18 then
      lv_cumple:='S';
      lv_mensaje:='';
    else
      lv_cumple:='N';
      lv_mensaje:='Estimado socio ud no cumple con la edad para realizar el DPF...';
    end if;
   
   END IF;
  
    begin
      insert 
      into dpf_web_temp_cumple_req
      values(pn_codigo_socio,--     NUMBER,
             ln_codigo_requisito,-- NUMBER,
             lv_descripcion,--      VARCHAR2(100),
             lv_cumple,--           VARCHAR2(1),
             lv_mensaje,--          VARCHAR2(3000),
             lv_mostrar_pantalla -- VARCHAR2(1)
             );
      commit;       
    exception when others then
      pv_error:='Error al momento de insertar el requisito...' || sqlerrm;
      return;
    end;
      
    OPEN c_requisitos FOR
      select * from dpf_web_temp_cumple_req
      where codigo_socio = pn_codigo_socio
      order by codigo_requisito;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Erro al momento de recupera la configuracion: ' || sqlerrm;
  END  P_REQUISITOS_DPF_SMART;