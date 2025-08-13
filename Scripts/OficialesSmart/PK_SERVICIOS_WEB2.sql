--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 21-NOVIEMBRE-2022
-- Descripcion: Ejecución de Procedimientos, actualizar favoritos en todos los pagos
----------


/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTOS -----*/


    --===========================================================================
	--=========================================================================== 
  	PROCEDURE P_GUARDA_ASESOR_SMART (
			    PN_CODIGO_USUARIO       IN NUMBER, 
                PV_PRODUCTO_COLOCADO    IN VARCHAR2,    
                PN_PRODUCTO_CODIGO      IN NUMBER, 
                PN_PRODUCTO_VALOR       IN NUMBER, 
                PV_OBSERVACIONES        IN VARCHAR2, 
                PV_TERMINAL             IN VARCHAR2,  
                PN_CODIGO_SOCIO         IN NUMBER, 
                PN_CODIGO_EMPRESA       IN NUMBER, 
                PN_CODIGO_CANAL         IN NUMBER,  --1=MOVIL, 2=ATM, 3=WEB, 4=VENTANILLA
                PN_PLAZO                IN NUMBER, 
                PN_TAZA_INTERES         IN NUMBER, 
                PN_CUENTA_VINCULADA     IN NUMBER,
                pv_error                OUT VARCHAR2);


                /*----- CUERPO DEL PROCEDIMIENTOS -----*/ 
	--===========================================================================
	--===========================================================================   	
    
    PROCEDURE P_GUARDA_ASESOR_SMART (
			    PN_CODIGO_USUARIO       IN NUMBER, 
                PV_PRODUCTO_COLOCADO    IN VARCHAR2,    
                PN_PRODUCTO_CODIGO      IN NUMBER, 
                PN_PRODUCTO_VALOR       IN NUMBER, 
                PV_OBSERVACIONES        IN VARCHAR2, 
                PV_TERMINAL             IN VARCHAR2,  
                PN_CODIGO_SOCIO         IN NUMBER, 
                PN_CODIGO_EMPRESA       IN NUMBER, 
                PN_CODIGO_CANAL         IN NUMBER,  --1=MOVIL, 2=ATM, 3=WEB, 4=VENTANILLA
                PN_PLAZO                IN NUMBER, 
                PN_TAZA_INTERES         IN NUMBER, 
                PN_CUENTA_VINCULADA     IN NUMBER,
                pv_error                OUT VARCHAR2)

    IS
			ln_id_codigo_asesor_smart          number:=0;
            ln_codigo_sucursal_usuario          number:=0;
            lv_codigo_cargo_usuario             varchar2(50):=null;

    BEGIN
			pv_error:= '';
			BEGIN

                begin --obtenemos la secuencia de registros
             		SELECT SEQ_APP_ASESOR_SMART.NEXTVAL SECUENCIA
             		into ln_id_codigo_asesor_smart 
		             FROM DUAL;
           		    exception when others then
               		    pv_error:='-PK_SERVICIOS_WEB2.P_GUARDA_ASESOR_SMART- Error al tratar de obtener la secuencia de la trama para guardar... ' || sqlerrm;
             		return;
		        end;

                 begin --obtenemos los valores de usuario
			        select sus.codigo_sucursal
			        	INTO ln_codigo_sucursal_usuario
			       		from COOPCREA.sifv_usuarios_sistema sus
			       		where sus.codigo_usuario = PN_CODIGO_USUARIO;
			       	exception when others then
               		    pv_error:='-PK_SERVICIOS_WEB2.P_GUARDA_ASESOR_SMART- Error al tratar de obtener la informacion del oficial Asesor' || sqlerrm;
             		return;
			    end;

                begin --obtenemos los valores de usuario
             		  SELECT sus.CODIGO_ROL  
                        into lv_codigo_cargo_usuario
                        from SIFV_USUARIOS_ROLES sus
                        where sus.codigo_usuario =  PN_CODIGO_USUARIO
                       	 AND sus.CODIGO_SUCURSAL = ln_codigo_sucursal_usuario;
                   exception when others then
               		    pv_error:='-PK_SERVICIOS_WEB2.P_GUARDA_ASESOR_SMART- Error al tratar de obtener la informacion del oficial Asesor' || sqlerrm;
             		return;
		        end;

                begin -- guarda la informacion del oficial asesor
                    INSERT INTO COOPCREA.APP_ASESOR_SMART (
                        CODIGO_ASESOR_SMART,
                        CODIGO_USUARIO,
                        CODIGO_SUCURSAL,
                        CARGO_USUARIO,
                        PRODUCTO_COLOCADO,
                        PRODUCTO_CODIGO,
                        PRODUCTO_VALOR,
                        FECHA_HORA,
                        OBSERVACIONES,
                        TERMINAL,
                        CODIGO_SOCIO,
                        CODIGO_EMPRESA,
                        CODIGO_CANAL,
                        PLAZO_DIAS_MESES,
                        TAZA_INTERES,
                        CUENTA_VINCULADA)
                        VALUES (
                            ln_id_codigo_asesor_smart ,
                            PN_CODIGO_USUARIO,
                            ln_codigo_sucursal_usuario,
                            lv_codigo_cargo_usuario,
                            PV_PRODUCTO_COLOCADO,
                            PN_PRODUCTO_CODIGO,
                            PN_PRODUCTO_VALOR,
                            sysdate,
                            PV_OBSERVACIONES,
                            PV_TERMINAL,
                            PN_CODIGO_SOCIO,
                            PN_CODIGO_EMPRESA,
                            PN_CODIGO_CANAL,
                            PN_PLAZO,
                            PN_TAZA_INTERES,
                            PN_CUENTA_VINCULADA);
                    exception when others then
	    	  	    PV_ERROR:='-PK_SERVICIOS_WEB2.P_GUARDA_ASESOR_SMART- Error al registrar ofical y producto ' || SQLERRM;
				end;
            END;
	END P_GUARDA_ASESOR_SMART;