--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 11-OCTUBRE-2022
-- Descripcion: Ejecución de Procedimientos, actualizar favoritos en todos los pagos
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTOS -----*/

	    	   
	--===========================================================================
	--=========================================================================== 
  	PROCEDURE P_GUARDAR_PERZONALIZACION_SOCIO_CANAL (
				pn_codigo_socio         IN NUMBER,
	    		pn_codigo_empresa       IN NUMBER,
		        pn_codigo_canal         IN NUMBER, --1=MOVIL, 2=ATM, 3=WEB, 4=VENTANILLA
		        pv_nombre_favorito      IN VARCHAR2,
		        pv_descripcion          IN VARCHAR2,
		        pv_terminal				IN VARCHAR2,
		        cb_foto_socio 			IN CLOB,
		        pv_error                OUT VARCHAR2);

				--===================================================
    --===================================================
	PROCEDURE P_OBTENER_VERSION_APP(c_datos  OUT ref_cursor,
									Pv_error out varchar2);
								
	--===========================================================================
	--=========================================================================== 
  	PROCEDURE P_GUARDAR_VERSION_TIENDA_APP (
				pn_version_control      IN NUMBER,
	    		pv_version_ios		    IN VARCHAR2,
	    		pv_version_android      IN VARCHAR2,
		        pv_descripcion          IN VARCHAR2,
		        pv_actualizar   		IN VARCHAR2,
		        pv_mensaje       		IN VARCHAR2,
		        pv_error                OUT VARCHAR2);
	--===========================================================================
	--=========================================================================== 
  	PROCEDURE P_GUARDAR_VERSION_APP_SOCIO (
				pn_codigo_socio	        IN NUMBER,
				pn_codigo_empresa       IN NUMBER,
  				pn_codigo_tienda        IN NUMBER,
	    		pv_plataforma		    IN VARCHAR2,
	    		pv_dispositivo          IN VARCHAR2,
		        pv_error                OUT VARCHAR2);
		       
	--===========================================================================
	--===========================================================================
		       
	PROCEDURE P_OBTENER_VERSION_APP_SOCIO(
	 							pn_codigo_socio	    IN NUMBER,
	 							c_datos  			OUT ref_cursor,
								Pv_error 			out varchar2);

	--===========================================================================
	--===========================================================================


