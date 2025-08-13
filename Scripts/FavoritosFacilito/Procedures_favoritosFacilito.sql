--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 29-septiembre-2022
-- Descripcion: Ejecución de Procedimientos, actualizar favoritos en todos los pagos
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                    CREAR DE PROCEDIMIENTOS EN PK_FACILITO
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTO <<P_MANT_FAVORITOS_PAGOS>>: ACTUALIZA FAVORITO -----*/


  PROCEDURE P_MANT_FAVORITOS_PAGOS(PN_CODIGO_SOCIO        IN NUMBER,
                                   PV_ID_PRODUCTO         IN VARCHAR,
                                   PV_NUM_REFERENCIA      IN VARCHAR2,
                                   PV_DESCRIPCION         IN VARCHAR2,
                                   PV_NUM_REFERENCIA_N    IN VARCHAR2,
                                   PV_DESCRIPCION_N       IN VARCHAR2,
                                   PV_ERROR             out varchar2);



/*----- CUERPO DEL PROCEDIMIENTO <<P_MANT_FAVORITOS_PAGOS>>: ACTUALIZA FAVORITO -----*/ 

 PROCEDURE P_MANT_FAVORITOS_PAGOS(PN_CODIGO_SOCIO        IN NUMBER,
                                   PV_ID_PRODUCTO         IN VARCHAR,
                                   PV_NUM_REFERENCIA      IN VARCHAR2,
                                   PV_DESCRIPCION         IN VARCHAR2,
                                   PV_NUM_REFERENCIA_N    IN VARCHAR2,
                                   PV_DESCRIPCION_N       IN VARCHAR2,
                                   PV_ERROR             out varchar2)
	IS
	BEGIN
		PV_ERROR:= '';
    	begin
      		   UPDATE PAGOS_FAVORITOS_SOCIOS 
			    SET 
			    NUMERO_REFERENCIA = PV_NUM_REFERENCIA_N,
			    DESCRIPCION = PV_DESCRIPCION_N
			    WHERE CODIGO_SOCIO = PN_CODIGO_SOCIO
         			AND NUMERO_REFERENCIA  = PV_NUM_REFERENCIA
			        AND DESCRIPCION = PV_DESCRIPCION
			   	    AND id_producto = PV_ID_PRODUCTO;
    		
	   		 exception when others then
    	  	 PV_ERROR:='Error al tratar de actualizar favoritos ' || SQLERRM;
    	end;
  	END P_MANT_FAVORITOS_PAGOS;