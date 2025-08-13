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
    -- Obtener comercios Afiliados
    --===================================================
        
    PROCEDURE P_COMERCIOS_AFILIADOS(
        C_DATOS out ref_cursor,
        Pv_error out varchar2);
        
        
        
    --===================================================
    -- Registro de solicitud comercios Afiliados
    --===================================================

  PROCEDURE P_REGISTRO_PAGO_COMERCIO (PN_CODIGO_INSTITUCION           NUMBER,
                                        PN_CBS_CODIGO_SUCURSAL          NUMBER,
                                        PN_CODIGO_MOVIMIENTO               NUMBER,
                                        PN_NUMERO_CUENTA_DESTINO        NUMBER,
                                        PN_NUMERO_CUENTA_ORIGEN         NUMBER,
                                        PV_IDENTIFICACION_SOCIO_DEBITO  VARCHAR2,
                                        PV_IDENTIFICACION_SOCIO_CREDITO VARCHAR2,
                                        PV_NUMERO_CAJA                  VARCHAR2,
                                        PN_VALOR_PAGADO                 NUMBER,
                                        PV_NOMBRES_SOCIO_CREDITO        VARCHAR2,
                                        PV_NOMBRE_SOCIO_DEBITO          VARCHAR2,
                                        PV_PLATAFORMA_PAGO              VARCHAR2,
                                        PV_INFORMACION_DISPOSITIVO      VARCHAR2,
                                        PV_OBSERVACIONES                VARCHAR2,
                                        PV_ERROR                OUT VARCHAR2);
                                        
    PROCEDURE P_OBTENER_NUMERO_TRANSACCIONES (PN_CODIGO_SOCIO           NUMBER,
                                              PV_ABREVIADO              VARCHAR2,
                                              C_DATOS  		            OUT ref_cursor,
                                              PV_ERROR                  OUT VARCHAR2); 
                                              
                                              
    PROCEDURE P_REGISTRO_PAGO_COMERCIO_PROMO (PN_CODIGO_INSTITUCION   NUMBER,
                                            PN_CBS_CODIGO_SUCURSAL  NUMBER,
                                            PN_CODIGO_SOCIO         NUMBER,
                                            PN_CODIGO_MOVIMIENTO    NUMBER,
                                            PN_NUMERO_CUENTA_ORIGEN NUMBER,
                                            PN_VALOR_PAGADO         NUMBER,
                                            PV_ERROR                OUT VARCHAR2);
                                            
                                            
                                            




/*----- CUERPO DEL PROCEDIMIENTOS -----*/ 

--==============================================================
--==============================================================