/*----- CUERPO DEL PROCEDIMIENTOS -----*/ 
	--===========================================================================
	--=========================================================================== 
  	PROCEDURE P_GUARDAR_PERZONALIZACION_SOCIO_CANAL (
				pn_codigo_socio         IN NUMBER,
	    		pn_codigo_empresa       IN NUMBER,
		        pn_codigo_canal         IN NUMBER, --1=MOVIL, 2=ATM, 3=WEB, 4=VENTANILLA
		        pv_nombre_favorito      IN VARCHAR2,
		        pv_descripcion          IN VARCHAR2,
		        pv_terminal				IN VARCHAR2,
		    	cb_foto_socio 			IN CLOB,
		        pv_error                OUT VARCHAR2)
	    	    
		IS
			ln_id_personzalizar          number:=0;
		BEGIN
			pv_error:= '';
			BEGIN 

				begin--obtenemos la secuencia de registros
             		SELECT SEQ_CONF_PERZONALIZACION_SOCIO.NEXTVAL SECUENCIA
             		into ln_id_personzalizar
		             FROM DUAL;
           		exception when others then
               		pv_error:='-PK_SERVICIOS_WEB2.P_GUARDAR_PERZONALIZACION_SOCIO_CANAL- Error al tratar de obtener la secuencia de la trama para guardar... ' || sqlerrm;
             		return;
		        end;
		       begin
		       -- Actualiza el estado de las configuraciones anteriores
		        UPDATE COOPCREA.CONF_PERZONALIZACION_SOCIO
				    SET ESTADO = 'D' 
			    WHERE CODIGO_SOCIO = pn_codigo_socio;
			   
			   -- Registra nueva personalizacion
 				 INSERT INTO COOPCREA.CONF_PERZONALIZACION_SOCIO
 					(CODIGO_PERZONALIZACION, 
					 	CODIGO_SOCIO,	
					 	CODIGO_EMPRESA,	
					 	CODIGO_CANAL, 
					 	FOTO_SOCIO, 
					 	FECHA_HORA,
					 	ESTADO,
					 	NOMBRE_FAVORITO, 
					 	DESCRIPCION,
					 	TERMINAL)
				 VALUES (
				 	ln_id_personzalizar,
				 	pn_codigo_socio,
 					pn_codigo_empresa,
 					pn_codigo_canal,
 					cb_foto_socio,
				 	sysdate,
				 	'A',
				 	pv_nombre_favorito,
				 	pv_descripcion,
				 	pv_terminal
 					);
				 exception when others then
	    	  	 PV_ERROR:='-PK_SERVICIOS_WEB2.P_GUARDAR_PERZONALIZACION_SOCIO_CANAL- Error al registrar personalizacion ' || SQLERRM;
				END;
			END;
	END P_GUARDAR_PERZONALIZACION_SOCIO_CANAL;
	    	

	--===========================================================================
	--=========================================================================== 

	PROCEDURE P_OBTENER_VERSION_APP(c_datos  OUT ref_cursor,
									Pv_error out varchar2)
	IS
	BEGIN
			     OPEN c_datos FOR 
           
					SELECT avt.VERSION_CONTROL, avt.ESTADO, avt.ACTUALIZAR, avt.CODIGO_VERSION_APP, avt.MENSAJE
					FROM COOPCREA.APP_VERSION_TIENDA avt
					WHERE avt.ESTADO = 'A'; 
			
		EXCEPTION WHEN OTHERS THEN 
	      pv_error:='-PK_SERVICIOS_WEB.P_OBTENER_VERSION_APP- Error al obtener la version de APP tiendas: ' || sqlerrm;
	    
	END P_OBTENER_VERSION_APP;


  	--===========================================================================
	--=========================================================================== 
  	 	PROCEDURE P_GUARDAR_VERSION_TIENDA_APP (
				pn_version_control       IN NUMBER,
	    		pv_version_ios		    IN VARCHAR2,
	    		pv_version_android      IN VARCHAR2,
		        pv_descripcion          IN VARCHAR2,
		        pv_actualizar   		IN VARCHAR2,
		        pv_mensaje       		IN VARCHAR2,
		        pv_error                OUT VARCHAR2)
		IS
			ln_id_version          number:=0;
		BEGIN
			pv_error:= '';
			BEGIN 

				begin--obtenemos la secuencia de registros
             		SELECT SEQ_APP_VERSION_TIENDA.NEXTVAL SECUENCIA
             		into ln_id_version
		             FROM DUAL;
           		exception when others then
               		pv_error:='-PK_SERVICIOS_WEB2.P_GUARDAR_VERSION_TIENDA_APP- Error al tratar de obtener la secuencia de la version tienda... ' || sqlerrm;
             		return;
		        end;
		       	
		        begin
		       -- desactiva versiones de tienda
			        UPDATE COOPCREA.APP_VERSION_TIENDA avt
					SET 
					avt.ESTADO  = 'D',
					avt.FECHA_HASTA  = SYSDATE 
					WHERE avt.ESTADO = 'A';
				
				-- registra nueva version de tienda 
				INSERT INTO COOPCREA.APP_VERSION_TIENDA (
					CODIGO_VERSION_APP,
					VERSION_CONTROL,
					VERSION_IOS,
					VERSION_ANDROID,
					DESCRIPCION,
					ESTADO,
					FECHA_HORA,
					FECHA_HASTA,
					ACTUALIZAR,
					MENSAJE)
					VALUES (
						ln_id_version,
						pn_version_control ,
						pv_version_ios,
						pv_version_android,
						pv_descripcion,
						'A',
						sysdate,
						TO_DATE('31-12-2999', 'dd-mm-yyyy'),
						pv_actualizar,
						pv_mensaje
					);
				 exception when others then
	    	  	 PV_ERROR:='-PK_SERVICIOS_WEB2.P_GUARDAR_VERSION_TIENDA_APP- Error al registrar version de tienda app ' || SQLERRM;
				END;
			END;
		END P_GUARDAR_VERSION_TIENDA_APP;
	
	
	
		--===========================================================================
	--=========================================================================== 
  	PROCEDURE P_GUARDAR_VERSION_APP_SOCIO (
				pn_codigo_socio	        IN NUMBER,
				pn_codigo_empresa       IN NUMBER,
  				pn_codigo_tienda        IN NUMBER,
	    		pv_plataforma		    IN VARCHAR2,
	    		pv_dispositivo          IN VARCHAR2,
		        pv_error                OUT VARCHAR2)
		        
        IS
			ln_id_version_socio          number:=0;
		BEGIN
			pv_error:= '';
			BEGIN 
			
				begin--obtenemos la secuencia de registros de versiones de app socio
             		SELECT SEQ_APP_VERSIONES_SOCIO.NEXTVAL SECUENCIA
             		into ln_id_version_socio
		             FROM DUAL;
           		exception when others then
               		pv_error:='-PK_SERVICIOS_WEB2.P_GUARDAR_VERSION_APP_SOCIO- Error al tratar de obtener la secuencia de la version tienda por socio... ' || sqlerrm;
             		return;
		        end;
		       
		          begin
		       -- desactiva versiones de tienda por socio 
			          UPDATE COOPCREA.APP_VERSIONES_SOCIO avs
						SET
						avs.ESTADO = 'D', avs.FECHA_HASTA = sysdate
						WHERE
						avs.ESTADO = 'A' AND
						avs.CODIGO_SOCIO = pn_codigo_socio;
					
				-- registro de actualizacin de appa socio	
					
					INSERT INTO COOPCREA.APP_VERSIONES_SOCIO (
						CODIGO_VERSION_APP_SOCIO,
						CODIGO_SOCIO,
						CODIGO_EMPRESA,
						CODIGO_VERSION_APP,
						PLATAFORMA,
						DISPOSITIVO,
						ESTADO,
						FECHA_HORA,
						FECHA_HASTA)
						VALUES (
							ln_id_version_socio ,
							pn_codigo_socio ,
							pn_codigo_empresa ,
							pn_codigo_tienda,
							pv_plataforma,
							pv_dispositivo,
							'A',
							sysdate,
							TO_DATE('31-12-2999', 'dd-mm-yyyy')
						);
		       exception when others then
	    	  	 PV_ERROR:='-PK_SERVICIOS_WEB2.P_GUARDAR_VERSION_APP_SOCIO- Error al registrar version de tienda app por socio ' || SQLERRM;
				END;
			END;
		        
	END P_GUARDAR_VERSION_APP_SOCIO;

	--===========================================================================
	--===========================================================================

		PROCEDURE P_OBTENER_VERSION_APP_SOCIO(
	 							pn_codigo_socio	    IN NUMBER,
	 							c_datos  			OUT ref_cursor,
								Pv_error 			out varchar2)
	IS
		BEGIN
			 OPEN c_datos FOR 
	            SELECT avt.VERSION_CONTROL, avt.FECHA_HORA 
				FROM COOPCREA.APP_VERSION_TIENDA avt 
				INNER JOIN COOPCREA.APP_VERSIONES_SOCIO avs ON
				avs.CODIGO_VERSION_APP  = avt.CODIGO_VERSION_APP 
				WHERE avt.estado = 'A'
				AND avs.CODIGO_SOCIO = pn_codigo_socio
				AND avs.ESTADO = 'A'
				ORDER BY avt.FECHA_HORA DESC;
		EXCEPTION WHEN OTHERS THEN 
	      pv_error:='-PK_SERVICIOS_WEB.P_OBTENER_VERSION_APP_SOCIO- Error al obtener version APP por Socio: ' || sqlerrm;
								
	END P_OBTENER_VERSION_APP_SOCIO;
