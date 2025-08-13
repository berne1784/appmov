--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-OCTUBRE-2023
-- Descripcion: Ejecución de Procedimientos, consulta y registro de CUPOS
---------------------------------------

/*----------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*---------------------------------------------------------------------------------------------------------------------*/


/************************************************************************************/
/*------------------------- DECLARACION DEL PROCEDIMIENTOS -------------------------*/
/************************************************************************************/



    --===================================================
    -- Configuracion de cupos canales electronicos
    --===================================================
    PROCEDURE P_REGISTRO_CUPOS_CANALES_ELECTRONICOS(
        PN_CODIGO_SOCIO in NUMBER,
        PN_CUPO_INTERNAS in NUMBER,
        PN_CUPO_EXTERNAS in NUMBER,
        PN_NUMERO_CUENTA in NUMBER,
        PV_ERROR OUT VARCHAR2
    );

    --===================================================
    -- Creacion de cupos canales electronicos
    --===================================================
  PROCEDURE P_CREAR_CUPO_CANALES_ELECTRONICOS(
        PN_CODIGO_SOCIO in NUMBER,
        PN_CODIGO_SERVICIO in NUMBER,
        PN_NUMERO_CUENTA in NUMBER,
        PN_CUPO_MAXIMO in NUMBER,
        PV_ERROR OUT VARCHAR2);

    --===================================================
    -- Registro de configuracion de cupos
    --===================================================
    PROCEDURE P_REGISTRO_CONFIGURACION_CUPOS(
        PN_CODIGO_SOCIO in NUMBER,
        PV_ID_CANAL in VARCHAR2,
        PV_INFORMACION_DISPOSITIVO in VARCHAR2,
        PV_SISTEMA_OPERATIVO in VARCHAR2,
        PV_MODELO_DISPOSITIVO in VARCHAR2,
        PV_IP_DISPOSITIVO in VARCHAR2,
        PV_UUID_DISPOSITIVO in VARCHAR2,
        PN_MONTO_TRANSFERENCIA_INTERNA in NUMBER,
        PN_MONTO_TRANSFERENCIA_EXTERNA in NUMBER,
        PN_NUMERO_CUENTA IN NUMBER,
        PV_ERROR OUT VARCHAR2);

        
        

