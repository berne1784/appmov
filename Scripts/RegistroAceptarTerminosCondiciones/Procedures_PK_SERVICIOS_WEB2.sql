--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-01-2023
-- Descripcion: Ejecución de Procedimientos, registo y obtencion de aceptacion terminos y condiciones
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTOS -----*/

	    	   
    --===========================================================================
	--===========================================================================

    PROCEDURE P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES (
        PV_CEDULA_SOCIO           IN VARCHAR2,
        PV_UUID_DISPOSITIVO       IN NVARCHAR2,
        PV_PLATAFORMA_DISPOSITIVO IN NVARCHAR2,
        PV_LATITUD                IN NVARCHAR2,
        PV_LONGITUD               IN NVARCHAR2,
        PV_IP_DISPOSITIVO         IN NVARCHAR2,
        PV_ESTADO                 IN NVARCHAR2,
        PN_CODIGO_CONTRATO        IN NUMBER,
        PV_OBSERVACIONES          IN NVARCHAR2,
        pv_error                  OUT VARCHAR2
    );

    --===========================================================================
	--===========================================================================

    PROCEDURE P_OBTENER_ACEPTACION_TERMINOS_CONDICIONES (
        PN_CODIGO_SOCIO IN NUMBER,
        C_DATOS  		OUT ref_cursor,
		Pv_error 		out varchar2
    );
      
    --===========================================================================
	--===========================================================================

    PROCEDURE P_CONTRATO_APP_WEB (
        pv_cedula         IN VARCHAR2,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

    --===============================================================
    --===============================================================



/*----- CUERPO DEL PROCEDIMIENTOS -----*/ 




    --===========================================================================
	--===========================================================================


    PROCEDURE P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES (
        PV_CEDULA_SOCIO           IN VARCHAR2,
        PV_UUID_DISPOSITIVO       IN NVARCHAR2,
        PV_PLATAFORMA_DISPOSITIVO IN NVARCHAR2,
        PV_LATITUD                IN NVARCHAR2,
        PV_LONGITUD               IN NVARCHAR2,
        PV_IP_DISPOSITIVO         IN NVARCHAR2,
        PV_ESTADO                 IN NVARCHAR2,
        PN_CODIGO_CONTRATO        IN NUMBER,
        PV_OBSERVACIONES          IN NVARCHAR2,
        pv_error                OUT VARCHAR2
    ) IS
            LN_CODIGO_SOCIO NUMBER;
        BEGIN
            BEGIN
                SELECT CODIGO_SOCIO INTO LN_CODIGO_SOCIO FROM COOPCREA.SOCIOS WHERE MCLI_NUMERO_ID = PV_CEDULA_SOCIO;
            exception when others then
               		pv_error:='-PK_SERVICIOS_WEB2.P_GUARDAR_VERSION_TIENDA_APP- Error al tratar de obtener la secuencia de la version tienda... ' || sqlerrm;
             		return;
		    END;
        UPDATE  COOPCREA.REGISTRO_TERMINOS_CONDICIONES RTC
        SET RTC.ESTADO = 'D', RTC.FECHA_HASTA = sysdate
        WHERE RTC.ESTADO = 'A' AND RTC.CODIGO_SOCIO = LN_CODIGO_SOCIO;
        
        INSERT INTO COOPCREA.REGISTRO_TERMINOS_CONDICIONES (
            FECHA_REGISTRO,
            CODIGO_SOCIO,
            UUID_DISPOSITIVO,
            PLATAFORMA_DISPOSITIVO,
            LATITUD,
            LONGITUD,
            IP_DISPOSITIVO,
            ESTADO,
            CODIGO_CONTRATO,
            OBSERVACIONES
        ) VALUES (sysdate,
                  LN_CODIGO_SOCIO,
                  PV_UUID_DISPOSITIVO,
                  PV_PLATAFORMA_DISPOSITIVO,
                  PV_LATITUD,
                  PV_LONGITUD,
                  PV_IP_DISPOSITIVO,
                  PV_ESTADO,
                  PN_CODIGO_CONTRATO,
                  PV_OBSERVACIONES);
        exception when others then
            pv_error:='-PK_SERVICIOS_WEB2.P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES- Error al guardar el registro de contrato APP. ' || sqlerrm;
        return;
    END P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES;


    --===========================================================================
	--===========================================================================


    PROCEDURE P_OBTENER_ACEPTACION_TERMINOS_CONDICIONES (
        PN_CODIGO_SOCIO IN NUMBER,
        C_DATOS  		OUT ref_cursor,
		Pv_error 		out varchar2
    )
    IS
        BEGIN
            OPEN C_DATOS for
                SELECT CODIGO_SOCIO, FECHA_REGISTRO
                FROM REGISTRO_TERMINOS_CONDICIONES
                    WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO
                      AND ESTADO = 'A';
        EXCEPTION WHEN OTHERS THEN
            pv_error:='-PK_SERVICIOS_WEB2.P_OBTENER_ACEPTACION_TERMINOS_CONDICIONES- Error al obtener aceptacion decontarto: ' || sqlerrm;
    END P_OBTENER_ACEPTACION_TERMINOS_CONDICIONES;
     
	 
    --===========================================================================
	--===========================================================================

        PROCEDURE P_CONTRATO_APP_WEB (
        pv_cedula         IN VARCHAR2,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ) IS
        lv_nombres       VARCHAR2(132) := '';
        ln_dias          NUMBER := 0;
        ln_anio          NUMBER := 0;
        lv_mes           VARCHAR2(10) := '';
        ld_current_date  DATE := current_date;
        lv_contrato      CLOB := '';
        lv_email         varchar2(100):= '';
        pn_codigo_socio  NUMBER := 0;
        ln_celular       VARCHAR2(20) := '';
    BEGIN
      SELECT
              contrato
          INTO lv_contrato
          FROM
              web_configuracion
          WHERE
              codigo = 18;
      SELECT
              to_char(ld_current_date, 'DD')
          INTO ln_dias
          FROM
              dual;
      SELECT
              replace(lv_contrato, '&DIA&', ln_dias)
          INTO lv_contrato
          FROM
              dual;

      SELECT
           RTRIM(to_char(ld_current_date, 'Month', 'NLS_DATE_LANGUAGE = spanish'))
        INTO lv_mes
        FROM
            dual;
      SELECT
            replace(lv_contrato, '&MES&', lv_mes)
        INTO lv_contrato
        FROM
            dual;

      SELECT
            to_char(ld_current_date, 'YYYY')
        INTO ln_anio
        FROM
            dual;
      SELECT
            replace(lv_contrato, '&ANIO&', to_char(ln_anio))
        INTO lv_contrato
        FROM
            dual;

      SELECT
          MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES,
          EMAIL,
          CODIGO_SOCIO
      INTO
          lv_nombres,
          lv_email,
          pn_codigo_socio
      FROM COOPCREA.SOCIOS
      WHERE MCLI_NUMERO_ID = pv_cedula;
      SELECT
            replace(lv_contrato, '&NOMBRESAPELLIDOS&', lv_nombres)
        INTO lv_contrato
        FROM
            dual;
      SELECT
            replace(lv_contrato, '&EMAIL&', lv_email)
        INTO lv_contrato
        FROM
            dual;

      SELECT
            replace(lv_contrato, '&CEDULA&', pv_cedula)
        INTO lv_contrato
        FROM
            dual;

      SELECT
          NUMERO
      INTO
          ln_celular
      FROM
          COOPCREA.SOCIOS_NUMEROS_CEL
      WHERE CODIGO_SOCIO = pn_codigo_socio;
      SELECT
            replace(lv_contrato, '&CELULAR&', ln_celular)
        INTO lv_contrato
        FROM
            dual;



      OPEN c_contrato
          FOR SELECT lv_contrato contrato
              FROM dual;

    EXCEPTION
          WHEN OTHERS THEN
              pv_error := 'ERROR GENERAL.. ' || sqlerrm;
      END P_CONTRATO_APP_WEB;

    --===================================================
    --===================================================
