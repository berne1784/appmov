--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-01-2023
-- Descripcion: Ejecución de Procedimientos, matriculacion de dispositivo
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTOS -----*/

	    	   

               
    --===================================================
    -- Registro de dispositivo
    --===================================================

     PROCEDURE P_REGISTRO_MATRICULACION(
        Pv_Usuario in varchar2,
        Pn_CodigoSocio in number,
        Pv_UuidDispositivo in nvarchar2,
        Pv_Estado in nvarchar2,
        Pv_Plataforma in nvarchar2,
        Pv_ModeloDispositivo in nvarchar2,
        Pv_IpDispositivo in nvarchar2,
        Pv_Latitud in nvarchar2,
        Pv_Longitud in nvarchar2,
        Pv_Observaciones in nvarchar2,
        pv_error OUT VARCHAR2);

    --===================================================
    -- Caducar registro de dispositivo
    --===================================================

      PROCEDURE P_CADUCAR_MATRICULACION(
        Pn_CodigoSocio in number,
        Pv_UuidDispositivo in nvarchar2,
        pv_error OUT VARCHAR2);






/*----- CUERPO DEL PROCEDIMIENTOS -----*/ 







    --===================================================
    -- Registro de dispositivo
    --===================================================


    PROCEDURE P_REGISTRO_MATRICULACION(
        Pv_Usuario in varchar2,
        Pn_CodigoSocio in number,
        Pv_UuidDispositivo in nvarchar2,
        Pv_Estado in nvarchar2,
        Pv_Plataforma in nvarchar2,
        Pv_ModeloDispositivo in nvarchar2,
        Pv_IpDispositivo in nvarchar2,
        Pv_Latitud in nvarchar2,
        Pv_Longitud in nvarchar2,
        Pv_Observaciones in nvarchar2,
        pv_error OUT VARCHAR2)
        IS
    BEGIN
        INSERT INTO COOPCREA.CONF_MATRICULACION_DISPOSITIVO (USUARIO,
                                                             FECHA_REGISTRO,
                                                             FECHA_HASTA,
                                                             CODIGO_SOCIO,
                                                             CODIGO_EMPRESA,
                                                             UUID_DISPOSITIVO,
                                                             ESTADO,
                                                             PLATAFORMA,
                                                             MODELO_DISPOSITIVO,
                                                             IP_DISPOSITIVO,
                                                             LATITUD,
                                                             LONGITUD,
                                                             OBSERVACIONES)
        VALUES (Pv_Usuario,
                sysdate,
                DEFAULT,
                Pn_CodigoSocio,
                DEFAULT,
                Pv_UuidDispositivo,
                Pv_Estado,
                Pv_Plataforma,
                Pv_ModeloDispositivo,
                Pv_IpDispositivo,
                Pv_Latitud,
                Pv_Longitud,
                Pv_Observaciones);
                
        exception when others then
            pv_error:='-PK_SERVICIOS_WEB2.P_REGISTRO_MATRICULACION- Error al guardar el registro de matriculacion APP. ' || sqlerrm;
        return;
    END P_REGISTRO_MATRICULACION;


    --===================================================
    -- Caducar registro de dispositivo
    --===================================================

    PROCEDURE P_CADUCAR_MATRICULACION(
    Pn_CodigoSocio in number,
    Pv_UuidDispositivo in nvarchar2,
    pv_error OUT VARCHAR2)
        IS
        BEGIN
            UPDATE COOPCREA.CONF_MATRICULACION_DISPOSITIVO
            SET ESTADO = 'D', FECHA_HASTA = SYSDATE
            WHERE CODIGO_SOCIO = Pn_CodigoSocio
              AND UUID_DISPOSITIVO = Pv_UuidDispositivo;
        exception when others then
            pv_error:='-PK_SERVICIOS_WEB2.P_CADUCAR_MATRICULACION- Error al caducar el registro de matriculacion APP. ' || sqlerrm;
        return;
    END P_CADUCAR_MATRICULACION;
    
