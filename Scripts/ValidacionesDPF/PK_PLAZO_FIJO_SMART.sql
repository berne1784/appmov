-- Creado por Diego Lima
-- Fecha 01/11/2022
-- Validacion para menores de edad creacion de DPF

 -- Declaracion

  --======================================================================
  --======================================================================
  PROCEDURE P_verifica_edad_plazo_socio(Pn_Cuen_numero_Cuenta         in number,
                                        Pn_Codigo_producto           in number,    
                                        Pn_Diasplazo                  in number,
                                        Pn_dias                      out varchar2,
                                        Pv_cumple_edad	          out varchar2,
                                        pv_error                out Varchar2);   


-- Cuerpo

  --======================================================================
  --======================================================================
  PROCEDURE P_verifica_edad_plazo_socio (Pn_Cuen_numero_Cuenta         in number,
                                         Pn_Codigo_producto           in number,    
                                         Pn_Diasplazo                 in number,
                                         Pn_dias                      out varchar2,
                                         Pv_cumple_edad	           out varchar2,
                                         pv_error                     out Varchar2)
  IS 
  ld_fecha_nacimiento_socio DATE:=NULL;
  ld_fecha_venc_plazo DATE:=NULL;
  ld_fecha_mayor_edad_socio date:=null; 
  lv_fecha_mayor_edad_socio varchar2(20):=null;
  lv_tipo_cuenta varchar2(2):='';  
  ln_codigo_socio_menor_edad NUMBER:=0;
  ln_dias_plazo_permitido NUMBER := 0;
  
  BEGIN 
	 select ccs.TIPO_CUENTA, ccs.COD_MENOR_EDAD
	    INTO lv_tipo_cuenta, ln_codigo_socio_menor_edad 
		from COOPCREA.socios s
		inner join COOPCREA.CAPTA_CUENTAS_SOCIOS ccs ON
		ccs.codigo_socio = s.codigo_socio
		where ccs.CODIGO_ESTADO  = 1
		AND ccs.CUEN_NUMERO_CUENTA  = Pn_Cuen_numero_Cuenta 
    and ccs.codigo_producto =  Pn_Codigo_producto; 
	
	  IF lv_tipo_cuenta = 'ME' THEN 
	    SELECT mcli_fecnaci INTO ld_fecha_nacimiento_socio  FROM socios WHERE codigo_socio = ln_codigo_socio_menor_edad;
	   
	  	select ld_fecha_nacimiento_socio + interval '18' YEAR INTO ld_fecha_mayor_edad_socio from dual;
	  
	    SELECT Pn_Diasplazo + trunc(sysdate) INTO ld_fecha_venc_plazo  FROM dual;
	   
		  IF ld_fecha_venc_plazo >= ld_fecha_mayor_edad_socio THEN
			
		  	lv_fecha_mayor_edad_socio:= to_char(ld_fecha_mayor_edad_socio, 'DD/MM/YYYY');
		  
		      SELECT (TO_DATE(lv_fecha_mayor_edad_socio, 'DD/MM/YYYY') - trunc(SYSDATE))-1 into ln_dias_plazo_permitido from dual;
     		  
			  Pv_cumple_edad:= 'NO';
			  Pn_dias:= TO_CHAR(ln_dias_plazo_permitido);
			  pv_error := 'El plazo máximo en días es de: '||ln_dias_plazo_permitido;
		  RETURN;
		 
		 ELSE 
		    Pv_cumple_edad:= 'OK';
		 	Pn_dias:= TO_CHAR(ln_dias_plazo_permitido);
		 	pv_error :='';
            return;
		  END IF;
	  ELSE 
	   		Pv_cumple_edad:= 'OK';
		 	Pn_dias:= TO_CHAR(ln_dias_plazo_permitido);
		 	pv_error :='';
            return;
	  END IF;
	  EXCEPTION WHEN OTHERS THEN
	   Pv_cumple_edad:= 'NO';
	   Pv_Error:='Error al verificar cuenta menor de edad DPF... ' || sqlerrm;
	                    
  END P_verifica_edad_plazo_socio;

  