--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 14/08/2023
-- Descripcion: Ejecucionn de Procedimientos, consulta y registro de coemmercios
---------------------------------------

--Declaracion

   --===========================================================================
   -- REGISTRO ACEPTACION LEY DE PROTECCION DE DATOS
   --===========================================================================
    PROCEDURE P_GUARDAR_LEY_PROTECCION_DATOS_APPWEB (
        PN_CODIGO_SOCIO           IN NUMBER,
        PV_CANAL		          IN NVARCHAR2,
        pv_error                  OUT VARCHAR2
    );
 
   
   	--===========================================================================
   -- CONSULTA ACEPTACION LEY DE PROTECCION DE DATOS
	--===========================================================================
    PROCEDURE P_CONSENTIMIENTOS_DATOS_PERSONALES (
    	PV_IDENTIFICACION IN VARCHAR2,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

   
   -- Cuerpo
   
    --===========================================================================
   -- REGISTRO ACEPTACION LEY DE PROTECCION DE DATOS
  --===========================================================================
    PROCEDURE P_GUARDAR_LEY_PROTECCION_DATOS_APPWEB (
        PN_CODIGO_SOCIO           IN NUMBER,
        PV_CANAL		          IN NVARCHAR2,
        pv_error                  OUT VARCHAR2
    ) IS
    lv_nombres       	VARCHAR2(250) := '';
   	lv_identificacion   VARCHAR2(20) := '';
    ln_agencia       	VARCHAR2(5) := '';
    
    BEGIN
	    
	      SELECT
            MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES,
          	CODIGO_SUCURSAL,
          	MCLI_NUMERO_ID
	      INTO
	          lv_nombres,
	          ln_agencia,
	          lv_identificacion
	      FROM COOPCREA.SOCIOS
	      WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO 
	     AND CODIGO_EMPRESA = 1;
	    
	    
	    INSERT INTO coopcrea.TRATAMIENTO_DATOS_PERSONALES(
				IDENTIFICACION,
				NOMBRES,
				FECHA_REGISTRO,
				AGENCIA,
				CANAL,
				FDESDE) 
				values (
				lv_identificacion, 
				lv_nombres, 
				systimestamp, 
				ln_agencia, 
				PV_CANAL, 
				sysdate);

	   EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al guardar P_GUARDAR_LEY_PROTECCION_DATOS_APPWEB  ' || sqlerrm;
            RETURN;
  END P_GUARDAR_LEY_PROTECCION_DATOS_APPWEB;
 
 
  --===========================================================================
  -- CONSULTA ACEPTACION LEY DE PROTECCION DE DATOS
  --===========================================================================

   
    PROCEDURE P_CONSENTIMIENTOS_DATOS_PERSONALES (
    	PV_IDENTIFICACION IN VARCHAR2,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    )IS 
    	lv_registro 	 VARCHAR2(1)   := 'N';
    	ln_registro 	 NUMBER 	   := 0;
    	lv_nombres  	 VARCHAR2(132) := '';
    	lv_contrato 	 CLOB          := '';
    	lv_descripcion   VARCHAR2(250) := 'Consentimiento para el tratamiento de datos personales de la Cooperativa de Ahorro y Crédito CREA LTDA.';
    BEGIN
		 
	  SELECT COUNT(*) INTO ln_registro 
	  	from coopcrea.TRATAMIENTO_DATOS_PERSONALES
	  WHERE identificacion = PV_IDENTIFICACION; 
	  
	  IF ln_registro > 0 THEN
         lv_registro:='S';
      END IF;
     
      -- Datos de socio 
        SELECT
          MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES INTO lv_nombres
          FROM COOPCREA.SOCIOS
	      WHERE MCLI_NUMERO_ID  = PV_IDENTIFICACION
	     AND CODIGO_EMPRESA = 1;
	    
      -- Obtener contrato
	  SELECT CONTRATO INTO lv_contrato
	  FROM WEB_CONFIGURACION WHERE CODIGO = 24;
      
      -- Remplazar nombre
      SELECT REPLACE(lv_contrato, '&NOMBRE_SOCIO&', lv_nombres) INTO lv_contrato
   	  FROM DUAL;
   	 
   	  -- Remplazar cedula
   	  SELECT REPLACE(lv_contrato, '&CEDULA&', PV_IDENTIFICACION) INTO lv_contrato
   	  FROM DUAL;
   
	  open c_contrato FOR
	   SELECT lv_contrato CONTRATO, lv_descripcion DESCRIPCION , lv_registro REGISTRO
	  	FROM WEB_CONFIGURACION WHERE CODIGO = 24;
	  
    
       EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al guardar P_CONSENTIMIENTOS_DATOS_PERSONALES  ' || sqlerrm;
            RETURN;
  END P_CONSENTIMIENTOS_DATOS_PERSONALES;
 
 