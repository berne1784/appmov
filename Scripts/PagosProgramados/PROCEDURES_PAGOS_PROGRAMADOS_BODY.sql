CREATE OR REPLACE PACKAGE BODY MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO
AS

--===========================================================================
--Descripcion: Consulta categorias que se encuentran en el EXTREME MEDIATOR
--=========================================================================== 

    PROCEDURE p_consulta_categorias (
        c_datos  OUT ref_cursor,
        pv_error OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             *
                         FROM
                             mdt_pagoservicios.categorias_servicios_pagos
                         WHERE
                             estado = 'A'
                             and extreme_mediator = 1;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de CategorÃ­as de Extreme Mediator. ' || sqlerrm;
    END p_consulta_categorias;
   

 --===========================================================================
 -- Descripción: Lista los servicios al momento de seleccionar la categoria que se encuentren dentro del EXTREME MEDIATOR
   --===========================================================================    
    PROCEDURE p_consulta_servicios_pagos (
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,    --
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             lp.nombre,
                             lp.tipo_pago,
                             sc.descripcion,
                             lp.codigo_ref1,
                             lp.codigo_ref2,
                             lp.nombre_referencia,
                             lp.id_entidad,
                             lp.id||':'||lp.tipo_pago as id
                         FROM
                                  mdt_pagoservicios.lista_servicios_pagos lp
                             INNER JOIN coopcrea.sifv_ciudades sc ON lp.id_ciudad = sc.codigo_ciudad
                                                                     AND lp.id_pais = sc.codigo_pais
                                                                     AND lp.id_provincia = sc.codigo_provincia
                         WHERE
                                 lp.id_grupo = pv_grupo
                                 AND ID_ENTIDAD_MEDIATOR <> 0
                             AND lp.estado = 1
                         ORDER BY
                             sc.descripcion,
                             lp.nombre ASC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Pagos. ' || sqlerrm;
    END p_consulta_servicios_pagos;

  --===========================================================================
 -- Descripción: Grabar los contratos de pagos programados
  --=========================================================================== 
  
PROCEDURE P_GRABAR_CONTRATO(pn_codigo_socio IN NUMBER,
							pv_forma_pago			IN VARCHAR2,
							pv_cuenta_tarjeta_debito		IN VARCHAR2,
							pn_categoria			IN NUMBER,
							pn_servicio		 		IN NUMBER,
							pn_empresa				IN NUMBER,
							pv_referencia_pago		IN VARCHAR2,
							pv_descripcion			IN VARCHAR2,
							pd_finicio				IN DATE,
							pd_ffinal				IN DATE,
							pn_contrato_indefinido 	IN NUMBER,
							pv_estado				IN VARCHAR2,
							pv_email_notificador	IN VARCHAR2,
							pv_tipo_referencia		IN VARCHAR2,
							pn_id_canal				IN NUMBER,
							pn_cuenta_tarjeta		IN VARCHAR2,
							pv_nombre_servicio 		IN VARCHAR2,
							pv_id_servicio			IN VARCHAR2,
							PV_CEDULA_SOCIO         IN VARCHAR2,
        					PV_UUID_DISPOSITIVO  	IN NVARCHAR2,
        					PV_PLATAFORMA_DISPOSITIVO IN NVARCHAR2,
        					PV_LATITUD            	IN NVARCHAR2,
        					PV_LONGITUD        		IN NVARCHAR2,
        					PV_IP_DISPOSITIVO    	IN NVARCHAR2,
        					PV_ESTADOPP             	IN NVARCHAR2,
        					PN_CODIGO_CONTRATO      IN NUMBER,
        					PV_OBSERVACIONES      	IN NVARCHAR2,
                            pv_error 				OUT VARCHAR2)
										
IS
	
	LN_SECUENCIAL	number; 
	LN_SECUENCIA_TERMCONDI		NUMBER;
	lv_errorterminos	varchar2(100);

BEGIN

	BEGIN	
	SELECT mdt_pagoservicios.SEQ_PAGO_PROGRAMADO.nextval 
	INTO LN_SECUENCIAL 
	FROM DUAL;
	exception when no_data_found then
          LN_SECUENCIAL:=''; 
    end; 
   
   BEGIN
       
       coopcrea.PK_SERVICIOS_WEB2.P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES_APPWEB(
        PV_CEDULA_SOCIO,
        PV_UUID_DISPOSITIVO,
        PV_PLATAFORMA_DISPOSITIVO,
        PV_LATITUD,
        PV_LONGITUD,
        PV_IP_DISPOSITIVO,
        PV_ESTADO,
        PN_CODIGO_CONTRATO,
        PV_OBSERVACIONES,
        LN_SECUENCIA_TERMCONDI,
        lv_errorterminos);
        
        exception when others then
        pv_error:='Error al momento de guardar la terminos y condiciones' || sqlerrm;
        return;
      end;	

begin
insert into PP_CONTRATO_SOCIO 
               values (LN_SECUENCIAL,	--       NUMBER NOT NULL,
                       pn_codigo_socio,--        NUMBER NOT NULL,
                       pv_forma_pago,--     	 VARCHAR2(2),
                       pv_cuenta_tarjeta_debito,-- 		 VARCHAR2(20),
                       pn_categoria,--         	 NUMBER(1),
                       pn_servicio,--      		 NUMBER(1),
                       pn_empresa,--        	 NUMBER(1),
                       pv_tipo_referencia,--     VARCHAR2(50)
                       pv_referencia_pago,--     VARCHAR2(50),
                       pv_descripcion,--         VARCHAR2(50),
                       pd_finicio,--   			 DATE not null,
                       pd_ffinal,--				 DATE not null,                      
                       pn_contrato_indefinido,-- NUMBER(1),
                       pv_estado,--      		 VARCHAR2(1), --
                       pv_email_notificador,--   VARCHAR2(50),                       
                       pv_nombre_servicio,--   VARCHAR2(50),
                       pv_id_servicio,	--     VARCHAR2(50)
                       pn_id_canal,
                       pn_cuenta_tarjeta,
                       sysdate,
                       null
					   );
 exception when others then
        pv_error:='Error al momento de guardar la informacion del contrato(PP_CONTRATO_SOCIO )' || sqlerrm;
        return;
      end;					   		
		
		
begin
insert into PP_PAGOS_BATCH(CODIGO_SOCIO,CODIGO_REFERENCIA, ID_ENTIDAD,CUENTA_TARJETA_DEBITO, ESTADO,FFIN_CONTRATO, CODIGO_CONTRATO) 
               values (pn_codigo_socio,--        NUMBER NOT NULL,
                       pv_referencia_pago,--     VARCHAR2(50),
					   pn_empresa, --			 VARCHAR2(50),
					   pv_CUENTA_TARJETA_DEBITO,-- 		 VARCHAR2(20),
                       0,--         NUMBER(1),
                       pd_ffinal,--				 DATE not null,   
					LN_SECUENCIAL
					   );
 exception when others THEN 
        pv_error:='Error al momento de guardar la informacion del contrato(PP_PAGOS_BATCH )' || sqlerrm;
        return;
      end;			
     
begin
insert into MDT_PAGOSERVICIOS.PP_TERMINOS_CONDICIONES(CODIGO_CONTRATO, ID_REGISTRO) 
               		values (LN_SECUENCIAL, 
              				LN_SECUENCIA_TERMCONDI
              				);
 exception when others THEN 
        pv_error:='Error al momento de guardar la informacion del contrato(PP_TERMINOS_CONDICIONES )' || sqlerrm;
        return;
      end;					    
				
				

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error generar al Guardar la informacion del contrato(P_GRABAR_CONTRATO)' || sqlerrm;		
END P_GRABAR_CONTRATO;		

 --===================================================================================
 -- Descripción: Verificar clave en contrato
 --===================================================================================
PROCEDURE P_EXISTE_CONTRATO(pv_referencia	IN VARCHAR2,
							pv_codCategoria	IN VARCHAR2,
							pv_codServicio	IN VARCHAR2,
							pv_codEmpresa	IN VARCHAR2,
							pv_existe		OUT VARCHAR2,
							pv_error 		OUT VARCHAR2)
IS	

LV_EXISTE	number; 

BEGIN
	
SELECT count(*) INTO LV_EXISTE 
FROM MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO pcs 
WHERE REFERENCIA_PAGO = pv_referencia
AND ESTADO = 'A'
AND CODIGO_CATEGORIA  = pv_codCategoria
AND CODIGO_SERVICIO = pv_codServicio
AND CODIGO_EMPRESA  = pv_codEmpresa ; 

IF lv_existe > 0 THEN
pv_existe := 'SI';
ELSE
pv_existe := 'NO';
END IF;
	
EXCEPTION WHEN OTHERS THEN
    pv_error:='Error generar al Guardar la informacion del contrato(P_GRABAR_CONTRATO)' || sqlerrm;		
END P_EXISTE_CONTRATO;	

--===========================================================================
--Descripcion: Listar convenios programados por usuario
--=========================================================================== 
 
    PROCEDURE p_listar_convenios(pv_codigoSocio	IN VARCHAR2,
							        c_datos  OUT ref_cursor,
							        pv_error OUT VARCHAR2) 
							        
 IS
    BEGIN
        OPEN c_datos FOR         
        select pp.codigo_contrato,
		(select nombre_entidad from mdt_pagoservicios.mdt_srp_entidad
		where id_entidad = pp.codigo_empresa) empresa,
		(SELECT nombre FROM mdt_pagoservicios.categorias_servicios_pagos 
		WHERE codigo_servicio = pp.codigo_categoria) servicio, 
		pp.referencia_pago, pp.nombre_contribuyente,TO_CHAR(pp.finicio) finicio, 
		case WHEN trunc(pp.ffinal) = to_date('31/12/2999','dd/mm/yyyy') THEN 'INDEFINIDO' ELSE to_char(pp.FFINAL) END ffinal, 
		(select descripcion from mdt_pagoservicios.forma_pago 
		where id_formapago = pp.forma_pago) forma_pago, pp.CUENTA_TARJETA_REGISTRO  ,
		--(CASE WHEN (SELECT COD_MENOR_EDAD FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs WHERE CUEN_NUMERO_CUENTA = PP.CUENTA_TARJETA_DEBITO) IS NULL
		--			OR (SELECT COD_MENOR_EDAD FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs WHERE CUEN_NUMERO_CUENTA = PP.CUENTA_TARJETA_DEBITO) = 0
		--			THEN 'PRINCIPAL'
		--ELSE 'TUTOR' end)  relacion
		'PRINCIPAL' relacion
		from mdt_pagoservicios.pp_contrato_socio pp 
		where 
		pp.codigo_socio = pv_codigoSocio 
		AND pp.estado = 'A';

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de contratos programados. ' || sqlerrm;
    END p_listar_convenios;

 --===========================================================================
   --Descripcion: Cancelar un contrato programado
 --=========================================================================== 
   
PROCEDURE P_CANCELA_CONTRATO(pv_codigo_contrato	IN VARCHAR2,
							pv_error 		OUT VARCHAR2)
IS	

BEGIN 
	
UPDATE MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO
SET ESTADO = 'C', FECHA_SISTEMA_CANCELACION = SYSDATE 
WHERE CODIGO_CONTRATO = pv_codigo_contrato;

	
EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al actualizar el estado de contrato programado (P_CANCELA_CONTRATO)' || sqlerrm;		
END P_CANCELA_CONTRATO;	   

 --===========================================================================
--Descripcion: Listar historial de pagos dentro de un rango
 --=========================================================================== 
   
PROCEDURE P_HISTORIAL_PAGOS(pv_codigoSocio	IN VARCHAR2,
							pv_empresa 		IN VARCHAR2,
							pv_categoria	IN VARCHAR2,
							pv_servicio		IN VARCHAR2,
							pv_finicio		IN VARCHAR2,
							pv_ffinal		IN VARCHAR2,
							c_datos  		OUT ref_cursor,
							pv_error 		OUT VARCHAR2)
 IS
    BEGIN
	    IF pv_categoria = '-1' THEN
	    
	    OPEN c_datos FOR    
	        select to_char(trunc(php.fecha), 'yyyy/mm') fecha, 
			case WHEN count(php.codigo_contrato) > 0 THEN 'PAGADO' END ESTADO,
			pp.codigo_contrato, (select nombre_entidad from mdt_pagoservicios.mdt_srp_entidad
					where id_entidad = pp.codigo_empresa) empresa,
					(SELECT nombre FROM mdt_pagoservicios.categorias_servicios_pagos 
					WHERE codigo_categoria = pp.codigo_categoria) servicio, pp.referencia_pago, pp.nombre_contribuyente,php.fecha fechaPago, php.valor, 
					(select descripcion from mdt_pagoservicios.forma_pago 
					where id_formapago = pp.forma_pago) forma_pago, pp.CUENTA_TARJETA_REGISTRO, php.codigo_movimiento,
					--(CASE WHEN (SELECT COD_MENOR_EDAD FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs WHERE CUEN_NUMERO_CUENTA =PP.CUENTA_TARJETA_DEBITO) IS null 
					--OR (SELECT COD_MENOR_EDAD FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs WHERE CUEN_NUMERO_CUENTA = PP.CUENTA_TARJETA_DEBITO) = 0
					--THEN 'PRINCIPAL'
					--ELSE 'TUTOR' end) relacion
					'PRINCIPAL'  relacion
			 from mdt_pagoservicios.pp_contrato_socio pp 
			 left join mdt_pagoservicios.pp_historico_pagos php 
			 ON pp.codigo_contrato = php.codigo_contrato
			 where trunc(php.fecha) BETWEEN to_date(pv_finicio,'dd-mm-yyyy') 
			 AND to_date(pv_ffinal,'dd-mm-yyyy')
			 and php.estado = 'PAG'
			AND pp.codigo_socio = pv_codigoSocio
			group by trunc(php.fecha), pp.codigo_contrato, pp.codigo_empresa, pp.codigo_categoria, pp.referencia_pago, pp.nombre_contribuyente, 
		php.fecha, php.valor, pp.forma_pago ,pp.CUENTA_TARJETA_REGISTRO, php.codigo_movimiento, PP.CUENTA_TARJETA_DEBITO;	
	    ELSE	   
	        OPEN c_datos FOR   
	        select to_char(trunc(php.fecha), 'yyyy/mm') fecha, 
			case WHEN count(php.codigo_contrato) > 0 THEN 'PAGADO' END ESTADO,
			pp.codigo_contrato, (select nombre_entidad from mdt_pagoservicios.mdt_srp_entidad
					where id_entidad = pp.codigo_empresa) empresa,
					(SELECT nombre FROM mdt_pagoservicios.categorias_servicios_pagos 
					WHERE codigo_categoria = pp.codigo_categoria) servicio, pp.referencia_pago, pp.nombre_contribuyente,php.fecha fechaPago, php.valor, 
					(select descripcion from mdt_pagoservicios.forma_pago 
					where id_formapago = pp.forma_pago) forma_pago, pp.CUENTA_TARJETA_REGISTRO, php.codigo_movimiento,
					--(CASE WHEN (SELECT COD_MENOR_EDAD FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs WHERE CUEN_NUMERO_CUENTA = PP.CUENTA_TARJETA_DEBITO) IS NULL
					--OR (SELECT COD_MENOR_EDAD FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs WHERE CUEN_NUMERO_CUENTA = PP.CUENTA_TARJETA_DEBITO) = 0
					--THEN 'PRINCIPAL'
					--ELSE 'TUTOR' end) relacion
					'PRINCIPAL'  relacion
			 from mdt_pagoservicios.pp_contrato_socio pp 
			 left join mdt_pagoservicios.pp_historico_pagos php 
			 ON pp.codigo_contrato = php.codigo_contrato
			 where trunc(php.fecha) BETWEEN to_date(pv_finicio,'dd-mm-yyyy') 
			 AND to_date(pv_ffinal,'dd-mm-yyyy')
			 and php.estado = 'PAG'
			AND pp.codigo_socio = pv_codigoSocio
			AND pp.CODIGO_EMPRESA = pv_empresa
			AND pp.CODIGO_CATEGORIA = pv_categoria
			group by trunc(php.fecha), pp.codigo_contrato, pp.codigo_empresa, pp.codigo_categoria, pp.referencia_pago, pp.nombre_contribuyente, 
		php.fecha, php.valor, pp.forma_pago ,pp.CUENTA_TARJETA_REGISTRO, php.codigo_movimiento, PP.CUENTA_TARJETA_DEBITO;	
		 END IF;
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado del historial de pagos (P_HISTORIAL_PAGOS). ' || sqlerrm;
    END P_HISTORIAL_PAGOS;        
   
--===========================================================================
--Descripcion: Información de un pago programado
--=========================================================================== 
 
    PROCEDURE p_info_contrato(pv_codigo_contrato	IN VARCHAR2,							    
							        c_datos  OUT ref_cursor,
							        pv_error OUT VARCHAR2) 
							        
 IS
    BEGIN
        OPEN c_datos FOR         
        select pp.codigo_contrato,
		(select nombre_entidad from mdt_pagoservicios.mdt_srp_entidad
		where id_entidad = pp.codigo_empresa) empresa,
		(SELECT nombre FROM mdt_pagoservicios.categorias_servicios_pagos 
		WHERE codigo_categoria = pp.codigo_categoria) servicio, 
		pp.referencia_pago, pp.nombre_contribuyente,pp.finicio, pp.ffinal, 
		(select descripcion from mdt_pagoservicios.forma_pago 
		where id_formapago = pp.forma_pago) forma_pago, pp.CUENTA_TARJETA_REGISTRO
		from mdt_pagoservicios.pp_contrato_socio pp 
		where 
		pp.CODIGO_CONTRATO = pv_codigo_contrato;		

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener info del contrato programado (p_info_contrato). ' || sqlerrm;
    END p_info_contrato;   
   
 --===========================================================================
--Descripcion: Encera el estado = 0, para realizar el pago en el siguiente mes 
--=========================================================================== 
 
    PROCEDURE p_reset_estado_pago_batch (pn_codigo_pago    	IN NUMBER,
    									  pn_codigo_contrato	IN NUMBER,
							              pv_error OUT VARCHAR2)
    IS
    	ld_fecha_actual   DATE:=NULL;
    	ld_ultimo_dia_mes DATE:=NULL;
    	ln_update         NUMBER := 0;
    BEGIN
	    SELECT trunc(sysdate) INTO ld_fecha_actual FROM dual;
	    
	   	SELECT LAST_DAY(TRUNC(sysdate)) INTO ld_ultimo_dia_mes FROM dual;
	   
	    IF trunc(ld_fecha_actual) = trunc(ld_ultimo_dia_mes) THEN 
	    	UPDATE mdt_pagoservicios.pp_pagos_batch SET estado=0 
	    	WHERE codigo_contrato=pn_codigo_contrato
	    	AND id_pago=pn_codigo_pago
	        AND estado = 1;
	    	ln_update := SQL%rowcount;
	    END IF;
	   
	   	IF ln_update = 1 THEN
	   		pv_error := 'OK';
	    ELSE
	    	pv_error := 'NOT_FOUND';
	   	END IF;
    EXCEPTION
    WHEN OTHERS THEN
        pv_error := 'Error al actualizar el estado del Pago (p_resete_estado_pago_batch). ' || sqlerrm;					             
	END ; 
							             
 --===========================================================================
-- Descripcion: Contrato de Pagos Programados
 --=========================================================================== 

PROCEDURE p_contrato_pp (
        pv_categoria 					IN VARCHAR2,
        pv_servicio 					IN VARCHAR2,
        pv_referencia 				IN VARCHAR2,
        pv_cuentaTarjeta 			IN VARCHAR2,
        pv_id_forma_pago 		IN VARCHAR2,
        pv_fecha_fin 					IN VARCHAR2,
		pn_codigo_socio   		IN NUMBER,
		pn_canal   						IN NUMBER,
        c_contrato        				OUT ref_cursor,
        pv_error         					OUT VARCHAR2
    ) IS

        lv_nombre_socio  			VARCHAR2(200) := '';
        lv_id           	 					VARCHAR2(13) := '';
        ln_anio          					NUMBER := 0;
        lv_mes           					VARCHAR2(10) := '';
        ln_dias          					NUMBER := 0;
        lv_contrato      				CLOB := '';
		lv_parrafo         				VARCHAR2(250) := '';
		lv_forma_pago_desc    VARCHAR2(100) := '';
	    lv_forma_pago_desc2  VARCHAR2(100) := '';
		lv_tipo_pago         			VARCHAR2(50) := '';
		lv_correo         				VARCHAR2(50) := '';
	    LV_TIPO_PERSONA   	VARCHAR2(50) := 'PRINCIPAL';
	    lv_tipo_socio        			VARCHAR2(50) := '';
	    lv_existe_Menor    		VARCHAR2(30) := '';
	    lv_canal					 		VARCHAR2(15) := '';
	    lv_fechaFinal					VARCHAR2(15) := '';
	
		lv_ahorroTarjeta	VARCHAR2(100) := '';
		lv_numeroTarjeta	VARCHAR2(100) := '';
		lv_resahorroTarjeta	VARCHAR2(100) := '';
		
    BEGIN
        SELECT
            contrato
        INTO lv_contrato
        FROM
            coopcrea.web_configuracion 
        WHERE
            codigo = 20;

        SELECT
            CASE
                WHEN sing_tipopersona = 1 THEN
                    mcli_apellido_pat
                    || ' '
                    || mcli_apellido_mat
                    || ' '
                    || mcli_nombres
                ELSE
                    mcli_razon_social
            END nombre,
            mcli_numero_id,
			email
			,(SELECT tp.DESCRIPCION FROM COOPCREA.SOCIOS_TIPOS_PERSONAS tp WHERE tp.SING_TIPOPERSONA = s.SING_TIPOPERSONA)
        INTO
            lv_nombre_socio,
            lv_id,
			lv_correo
			,lv_tipo_socio
        FROM
            coopcrea.socios s
        WHERE
            codigo_socio = pn_codigo_socio;
           
           
    IF pv_fecha_fin = 'INDEFINIDO' THEN
    		lv_fechaFinal := '';
    ELSE
    	  lv_fechaFinal:= 'hasta el';        
   END IF;
  
      IF pn_canal = '5' THEN
    		lv_canal := 'CREA MOVIL';
    ELSE
    	  lv_canal:= 'CREA VIRTUAL';        
   END IF;

       --FORMA_PAGO 1 DEBITO CUENTA

        IF pv_id_forma_pago = '1' THEN	   
	           
	        lv_ahorroTarjeta := 'AHORRO VISTA';           
	  	           
	        lv_numeroTarjeta := 'NUMERO CUENTA';           
	       	           
	        lv_resahorroTarjeta := 'DEBITO DE LA CUENTA';            
	        	           
	        lv_forma_pago_desc := 'd&eacutebitos autom&aacuteticos de la cuenta de ahorro'; 
	       
	       lv_forma_pago_desc2 := 'd&eacutebitos autom&aacuteticos de la cuenta de ahorro'; 
	     
	        lv_tipo_pago := 'saldo';	           
	      
			SELECT    
			COUNT(1) INTO lv_existe_Menor
			FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs 
			WHERE COD_MENOR_EDAD = pn_codigo_socio AND CUEN_NUMERO_CUENTA = pv_cuentaTarjeta;
		
		IF lv_existe_Menor >0 THEN 
			LV_TIPO_PERSONA:= 'TUTOR';
			ELSE
			LV_TIPO_PERSONA:= 'PRINCIPAL';
		END IF;
	           
	    END IF;
		
		--FORMA PAGO 2 TARJETA CREDITO
		
		IF pv_id_forma_pago = '2' THEN			
			
            lv_forma_pago_desc := 'consumos a trav&eacutes de la tarjeta de cr&eacutedito';           
           
           lv_forma_pago_desc2 := 'cargo por consumos a trav&eacutes de la tarjeta de cr&eacutedito';           
          	           
	        lv_ahorroTarjeta := 'TARJETA DE CREDITO';
	           	           
	        lv_numeroTarjeta := '# TARJETA';	           
	           
	        lv_resahorroTarjeta := 'CONSUMO CARGA TARJETA';
          
	        lv_tipo_pago := 'cupo';
	       
        END IF;		
		

        SELECT
            to_char(sysdate, 'DD')
        INTO ln_dias
        FROM
            dual;

        SELECT
            to_char(sysdate, 'YYYY')
        INTO ln_anio
        FROM
            dual;

        SELECT
            to_char(sysdate, 'Month', 'NLS_DATE_LANGUAGE = spanish')
        INTO lv_mes
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&DIA_CONTRATO&', ln_dias)
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&MES_CONTRATO&', lv_mes)
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&ANIO_CONTRATO&', to_char(ln_anio))
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&NOMBRE_SOCIO&', to_char(lv_nombre_socio))
        INTO lv_contrato
        FROM
            dual;

        SELECT
            replace(lv_contrato, '&NUMERO_ID&', to_char(lv_id))
        INTO lv_contrato
        FROM
            dual;			
			
		SELECT
            replace(lv_contrato, '&FORMA_PAGO&', to_char(lv_forma_pago_desc))
        INTO lv_contrato
        FROM
            dual;
           
         SELECT
            replace(lv_contrato, '&FORMA_PAGO2&', to_char(lv_forma_pago_desc2))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&CATEGORIA_CONTRATO&', to_char(pv_categoria))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&SERVICIO_CONTRATO&', to_char(pv_servicio))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&REFERENCIA_CONTRATO&', to_char(pv_referencia))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&TIPO_PAGO&', to_char(lv_tipo_pago))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&CORREO_ELECTRONICO&', to_char(lv_correo))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&FECHA_FIN_CONTRATO&', to_char(pv_fecha_fin))
        INTO lv_contrato
        FROM
            dual;	
           
         SELECT
            replace(lv_contrato, '&AHORRO_TARJETA&', to_char(lv_ahorroTarjeta))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&NUMERO_TARJETA&', to_char(lv_numeroTarjeta))
        INTO lv_contrato
        FROM
            dual;
			
		SELECT
            replace(lv_contrato, '&RESP_AHORRO_TARJETA&', to_char(lv_resahorroTarjeta))
        INTO lv_contrato
        FROM
            dual;  
           
        SELECT
            replace(lv_contrato, '&NUMERO_CUENTA_TARJETA&', to_char(pv_cuentaTarjeta))
        INTO lv_contrato
        FROM
            dual;  
           
         SELECT
            replace(lv_contrato, '&TIPO_CUENTA&', to_char(LV_TIPO_PERSONA))
        INTO lv_contrato
        FROM
            dual;  
           
        SELECT
            replace(lv_contrato, '&TIPO_SOCIO&', to_char(lv_tipo_socio))
        INTO lv_contrato
        FROM
            dual; 
            
       SELECT
            replace(lv_contrato, '&TIPO_CANAL&', to_char(lv_canal))
        INTO lv_contrato
        FROM
            dual; 
           
           
          SELECT
            replace(lv_contrato, '&HASTA_EL&', to_char(lv_fechaFinal))
        INTO lv_contrato
        FROM
            dual;       

        OPEN c_contrato FOR SELECT
                               lv_contrato contrato
                           FROM
                               dual;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL.. ' || sqlerrm;
    END p_contrato_pp;
 --===========================================================================
 --=========================================================================== 
 

END PK_MDT_PAGOPROGRAMADO;