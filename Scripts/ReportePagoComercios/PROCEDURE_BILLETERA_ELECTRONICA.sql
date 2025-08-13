  --==============================================================
  --==============================================================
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
  BEGIN
    INSERT INTO COOPCREA.CAPTA_BILLELECT_PAGO_COMERCIOS (CODIGO_INSTITUCION,
                                                 CBS_CODIGO_SUCURSAL,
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