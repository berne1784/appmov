-- Agrear los siguiente procedimientos en PK_SERVICIOS_WEB_TC


-- Declaracion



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
		pn_codigo_socio   	  IN NUMBER,
   		pn_codigo_canal   	  IN NUMBER,
   		pv_ip_registro        IN VARCHAR2,
   		pv_imei			      IN VARCHAR2,
   		pv_sistema_op	      IN VARCHAR2,
   		pv_dispositivo	      IN VARCHAR2,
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
   		pn_codigo_socio   	  IN NUMBER,
   		pn_numero_solicitud   IN NUMBER,
   		pn_codigo_canal   	  IN NUMBER,
   		pv_ip_registro        IN VARCHAR2,
   		pv_imei			      IN VARCHAR2,
   		pv_sistema_op	      IN VARCHAR2,
   		pv_dispositivo	      IN VARCHAR2,
   		pv_observaciones      IN VARCHAR2,
   		pv_error              OUT VARCHAR2
   	);
   
   
   	


-- Cuerpo
   
   --===================================================================
   --===================================================================
   	PROCEDURE P_ConsultaSeguroPendiente_SEL (
   		pn_codigo_socio       IN NUMBER,
   		c_contrato        	  OUT ref_cursor,
   		pv_error              OUT VARCHAR2
   	) IS
   	
   		lv_registro 	 VARCHAR2(1)   := 'N';
	    ln_registro 	 NUMBER 	   := 0;
	    lv_nombres  	 VARCHAR2(132) := '';
  	    lv_cedula   	 VARCHAR2(13)  := '';
  	    lv_ciudad    	 VARCHAR2(13)  := '';
	    lv_descripcion   VARCHAR2(250) := 'Para seguir disfrutando de los beneficios de tu tarjeta de crédito, debes activar tu seguro de desgravamen.';
	    lv_contrato 	 CLOB          := '';
    BEGIN
	   
	    SELECT COUNT(*) into  ln_registro
		FROM COOPCREA.TC_SEGURO_DESGRAVAMEN sd 
		WHERE sd.Segd_Estado_Aceptacion = 'D'
		AND sd.segd_codigo_socio = pn_codigo_socio;
	
		IF ln_registro > 0 THEN
             lv_registro:= 'S';
		END IF;
	
	 	IF lv_registro = 'S' THEN
	 	
	 	 	-- Datos de socio 
	 	
	 		SELECT
	          MCLI_NUMERO_ID into lv_cedula
	          FROM COOPCREA.SOCIOS
		      WHERE CODIGO_SOCIO = pn_codigo_socio
		     AND CODIGO_EMPRESA = 1;
		    
		    BEGIN
		    SELECT CIUDAD INTO lv_ciudad
			FROM SUCURSALES s WHERE CODIGO_SUCURSAL  IN (
			SELECT CODIGO_SUCURSAL 
			FROM coopcrea.tc_solicitud_tc
			WHERE NUMERO_SOLICITUD = (SELECT SEGD_NUMERO_SOLICITUD
			FROM COOPCREA.TC_SEGURO_DESGRAVAMEN
			WHERE SEGD_CODIGO_SOCIO = pn_codigo_socio 
			AND SEGD_CODIGO_EMPRESA  = 1) 
			);
			EXCEPTION WHEN NO_DATA_FOUND THEN
		        lv_ciudad := 'Cuenca';      
		    END;
		    
		    
	        SELECT
	          MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES into lv_nombres
	          FROM COOPCREA.SOCIOS
		      WHERE CODIGO_SOCIO = pn_codigo_socio
		     AND CODIGO_EMPRESA = 1;
		    
		    -- Obtener contrato
			  SELECT CONTRATO INTO lv_contrato
			  FROM WEB_CONFIGURACION WHERE CODIGO = 25;
		      
		      SELECT REPLACE(lv_contrato, '&DIAS_CONTRATO&', to_char(current_date, 'dd')) INTO lv_contrato FROM DUAL;			    
			  SELECT REPLACE(lv_contrato, '&MES_CONTRATO&', to_char(current_date, 'Month','nls_date_language=spanish')) INTO lv_contrato FROM DUAL;
  		      SELECT REPLACE(lv_contrato, '&ANIO_CONTRATO&', to_char(current_date, 'YYYY')) INTO lv_contrato FROM DUAL;			 
		      SELECT REPLACE(lv_contrato, '&NOMBRE_SOCIO&', lv_nombres) INTO lv_contrato FROM DUAL;
		      SELECT REPLACE(lv_contrato, '&CEDULA&', lv_cedula) INTO lv_contrato FROM DUAL;
		      SELECT REPLACE(lv_contrato, '&CIUDAD&', lv_ciudad) INTO lv_contrato FROM DUAL;
		   	 
	 	
	 	END IF;
		open c_contrato FOR
		SELECT 
		lv_contrato CONTRATO, lv_descripcion DESCRIPCION , lv_registro REGISTRO
		FROM DUAL;
	    
	    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error ' || sqlerrm;
    END P_ConsultaSeguroPendiente_SEL;
   
   
   --===================================================================
   --===================================================================
   	PROCEDURE P_ActualizaSeguroDesgravamen_UPD (
		pn_codigo_socio   	  IN NUMBER,
   		pn_codigo_canal   	  IN NUMBER,
   		pv_ip_registro        IN VARCHAR2,
   		pv_imei			      IN VARCHAR2,
   		pv_sistema_op	      IN VARCHAR2,
   		pv_dispositivo	      IN VARCHAR2,
   		pv_observaciones      IN VARCHAR2,
   		pv_error              OUT VARCHAR2
   	) IS
   	
    BEGIN
	    
	    UPDATE COOPCREA.TC_SEGURO_DESGRAVAMEN  
	    SET
	    	Segd_Fecha_Aceptacion = SYSDATE ,
			Segd_Estado_Aceptacion = 'A',
			Segd_Ip_Registro =pv_ip_registro,
			Segd_Imei = pv_imei,
			Segd_Sistema_Operativo = pv_sistema_op,
			Segd_Dispositivo = pv_dispositivo,
			Segd_Observaciones = pv_observaciones,
			Segd_Codigo_Canal = pn_codigo_canal
		WHERE 
			Segd_Codigo_Socio = pn_codigo_socio AND 
			Segd_Codigo_Empresa = 1;
	    
	       exception
        when others then
            pv_error := '-PK_SERVICIOS_WEB_TC.P_ActualizaSeguroDesgravamen_UPD- Error: ' || sqlerrm;
            return;
    END P_ActualizaSeguroDesgravamen_UPD;
   
   --===================================================================
   --===================================================================
   	PROCEDURE P_ConsultaContratoSeguroDesgravamen_SEL (
   		pn_codigo_socio   IN NUMBER,
   		c_contrato        OUT ref_cursor,
   		pv_error          OUT VARCHAR2
   	)
   IS
   		ln_codigo_sucursal  NUMBER 	   := 1;
   		lv_registro 	 	VARCHAR2(1)   := 'S';
	    lv_nombres  	 	VARCHAR2(132) := '';
  	    lv_cedula   	 	VARCHAR2(13)  := '';
  	    lv_ciudad    		VARCHAR2(13)  := '';
	    lv_descripcion   	VARCHAR2(250) := 'Seguro de desgravamen.';
	    lv_contrato 	 	CLOB          := '';
    BEGIN
	    	
	        SELECT
	          MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES,  MCLI_NUMERO_ID, CODIGO_SUCURSAL
	          into lv_nombres, lv_cedula,ln_codigo_sucursal
	          FROM COOPCREA.SOCIOS
		      WHERE CODIGO_SOCIO = pn_codigo_socio
		     AND CODIGO_EMPRESA = 1;
		    
		    BEGIN 
		    SELECT CIUDAD INTO lv_ciudad
			FROM SUCURSALES s WHERE CODIGO_SUCURSAL = ln_codigo_sucursal;
			EXCEPTION WHEN NO_DATA_FOUND THEN
		        lv_ciudad := 'Cuenca';      
		    END;
		    
		    -- Obtener contrato
			  SELECT CONTRATO INTO lv_contrato
			  FROM WEB_CONFIGURACION WHERE CODIGO = 25;
		      
		      SELECT REPLACE(lv_contrato, '&DIAS_CONTRATO&', to_char(current_date, 'dd')) INTO lv_contrato FROM DUAL;			    
			  SELECT REPLACE(lv_contrato, '&MES_CONTRATO&', to_char(current_date, 'Month','nls_date_language=spanish')) INTO lv_contrato FROM DUAL;
  		      SELECT REPLACE(lv_contrato, '&ANIO_CONTRATO&', to_char(current_date, 'YYYY')) INTO lv_contrato FROM DUAL;			 
		      SELECT REPLACE(lv_contrato, '&NOMBRE_SOCIO&', lv_nombres) INTO lv_contrato FROM DUAL;
		      SELECT REPLACE(lv_contrato, '&CEDULA&', lv_cedula) INTO lv_contrato FROM DUAL;
		      SELECT REPLACE(lv_contrato, '&CIUDAD&', lv_ciudad) INTO lv_contrato FROM DUAL;
		   	 
	 	
		open c_contrato FOR
		SELECT 
		lv_contrato CONTRATO, lv_descripcion DESCRIPCION , lv_registro REGISTRO
		FROM DUAL;
	    
   exception
        when others then
            pv_error := '-PK_SERVICIOS_WEB_TC.P_ConsultaContratoSeguroDesgravamen_SEL - Error: ' || sqlerrm;
            return;
    END P_ConsultaContratoSeguroDesgravamen_SEL;
   
   
   --===================================================================
   --===================================================================
	PROCEDURE P_GuardarSeguroDegravamen_INS (
   		pn_codigo_socio   	  IN NUMBER,
   		pn_numero_solicitud   IN NUMBER,
   		pn_codigo_canal   	  IN NUMBER,
   		pv_ip_registro        IN VARCHAR2,
   		pv_imei			      IN VARCHAR2,
   		pv_sistema_op	      IN VARCHAR2,
   		pv_dispositivo	      IN VARCHAR2,
   		pv_observaciones      IN VARCHAR2,
   		pv_error              OUT VARCHAR2
   	) IS
   		
   		lv_estado  	VARCHAR2(3)  := '';
		ln_cupo    	NUMBER(16,2)  := 0;
   	
   	BEGIN 
	   	
	   	SELECT ESTADO_CRED , CUPO_APROBADO INTO lv_estado, ln_cupo
	   	FROM COOPCREA.TC_SOLICITUD_TC tst 
	  	WHERE NUMERO_SOLICITUD = pn_numero_solicitud;
	   	
	   	
	   	INSERT INTO COOPCREA.TC_SEGURO_DESGRAVAMEN (
	   		Segd_Codigo_Socio,
			Segd_Codigo_Empresa,
			Segd_Numero_Solicitud,
			Segd_Estado_Tarjeta,
			Segd_Cupo_Tarjeta,
			Segd_Codigo_Canal,
			Segd_Fecha_Hora,
			Segd_Fecha_Aceptacion,
			Segd_Estado_Aceptacion,
			Segd_Ip_Registro,
			Segd_Imei,
			Segd_Sistema_Operativo,
			Segd_Dispositivo,
			Segd_Observaciones
			) VALUES
			( 	pn_codigo_socio,
			  	1,
			  	pn_numero_solicitud,
			  	lv_estado,
			  	ln_cupo,
			  	pn_codigo_canal,
			  	sysdate,
			  	sysdate,
			  	'A',
			  	pv_ip_registro,
			  	pv_imei,
			  	pv_sistema_op,
			  	pv_dispositivo,
			  	pv_observaciones
			 );

   	
   	exception
        when others then
            pv_error := '-PK_SERVICIOS_WEB_TC.P_GuardarSeguroDegravamen_INS- Error : ' || sqlerrm;
            return;
    END P_GuardarSeguroDegravamen_INS;