PROCEDURE P_REGISTRO_PAGO_COMERCIO (PN_CODIGO_INSTITUCION           NUMBER,
                                        PN_CBS_CODIGO_SUCURSAL          NUMBER,
                                        PN_CODIGO_MOVIMIENTO            NUMBER,
                                        PN_NUMERO_CUENTA_DESTINO        NUMBER,
                                        PN_NUMERO_CUENTA_ORIGEN         NUMBER,
                                        PV_IDENTIFICACION_SOCIO_DEBITO  VARCHAR2,
                                        PV_IDENTIFICACION_SOCIO_CREDITO VARCHAR2,
                                        PV_NUMERO_CAJA                  VARCHAR2,
                                        PN_VALOR_PAGADO                 NUMBER,
                                        PV_NOMBRES_SOCIO_CREDITO        VARCHAR2,
                                        PV_NOMBRE_SOCIO_DEBITO          VARCHAR2,
                                        PV_PLATAFORMA_PAGO              VARCHAR2,
                                        PV_INFORMACION_DISPOSITIVO      VARCHAR2,
                                        PV_OBSERVACIONES                VARCHAR2,
                                        PV_ERROR                OUT VARCHAR2)
  IS
    LN_CODIGO_SOCIO NUMBER;
  BEGIN
      BEGIN
                SELECT CODIGO_SOCIO INTO LN_CODIGO_SOCIO FROM COOPCREA.SOCIOS WHERE MCLI_NUMERO_ID = PV_IDENTIFICACION_SOCIO_DEBITO;
            exception when others then
               		pv_error:='-PK_BILLETERA_ELECTRONICA.P_REGISTRO_PAGO_COMERCIO- Error al tratar de obtener la cedula del socio... ' || sqlerrm;
             		return;
	  END;
    INSERT INTO COOPCREA.CAPTA_BILLELECT_PAGO_COMERCIOS (CODIGO_INSTITUCION,
                                                 CBS_CODIGO_SUCURSAL,
                                                 CODIGO_SOCIO,
                                                 CODIGO_EMPRESA,
                                                 CODIGO_MOVIMIENTO,
                                                 FECHA_INGRESO,
                                                 NUMERO_CUENTA_DESTINO,
                                                 NUMERO_CUENTA_ORIGEN,
                                                 IDENTIFICACION_SOCIO_DEBITO,
                                                 IDENTIFICACION_SOCIO_CREDITO,
                                                 NUMERO_CAJA,
                                                 VALOR_PAGADO,
                                                 NOMBRES_SOCIO_CREDITO,
                                                 NOMBRE_SOCIO_DEBITO,
                                                 PLATAFORMA_PAGO,
                                                 INFORMACION_DISPOSITIVO,
                                                 OBSERVACIONES)
    VALUES (
            PN_CODIGO_INSTITUCION,
            PN_CBS_CODIGO_SUCURSAL,
            LN_CODIGO_SOCIO,
            DEFAULT,
            PN_CODIGO_MOVIMIENTO,
            DEFAULT,
            PN_NUMERO_CUENTA_DESTINO,
            PN_NUMERO_CUENTA_ORIGEN,
            PV_IDENTIFICACION_SOCIO_DEBITO,
            PV_IDENTIFICACION_SOCIO_CREDITO,
            PV_NUMERO_CAJA,
            PN_VALOR_PAGADO,
            PV_NOMBRES_SOCIO_CREDITO,
            PV_NOMBRE_SOCIO_DEBITO,
            PV_PLATAFORMA_PAGO,
            PV_INFORMACION_DISPOSITIVO,
            PV_OBSERVACIONES);
  commit;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error al registrar pago a comercio: ' || sqlerrm;
  END P_REGISTRO_PAGO_COMERCIO;
  

  --==============================================================
--==============================================================
  
  
  PROCEDURE P_OBTENER_NUMERO_TRANSACCIONES (PN_CODIGO_SOCIO           NUMBER,
                                            PV_ABREVIADO              VARCHAR2,
                                            C_DATOS  		          OUT ref_cursor,
                                            PV_ERROR                  OUT VARCHAR2)
    IS
    BEGIN
        OPEN C_DATOS FOR
            SELECT COUNT(*) N_TRANSACCIONES FROM COOPCREA.CAPTA_TRANSACCIONES_TN TRN
                INNER JOIN CAPTA_CUENTAS_SOCIOS CCS
                    ON TRN.CUEN_NUMERO_CUENTA = CCS.CUEN_NUMERO_CUENTA
                WHERE TRN.ABREVIADO=PV_ABREVIADO and CCS.CODIGO_SOCIO = PN_CODIGO_SOCIO;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error al obtener el numero de trx' || sqlerrm;
  END P_OBTENER_NUMERO_TRANSACCIONES;
  
  
  --==============================================================
--==============================================================
  
  
  
  PROCEDURE P_REGISTRO_PAGO_COMERCIO_PROMO (PN_CODIGO_INSTITUCION   NUMBER,
                                            PN_CBS_CODIGO_SUCURSAL  NUMBER,
                                            PN_CODIGO_SOCIO         NUMBER,
                                            PN_CODIGO_MOVIMIENTO    NUMBER,
                                            PN_NUMERO_CUENTA_ORIGEN NUMBER,
                                            PN_VALOR_PAGADO         NUMBER,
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
                'A');
  commit;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error al registrar pago a comercio valdo para promo: ' || sqlerrm;
  END P_REGISTRO_PAGO_COMERCIO_PROMO;
