
   --===================================================
   --===================================================
   

PROCEDURE P_GUARDA_ANALISIS_MASIVO_CREDITO_SMART (
                pn_codigo_socio             IN NUMBER,
                pv_cedula_socio             IN VARCHAR2,
                pn_codigo_empresa           IN NUMBER,
                pn_codigo_agencia           IN NUMBER,
                pv_nombre_agencia           IN VARCHAR2,
                pv_nombre_socio             IN VARCHAR2,
                pv_certificados_aportacion  IN VARCHAR2,
                pv_informacion_socio        IN VARCHAR2,
                pv_consulta_equifax         IN VARCHAR2,
                pv_score_equifax_tics       IN VARCHAR2,
                pv_segentacion_equifax_tics IN VARCHAR2,
                pv_informacion_contacto     IN VARCHAR2,
                pv_trabajo_actual           IN VARCHAR2,
                pv_analisis_modelo_socio    IN VARCHAR2,
                pv_datos_producto_socio     IN VARCHAR2,
                pv_monto_minimo             IN VARCHAR2,
                pv_monto_maximo             IN VARCHAR2,
                pv_plazo_meses_maximo       IN VARCHAR2,
                pv_tasa_interes             IN VARCHAR2,
                pv_capacidad_pago           IN VARCHAR2,
                pv_capacidad_endeudamiento  IN VARCHAR2,
                pv_es_aprobado              IN VARCHAR2,
                pv_mensaje_analisis         IN VARCHAR2,
                pv_veredicto_credito        IN VARCHAR2,
                pv_cumple_requisitos        IN VARCHAR2,
                pv_mensaje_nocumple         IN VARCHAR2,
                pv_data_veredictos          IN VARCHAR2,
                pv_error                    out varchar2);


   --===================================================
   --===================================================
   

PROCEDURE P_GUARDA_ANALISIS_MASIVO_CREDITO_SMART (
                pn_codigo_socio             IN NUMBER,
                pv_cedula_socio             IN VARCHAR2,
                pn_codigo_empresa           IN NUMBER,
                pn_codigo_agencia           IN NUMBER,
                pv_nombre_agencia           IN VARCHAR2,
                pv_nombre_socio             IN VARCHAR2,
                pv_certificados_aportacion  IN VARCHAR2,
                pv_informacion_socio        IN VARCHAR2,
                pv_consulta_equifax         IN VARCHAR2,
                pv_score_equifax_tics       IN VARCHAR2,
                pv_segentacion_equifax_tics IN VARCHAR2,
                pv_informacion_contacto     IN VARCHAR2,
                pv_trabajo_actual           IN VARCHAR2,
                pv_analisis_modelo_socio    IN VARCHAR2,
                pv_datos_producto_socio     IN VARCHAR2,
                pv_monto_minimo             IN VARCHAR2,
                pv_monto_maximo             IN VARCHAR2,
                pv_plazo_meses_maximo       IN VARCHAR2,
                pv_tasa_interes             IN VARCHAR2,
                pv_capacidad_pago           IN VARCHAR2,
                pv_capacidad_endeudamiento  IN VARCHAR2,
                pv_es_aprobado              IN VARCHAR2,
                pv_mensaje_analisis         IN VARCHAR2,
                pv_veredicto_credito        IN VARCHAR2,
                pv_cumple_requisitos        IN VARCHAR2,
                pv_mensaje_nocumple         IN VARCHAR2,
                pv_data_veredictos          IN VARCHAR2,
                pv_error                    out varchar2)
 IS
			ln_id_codigo_secuencia     number:=0;
 BEGIN
			pv_error:= '';
			BEGIN 
                begin--obtenemos la secuencia de registros
             		SELECT  SEQ_CRED_SMART_AUDITORIA_MASIVO_FLUJO.NEXTVAL SECUENCIA
             		into ln_id_codigo_secuencia
		             FROM DUAL;
           		    exception when others then
               		pv_error:='-PK_SERVICIOS_WEB2.P_GUARDA_ANALISIS_MASIVO_CREDITO_SMART- Error al tratar de obtener la secuencia de la trama para guardar... ' || sqlerrm;
             		return;
		        end;

            begin

                UPDATE COOPCREA.CRED_SMART_AUDITORIA_MASIVO_FLUJO
				      SET ESTADO = 'D' 
			       WHERE CODIGO_SOCIO = pn_codigo_socio;

                 INSERT INTO COOPCREA.CRED_SMART_AUDITORIA_MASIVO_FLUJO (
                    CODIGO_AUDITORIA_MASIVO_FLUJO,
                    CODIGO_SOCIO,
                    CEDULA_SOCIO,
                    CODIGO_EMPRESA,
                    FECHA_HORA,
                    ESTADO,
                    CODIGO_AGENCIA,
                    NOMBRE_AGENCIA,
                    NOMBRE_SOCIO,
                    CERTIFICADOS_APORTACION,
                    INFORMACION_SOCIO,
                    CONSULTA_EQUIFAX,
                    SCORE_EQUIFAX_TICS,
                    SEGENTACION_EQUIFAX_TICS,
                    INFORMACION_CONTACTO,
                    TRABAJO_ACTUAL,
                    ANALISIS_MODELO_SOCIO,
                    DATOS_PRODUCTO_SOCIO,
                    MONTO_MINIMO,
                    MONTO_MAXIMO,
                    PLAZO_MESES_MAXIMO,
                    TASA_INTERES,
                    CAPACIDAD_PAGO,
                    CAPACIDAD_ENDEUDAMIENTO,
                    ES_APROBADO,
                    MENSAJE_ANALISIS,
                    VEREDICTO_CREDITO,
                    CUMPLE_REQUISITOS,
                    MENSAJE_NOCUMPLE,
                    DATA_VEREDICTOS
                 ) VALUES (
                    ln_id_codigo_secuencia,
                    pn_codigo_socio,
                    pv_cedula_socio,
                    pn_codigo_empresa,
                    sysdate,
                    'A',
                    pn_codigo_agencia,
                    pv_nombre_agencia,
                    pv_nombre_socio,
                    pv_certificados_aportacion,
                    pv_informacion_socio,
                    pv_consulta_equifax,
                    pv_score_equifax_tics,
                    pv_segentacion_equifax_tics,
                    pv_informacion_contacto,
                    pv_trabajo_actual,
                    pv_analisis_modelo_socio,
                    pv_datos_producto_socio ,
                    pv_monto_minimo,
                    pv_monto_maximo,
                    pv_plazo_meses_maximo,
                    pv_tasa_interes,
                    pv_capacidad_pago,
                    pv_capacidad_endeudamiento,
                    pv_es_aprobado,
                    pv_mensaje_analisis,
                    pv_veredicto_credito,
                    pv_cumple_requisitos,
                    pv_mensaje_nocumple,
                    pv_data_veredictos   
                 );

                   UPDATE COOPCREA.CRED_SMART_MASIVO
				      SET PROCESO_MASIVO = ln_id_codigo_secuencia, FECHA_MASIVO = SYSDATE
			       WHERE CODIGO_SOCIO = pn_codigo_socio
			      	AND IDENTIFICACION = pv_cedula_socio;


            exception when others then
	    	  	  PV_ERROR:='-PK_SERVICIOS_WEB2.P_GUARDA_ANALISIS_MASIVO_CREDITO_SMART- Error al guardar... ' || sqlerrm;
				    END;
      END;
  END P_GUARDA_ANALISIS_MASIVO_CREDITO_SMART;  