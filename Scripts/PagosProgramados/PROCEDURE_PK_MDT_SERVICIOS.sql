

-- Dentro del paquete PK_MDT_SERVICIOS (DECLARACION) agregar al ultimo el siguiente procedimiento.

 --===========================================================================
--Descripcion: Obtener formas de pago
 --===========================================================================
PROCEDURE P_LISTAFORMASPAGO(C_DATOS_CUENTA      out ref_cursor,
							pv_error      		out  varchar2);       


-- Dentro del paquete PK_MDT_SERVICIOS (BODY) agregar al ultimo el siguiente procedimiento.

 --===========================================================================
--Descripcion: Obtener formas de pago
 --===========================================================================
PROCEDURE P_LISTAFORMASPAGO(C_DATOS_CUENTA      out ref_cursor,
							pv_error      		out  varchar2)
  IS 
  BEGIN		
		OPEN C_DATOS_CUENTA FOR
         SELECT * 
		 FROM MDT_PAGOSERVICIOS.FORMA_PAGO fp 
		 where ACTIVO = 1; 
		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener formas de pago.' || sqlerrm;
  END P_LISTAFORMASPAGO; 	 
 