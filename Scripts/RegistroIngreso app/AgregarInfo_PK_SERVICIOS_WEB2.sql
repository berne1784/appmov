--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 07-FEBRERO-2023
-- Descripcion: Ejecución de Procedimientos, registro de intentos fallido
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTOS -----*/

	    	   
	--===========================================================================
	--=========================================================================== 

	PROCEDURE P_REGISTRO_LOGIN_APP (
        Pv_Usuario          in varchar2,
        Lv_Clave            in varchar2,
        Lv_Canal            in varchar2,
        Lv_Observaciones    in varchar2,
        Lv_Ip               in varchar2,
        Lv_latitud          in varchar2,
        Lv_longitud         in varchar2,
        Lv_InfoDispositivo  in varchar2,
        pv_error            OUT VARCHAR2
    );

	--===========================================================================
	--===========================================================================


/*----- CUERPO DEL PROCEDIMIENTOS -----*/ 

	--===========================================================================
	--=========================================================================== 

  	PROCEDURE P_REGISTRO_LOGIN_APP (
        Pv_Usuario          in varchar2,
        Lv_Clave            in varchar2,
        Lv_Canal            in varchar2,
        Lv_Observaciones    in varchar2,
        Lv_Ip               in varchar2,
        Lv_latitud          in varchar2,
        Lv_longitud         in varchar2,
        Lv_InfoDispositivo  in varchar2,
        pv_error            OUT VARCHAR2
    )
    IS
        ln_Codigo_Socio              number:=0;
        Lv_Usuario_Web               varchar2(30):=null;
        Lv_Numero_Id_w               varchar2(30):=null;
    BEGIN
        SELECT usuario_web,codigo_socio,mcli_numero_id
        into Lv_Usuario_Web, ln_Codigo_Socio, Lv_Numero_Id_w
        from socios_claves_web
        WHERE trim(usuario_web) = trim(Pv_Usuario);

        INSERT INTO
            COOPCREA.AUDI_REGISTRO_LOGIN_APP (NOMBRE_USUARIO,
                                             CODIGO_SOCIO,
                                             CODIGO_EMPRESA,
                                             CLAVE_INCORRECTA,
                                             FECHA_HORA,
                                             CANAL_LOGIN,
                                             OBSERVACIONES,
                                             IP_DISPOSITIVO,
                                             LATITUD,
                                             LONGITUD,
                                             INFO_DISPOSITIVO
                                             )
        VALUES (Pv_Usuario,
                ln_Codigo_Socio,
                DEFAULT,
                Lv_Clave,
                DEFAULT,
                Lv_Canal,
                Lv_Observaciones,
                Lv_Ip,
                Lv_latitud,
                Lv_longitud,
                Lv_InfoDispositivo);

        EXCEPTION WHEN OTHERS THEN pv_error := 'ERROR DE REGISTRO FALLIDO.. ' || sqlerrm;
        return;
    END P_REGISTRO_LOGIN_APP;