/*********************************************************************/
/*-------------------- CUERPO DEL PROCEDIMIENTOS --------------------*/
/*********************************************************************/



	--===================================================
    -- Configuracion de cupos canales electronicos
    -- Fecha Creacion: 22/09/2023
    --===================================================

    PROCEDURE P_REGISTRO_CUPOS_CANALES_ELECTRONICOS(
        PN_CODIGO_SOCIO in NUMBER,
        PN_CUPO_INTERNAS in NUMBER,
        PN_CUPO_EXTERNAS in NUMBER,
        PN_NUMERO_CUENTA in NUMBER,
        PV_ERROR OUT VARCHAR2)
        IS
    BEGIN
        -- TABLA DE CUPOS GLOVAL
        UPDATE COOPCREA.SOCIOS_SERVICIOS_CONTRATADOS
        SET CUPO_MAXIMO = PN_CUPO_INTERNAS
        WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO
          AND CODIGO_SERVICIO = 3; -- 3 TRANSFERENCIAS INTERNAS

        UPDATE COOPCREA.SOCIOS_SERVICIOS_CONTRATADOS
        SET CUPO_MAXIMO = PN_CUPO_EXTERNAS
        WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO
          AND CODIGO_SERVICIO = 4; -- 4 TRANSFERENCIAS EXTERNAS

        -- TABLA DE CUPOS POR CUENTA
        UPDATE COOPCREA.SOCIOS_DET_SERV_CONTRATADOS t
        SET t.CUPO_MAXIMO = PN_CUPO_INTERNAS, t.FECHA_ACTUALIZA = SYSDATE
        WHERE t.CODIGO_SERVICIO = 3 -- 3 TRANSFERENCIAS INTERNAS
          AND t.CODIGO_SOCIO = PN_CODIGO_SOCIO
          AND CUEN_NUMERO_CUENTA = PN_NUMERO_CUENTA;

        UPDATE COOPCREA.SOCIOS_DET_SERV_CONTRATADOS t
        SET t.CUPO_MAXIMO = PN_CUPO_EXTERNAS, t.FECHA_ACTUALIZA = SYSDATE
        WHERE t.CODIGO_SERVICIO = 4 -- 4 TRANSFERENCIAS EXTERNAS
          AND t.CODIGO_SOCIO = PN_CODIGO_SOCIO
          AND CUEN_NUMERO_CUENTA = PN_NUMERO_CUENTA;

    exception
        when others then
            pv_error :=
                        '-PK_SERVICIOS_WEB2.P_REGISTRO_CUPOS_CANALES_ELECTRONICOS- Error al actualizar nuevos cupos. ' ||
                        sqlerrm;
            return;
    END P_REGISTRO_CUPOS_CANALES_ELECTRONICOS;



    --===================================================
    -- Creacion de cupos canales electronicos
    -- Fecha Creacion: 22/09/2023
    --===================================================

    PROCEDURE P_CREAR_CUPO_CANALES_ELECTRONICOS(
        PN_CODIGO_SOCIO in NUMBER,
        PN_CODIGO_SERVICIO in NUMBER,
        PN_NUMERO_CUENTA in NUMBER,
        PN_CUPO_MAXIMO in NUMBER,
        PV_ERROR OUT VARCHAR2)
        IS
    BEGIN
        INSERT INTO COOPCREA.SOCIOS_DET_SERV_CONTRATADOS (CODIGO_SERVICIO,
                                                  CODIGO_SOCIO,
                                                  CODIGO_PRODUCTO,
                                                  CODIGO_MONEDA,
                                                  CUEN_NUMERO_CUENTA,
                                                  CUPO_MAXIMO,
                                                  FECHA_ACTUALIZA,
                                                  CODIGO_USUARIO,
                                                  CODIGO_EMPRESA,
                                                  CODIGO_ACT_FINANCIERA)
        VALUES (PN_CODIGO_SERVICIO,
            PN_CODIGO_SOCIO,
            1,
            1,
            PN_NUMERO_CUENTA,
            PN_CUPO_MAXIMO,
            SYSDATE,
            3, -- CODIGO DE PROCESOS AUTOMATICOS
            1,
            1);
    exception
        when others then
            pv_error :=
                        '-PK_SERVICIOS_WEB2.P_CREAR_CUPO_CANALES_ELECTRONICOS- Error al crear el nuevos cupos. ' ||
                        sqlerrm;
            return;
    END P_CREAR_CUPO_CANALES_ELECTRONICOS;


    --===================================================
    -- Registro de cupos canales electronicos
    -- Fecha Creacion: 22/09/2023
    --===================================================

    PROCEDURE P_REGISTRO_CONFIGURACION_CUPOS(
        PN_CODIGO_SOCIO in NUMBER,
        PV_ID_CANAL in VARCHAR2,
        PV_INFORMACION_DISPOSITIVO in VARCHAR2,
        PV_SISTEMA_OPERATIVO in VARCHAR2,
        PV_MODELO_DISPOSITIVO in VARCHAR2,
        PV_IP_DISPOSITIVO in VARCHAR2,
        PV_UUID_DISPOSITIVO in VARCHAR2,
        PN_MONTO_TRANSFERENCIA_INTERNA in NUMBER,
        PN_MONTO_TRANSFERENCIA_EXTERNA in NUMBER,
        PN_NUMERO_CUENTA IN NUMBER,
        PV_ERROR OUT VARCHAR2)
        IS
        LV_IDENTIFICACION 	 VARCHAR2(13)   := '';
        LV_NOMBRE       	VARCHAR2(250) := '';

    BEGIN
        SELECT MCLI_NUMERO_ID, MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES
        INTO LV_IDENTIFICACION, LV_NOMBRE
        FROM COOPCREA.SOCIOS
        WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO AND ROWNUM <= 1;


        INSERT INTO COOPCREA.AUDI_REGISTRO_CUPOS (ARC_IDENTIFICACION_SOCIO,
                                                ARC_CODIGO_SOCIO,
                                                ARC_CODIGO_EMPRESA,
                                                ARC_NOMBRE_SOCIO,
                                                ARC_FECHA_CONFIGURACION_CUPO,
                                                ARC_ID_CANAL,
                                                ARC_INFORMACION_DISPOSITIVO,
                                                ARC_SISTEMA_OPERATIVO,
                                                ARC_MODELO_DISPOSITIVO,
                                                ARC_IP_DISPOSITIVO,
                                                ARC_UUID_DISPOSITIVO,
                                                ARC_MONTO_TRANSFERENCIA_INTERNA,
                                                ARC_MONTO_TRANSFERENCIA_EXTERNA,
                                                ARC_NUMERO_CUENTA)
        VALUES (LV_IDENTIFICACION,
                PN_CODIGO_SOCIO,
                1,
                LV_NOMBRE,
                DEFAULT,
                PV_ID_CANAL,
                PV_INFORMACION_DISPOSITIVO,
                PV_SISTEMA_OPERATIVO,
                PV_MODELO_DISPOSITIVO,
                PV_IP_DISPOSITIVO,
                PV_UUID_DISPOSITIVO,
                PN_MONTO_TRANSFERENCIA_INTERNA,
                PN_MONTO_TRANSFERENCIA_EXTERNA,
                PN_NUMERO_CUENTA);
    exception
        when others then
            pv_error :=
                        '-PK_SERVICIOS_WEB2.P_REGISTRO_CONFIGURACION_CUPOS- Error al registrar la configuracion de nuevos cupos. ' ||
                        sqlerrm;
            return;
    END P_REGISTRO_CONFIGURACION_CUPOS;
