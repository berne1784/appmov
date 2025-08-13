

-- Dentro del paquete PK_SERVICIOS_WEB2 (DECLARACION) agregar al ultimo el siguiente procedimiento.

  --===========================================================================
   --DESCRIPCION: guarda terminos y condiciones de otros servicios como PagosProgramados etc.
	--===========================================================================

    PROCEDURE P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES_APPWEB (
        PV_CEDULA_SOCIO           IN VARCHAR2,
        PV_UUID_DISPOSITIVO       IN NVARCHAR2,
        PV_PLATAFORMA_DISPOSITIVO IN NVARCHAR2,
        PV_LATITUD                IN NVARCHAR2,
        PV_LONGITUD               IN NVARCHAR2,
        PV_IP_DISPOSITIVO         IN NVARCHAR2,
        PV_ESTADO                 IN NVARCHAR2,
        PN_CODIGO_CONTRATO        IN NUMBER,
        PV_OBSERVACIONES          IN NVARCHAR2,
        pn_id_terminos			  OUT  NUMBER,
        pv_error                  OUT VARCHAR2
    );



-- Dentro del paquete PK_SERVICIOS_WEB2 (BODY) agregar al ultimo el siguiente procedimiento.



--===========================================================================
--DESCRIPCION: guarda terminos y condiciones de otros servicios como PagosProgramados etc.
--===========================================================================

    PROCEDURE P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES_APPWEB (
        PV_CEDULA_SOCIO           			IN VARCHAR2,
        PV_UUID_DISPOSITIVO       			IN NVARCHAR2,
        PV_PLATAFORMA_DISPOSITIVO IN NVARCHAR2,
        PV_LATITUD                					IN NVARCHAR2,
        PV_LONGITUD               				IN NVARCHAR2,
        PV_IP_DISPOSITIVO         				IN NVARCHAR2,
        PV_ESTADO                 					IN NVARCHAR2,
        PN_CODIGO_CONTRATO       	 	IN NUMBER,
        PV_OBSERVACIONES          			IN NVARCHAR2,
        pn_id_terminos								OUT  NUMBER,
        pv_error               	 						OUT VARCHAR2
    ) IS
            LN_CODIGO_SOCIO NUMBER;
        BEGIN 
            BEGIN
                SELECT CODIGO_SOCIO INTO LN_CODIGO_SOCIO FROM COOPCREA.SOCIOS WHERE MCLI_NUMERO_ID = PV_CEDULA_SOCIO;
            exception when others then
               		pv_error:='-PK_SERVICIOS_P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES_APPWEB- Error al tratar de obtener informacion socio... ' || sqlerrm;
             		return;
		    END;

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
                 
Select id_registro INTO pn_id_terminos
from (select * from coopcrea.REGISTRO_TERMINOS_CONDICIONES tc where tc.codigo_socio = LN_CODIGO_SOCIO
order by tc.id_registro DESC )
where rownum = 1 ;
                 
                 
        exception when others then
            pv_error:='-PK_SERVICIOS_WEB2.P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES- Error al guardar el registro de contrato APP. ' || sqlerrm;
        return;
    END P_GUARDAR_ACEPTAR_TERMINOS_CONDICIONES_APPWEB; 