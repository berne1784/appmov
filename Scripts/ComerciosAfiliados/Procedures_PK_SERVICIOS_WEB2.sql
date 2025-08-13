--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-01-2023
-- Descripcion: Ejecución de Procedimientos, registo y obtencion de aceptacion terminos y condiciones
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTOS -----*/

	    	   
    --===================================================
    -- Obtener comercios Afiliados
    --===================================================
        
    PROCEDURE P_COMERCIOS_AFILIADOS(
        C_DATOS out ref_cursor,
        Pv_error out varchar2)


    --===================================================
    -- Registro de solicitud comercios Afiliados
    --===================================================

     PROCEDURE P_REGISTRO_SOLICITUD_AFILIACION_COMERCIO(
           PN_CODIGO_SOCIO           IN NUMBER,
           PV_NOMBRE_COMERCIO        IN NVARCHAR2,
           PV_NOMBRE_SOLICITANTE     IN NVARCHAR2,
           PV_CELULAR_SOLICITANTE    IN NVARCHAR2,
           PV_CIUDAD_SOLICITANTE     IN NVARCHAR2,
           PV_DIRECCION_COMERCIO     IN NVARCHAR2,
           PV_ERROR               OUT VARCHAR2
     );


/*----- CUERPO DEL PROCEDIMIENTOS -----*/ 




    --===================================================
    -- Obtener comercios Afiliados
    --===================================================
    
    PROCEDURE P_COMERCIOS_AFILIADOS(C_DATOS out ref_cursor,
                                    Pv_error out varchar2)
        IS
    BEGIN
        OPEN C_DATOS FOR
            SELECT CBS.CBS_NOMBRE,
                   CBI.BENEFICIOS,
                   CBS.CBS_CORREOS,
                   CBS.CBS_DIRECCION,
                   CBS.CBS_NUMERO,
                   CBS.CBS_TELEFONO,
                   CBI.CLAVE_INSTITUCION,
                   CBC.CODIGO_CAT,
                   CBI.CODIGO_INSTITUCION,
                   CBC.DESCRIPCION,
                   CBI.ID_CATEGORIA_SERV,
                   CBI.ID_CIUDAD,
                   CBI.ID_PROVINCIA,
                   CBI.IMAGEN_LOGO,
                   CBI.NOMBRE_ESTABLECIMIENTO,
                   CBI.NOMBRE_INSTITUCION,
                   CBI.NRO_COMERCIO,
                   CBS.NUMERO_SUCURSAL,
                   CBS.QR_COLOCADO,
                   CBI.REDES,
                   CBS.TIPO_SUC,
                   CBS.CBS_LATITUD,
                   CBS.CBS_LONGITUD,
                   CSC.DESCRIPCION,
                   CBI.ACT_PRINCIPAL,
                   CBI.DESC_ACTIVIDAD,
                   CBS.CBS_CODIGO,
                   CBS.NUMERO_SUCURSAL
            FROM COOPCREA.CAPTA_BILLELECT_INSTITUCION CBI
                     INNER JOIN COOPCREA.CAPTA_BILLELECT_SUCURSAL CBS
                                ON CBI.CODIGO_INSTITUCION = CBS.CODIGO_INSTITUCION
                     INNER JOIN COOPCREA.CAPTA_BILLELECT_CATEGORIA CBC
                                ON CBC.CODIGO_CAT = CBI.ID_CATEGORIA_SERV
                     INNER JOIN COOPCREA.SIFV_CIUDADES CSC
                                ON CSC.CODIGO_CIUDAD = ID_CIUDAD AND CSC.CODIGO_PROVINCIA = CBI.ID_PROVINCIA AND
                                   CSC.CODIGO_PAIS = 1 AND CBI.IMAGEN_LOGO IS NOT NULL AND CBI.ESTADO = 'A';
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := '-PK_SERVICIOS_WEB.P_OBTIENE_ULT_ACCESO_PIN- Error al obtener el ultimo acceso PIN: ' ||
                        sqlerrm;
            return;
    END P_COMERCIOS_AFILIADOS;



     --===================================================
    -- Registro de solicitud comercios Afiliados
    --===================================================

    PROCEDURE P_REGISTRO_SOLICITUD_AFILIACION_COMERCIO(
           PN_CODIGO_SOCIO           IN NUMBER,
           PV_NOMBRE_COMERCIO        IN NVARCHAR2,
           PV_NOMBRE_SOLICITANTE     IN NVARCHAR2,
           PV_CELULAR_SOLICITANTE    IN NVARCHAR2,
           PV_CIUDAD_SOLICITANTE     IN NVARCHAR2,
           PV_DIRECCION_COMERCIO     IN NVARCHAR2,
           PV_ERROR               OUT VARCHAR2
    ) IS
        BEGIN
            INSERT INTO COOPCREA.CAPTA_BILLELECT_SOLICITUD_COMERCIOS(FECHA_REGISTRO,
                                                                     CODIGO_SOCIO,
                                                                     CODIGO_EMPRESA,
                                                                     NOMBRE_COMERCIO,
                                                                     NOMBRE_SOLICITANTE,
                                                                     CELULAR_SOLICITANTE,
                                                                     CIUDAD_SOLICITANTE,
                                                                     DIRECCION_COMERCIO)
            VALUES (DEFAULT,
                    PN_CODIGO_SOCIO,
                    DEFAULT,
                    PV_NOMBRE_COMERCIO,
                    PV_NOMBRE_SOLICITANTE,
                    PV_CELULAR_SOLICITANTE,
                    PV_CIUDAD_SOLICITANTE,
                    PV_DIRECCION_COMERCIO);
    EXCEPTION
        WHEN OTHERS THEN
            PV_ERROR :=
                '-PK_SERVICIOS_WEB2.P_REGISTRO_SOLICITUD_AFILIACION_COMERCIO- Error al guardar el registro de solicitud afiliacion APP. ' ||
                sqlerrm;
            RETURN;
    END P_REGISTRO_SOLICITUD_AFILIACION_COMERCIO;
