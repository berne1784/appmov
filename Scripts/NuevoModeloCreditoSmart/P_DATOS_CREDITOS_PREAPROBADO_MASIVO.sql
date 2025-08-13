
--===================================================
--===================================================

	PROCEDURE P_DATOS_CREDITOS_PREAPROBADO_MASIVO (
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    )

--===================================================
--===================================================

	PROCEDURE P_DATOS_CREDITOS_PREAPROBADO_MASIVO (
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
    BEGIN 

	      OPEN c_datos FOR 
			select codigo_socio, identificacion, codigo_agencia, AGENCIA_SOCIO, SOCIO
			from CRED_SMART_MASIVO
			 WHERE PROCESO_MASIVO IS NULL AND FECHA_MASIVO IS NULL;
      EXCEPTION
          WHEN OTHERS THEN
              pv_error := 'ERROR GENERAL.. PK_SERVICIOS_WEB2.P_DATOS_CREDITOS_PREAPROBADO_MASIVO ' || sqlerrm;
    END P_DATOS_CREDITOS_PREAPROBADO_MASIVO;
 