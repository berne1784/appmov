--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 21-07-2023
-- Descripcion: Procedimientos para comercios
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 MODIFICAR EL PROCEDIMIENTOS EN del PK_SERVICIOS_WEB2.P_COMERCIOS_AFILIADOS
*--------------------------------------------------------------------------------------------------------------------------*/

	--===========================================================
    -- Obtener comercios Afiliados Mejora: 21/07/2023 beneficios
    --===========================================================
    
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
                   CBS.ID_CIUDAD_SUCURSAL,
                   CBS.ID_PROVINCIA_SUCURSAL,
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
                   CBS.NUMERO_SUCURSAL,
                   CBI.URL_FACEBOOK,
                   CBI.URL_TIKTOK,
                   CBI.URL_TWITTER,
                   CBI.URL_INSTRAGRAM,
                   CBI.URL_YOUTUBE,
                   CBB.DESCRIPCION AS PROMOCION,
                   TRUNC(CBB.FHASTA) AS FHASTA_PROMOCION
            FROM COOPCREA.CAPTA_BILLELECT_INSTITUCION CBI
                     INNER JOIN COOPCREA.CAPTA_BILLELECT_SUCURSAL CBS
                                ON CBI.CODIGO_INSTITUCION = CBS.CODIGO_INSTITUCION
                     INNER JOIN COOPCREA.CAPTA_BILLELECT_CATEGORIA CBC
                                ON CBC.CODIGO_CAT = CBI.ID_CATEGORIA_SERV
                     INNER JOIN COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO CBB
                                ON CBB.CODIGO_INSTITUCION = CBI.CODIGO_INSTITUCION
                     INNER JOIN COOPCREA.SIFV_CIUDADES CSC
                                ON CSC.CODIGO_CIUDAD = CBS.ID_CIUDAD_SUCURSAL 
                                AND CSC.CODIGO_PROVINCIA = CBS.ID_PROVINCIA_SUCURSAL 
                                AND CSC.CODIGO_PAIS = 1 AND CBI.ESTADO = 'A';
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := '-PK_SERVICIOS_WEB2.P_COMERCIOS_AFILIADOS- Error al obtener los comercios afiliados: ' ||
                        sqlerrm;
            return;
    END P_COMERCIOS_AFILIADOS;
