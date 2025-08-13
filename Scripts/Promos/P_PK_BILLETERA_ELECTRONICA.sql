--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 11-07-2023
-- Descripcion: Ejecución de Procedimientos, consulta y registro de billetera
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTOS -----*/
	    	   

        
    --===================================================
    -- Registro de pago comercios Afiliados
    --===================================================
                                              
    PROCEDURE P_REGISTRO_PAGO_COMERCIO_PROMO (PN_CODIGO_INSTITUCION   NUMBER,
                                            PN_CBS_CODIGO_SUCURSAL  NUMBER,
                                            PN_CODIGO_SOCIO         NUMBER,
                                            PN_CODIGO_MOVIMIENTO    NUMBER,
                                            PN_NUMERO_CUENTA_ORIGEN NUMBER,
                                            PN_VALOR_PAGADO         NUMBER,
                                            PV_ESTADO               VARCHAR2,
                                            PV_ERROR                OUT VARCHAR2);
                                            
                                            
                                            




/*----- CUERPO DEL PROCEDIMIENTOS -----*/ 

  
  --==============================================================
  --==============================================================
  
  
  
  PROCEDURE P_REGISTRO_PAGO_COMERCIO_PROMO (PN_CODIGO_INSTITUCION   NUMBER,
                                            PN_CBS_CODIGO_SUCURSAL  NUMBER,
                                            PN_CODIGO_SOCIO         NUMBER,
                                            PN_CODIGO_MOVIMIENTO    NUMBER,
                                            PN_NUMERO_CUENTA_ORIGEN NUMBER,
                                            PN_VALOR_PAGADO         NUMBER,
                                            PV_ESTADO               VARCHAR2,
                                            PV_ERROR                OUT VARCHAR2)
  IS
  BEGIN
        INSERT INTO COOPCREA.CAPTA_BILLELECT_PROMO_CASHBACK (
                                                         CODIGO_INSTITUCION,
                                                         CBS_CODIGO_SUCURSAL,
                                                         CODIGO_SOCIO,
                                                         CODIGO_EMPRESA,
                                                         FECHA_INGRESO,
                                                         CODIGO_MOVIMIENTO,
                                                         NUMERO_CUENTA_ORIGEN,
                                                         VALOR_PAGADO,
                                                         ESTADO)
        VALUES (
                PN_CODIGO_INSTITUCION,
                PN_CBS_CODIGO_SUCURSAL,
                PN_CODIGO_SOCIO,
                DEFAULT,
                DEFAULT,
                PN_CODIGO_MOVIMIENTO,
                PN_NUMERO_CUENTA_ORIGEN,
                PN_VALOR_PAGADO,
                PV_ESTADO);
  commit;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error al registrar pago a comercio valdo para promo: ' || sqlerrm;
  END P_REGISTRO_PAGO_COMERCIO_PROMO;
