--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 19-OCTUBRE-2022
-- Descripcion: Ejecución de Procedimientos, listar agencias para direcciones
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTO <<P_DIRECCION_ATMS_ZONAS>>: LISTA ATMS POR ZONA -----*/

	    	   
	--===========================================================================
	--=========================================================================== 
  	PROCEDURE P_DIRECCION_ATMS_ZONAS(C_DATOS      out ref_cursor,
                             Pv_error           out varchar2);  


/*----- CUERPO DEL PROCEDIMIENTO <<P_GUARDAR_PERZONALIZACION_SOCIO_CANAL>>:LISTA ATMS POR ZONA -----*/ 
	--===========================================================================

  ----------------------------------------
  -- Creado para filtrar por zonas atm
  PROCEDURE P_DIRECCION_ATMS_ZONAS(C_DATOS            out ref_cursor,
                             	   Pv_error           out varchar2)
  IS

  BEGIN    
      OPEN C_DATOS FOR 
     SELECT atm.CODIGO_SUCURSAL, atm.CODIGO_CAJERO, atm.DESCRIPCION, suc.ZONA, suc.CIUDAD, atm.DIRECCION, atm.LATITUD, atm.LONGITUD, '' AS IMAGEN
      FROM ATM_CAJEROS_SUCURSALES atm
      INNER JOIN SIFV_SUCURSALES  suc     
      ON NVL(atm.CODIGO_SUCURSAL,1) = suc.CODIGO_SUCURSAL
		ORDER BY suc.ZONA  ASC;
  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_SERVICIOS_WEB.P_DIRECCION_ATMS_ZONAS- Error al obtener la direccion de los ATMS: ' || sqlerrm;
      return;
  END P_DIRECCION_ATMS_ZONAS; 