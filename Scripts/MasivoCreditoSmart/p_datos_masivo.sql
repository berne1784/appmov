-- Declaración

PROCEDURE p_datos_masivo (
    	pv_fecha 		   varchar2,
        c_datos_masivo       out ref_cursor,
        pv_error           OUT VARCHAR2
    );



-- Cuerpo


    PROCEDURE p_datos_masivo (
    	pv_fecha 		   varchar2,
        c_datos_masivo	   out ref_cursor,
        pv_error           OUT VARCHAR2
    )IS
        ln_total_equifax1 NUMBER := 0;
       	ln_total_equifax2 NUMBER := 0;
        ln_total_tabla    NUMBER := 0;
        ln_total_proces   NUMBER := 0;
       
   BEGIN
	   begin
	    SELECT count(*) INTO  ln_total_equifax1
	    FROM CRED_EQUIFAX_LINCRE cel 
		WHERE trunc(FECHA_CONSULTA) = TRUNC(sysdate-1)
		GROUP BY trunc(FECHA_CONSULTA);
	exception when others then
      ln_total_equifax1:=0;
    end;  
   
    begin
		SELECT count(*) INTO  ln_total_equifax2
		FROM CRED_EQUIFAX_LINCRE cel
		WHERE trunc(FECHA_CONSULTA) = TRUNC(sysdate)
		GROUP BY trunc(FECHA_CONSULTA);
	exception when others then
      ln_total_equifax2:=0;
    end; 
	
   begin
		select count(*) into ln_total_tabla
		from CRED_SMART_MASIVO_2024
		WHERE PROCESO_MASIVO IS NOT NULL
		AND FECHA_MASIVO IS NOT NULL;
	exception when others then
      ln_total_tabla:=0;
    end; 
	
   begin
		SELECT COUNT(*) INTO ln_total_proces
		FROM COOPCREA.CRED_SMART_MASIVO_2024 csm
		INNER JOIN COOPCREA.CRED_SMART_AUDITORIA_MASIVO_FLUJO csa
		ON csm.CODIGO_SOCIO = csa.CODIGO_SOCIO WHERE csa.ESTADO = 'A'
		AND csm.PROCESO_MASIVO IS NOT NULL AND csm.ESTADO = 'D'
		AND TRUNC(csm.FECHA_INGRESO) = TO_DATE(pv_fecha);
	exception when others then
      ln_total_proces:=0;
    end; 
	
		OPEN c_datos_masivo FOR SELECT 
		ln_total_equifax1 ln_total_equifax1,
		ln_total_equifax2 ln_total_equifax2,
		ln_total_tabla ln_total_tabla,
		ln_total_proces ln_total_proces
		FROM dual;
	   
	   EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error p_datos_masivo' || sqlerrm;
            
            RETURN;
    END p_datos_masivo;