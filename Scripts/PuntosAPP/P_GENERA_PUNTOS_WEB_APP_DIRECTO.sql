  PROCEDURE P_GENERA_PUNTOS_WEB_APP_DIRECTO(PD_FECHA        IN DATE,
                                      PN_CODIGO_SOCIO IN NUMBER,
                                      PV_ERROR        OUT VARCHAR2) -- ERROR QUE DEVUELVE EL PAQUETE   
    IS
         Lv_observaciones        varchar2(1000):=null;
         Lv_accion               varchar2(10):=null;
         Ln_codigo_movi          number:=0;
         ld_fec_ini_mes          date:=null;
         ln_total_transa_mes     number:=0;
         lv_es_empleado          varchar2(1):='N';
         ln_total_puntos         number:=0;
         ld_fecha_actual         date:=null;
         ld_fecha_inicio         date:=null;
      	 ld_fecha_fin            date:=null;
    BEGIN
         begin 
           select 'S'
           into lv_es_empleado 
           from nom_empleados 
           where codigo_socio=PN_CODIGO_SOCIO 
           and fecha_salida is null; 
         exception when others then
           lv_es_empleado:='N';
         end;
			-- Abril 2023 Cambio asignacion de puntos, Empleados la mitad
         FOR APP IN (
             select codigo_socio,servicio,valor,codigo_referencia,codigo_sucursal, count(*) total_movimientos, nvl(sum(total_puntos),0) total_puntos  from (
                select case when valor between 5 and 100 then 0.5
                when valor between 100.01 and 1000 then 1
                when valor between 1000.01 and 10000 then 1.5
                when valor between 10000.01 and 20000 then 2
                when valor between 20000.01 and 999999 then 2.5
                end total_puntos, 
                tab.*
                from (
                    select --CODIGO_SOCIO,
                    --aqui entran solo los servicios especiales que no se encuentran en capta_transacciones_tn
                    nvl(CASE 
                    WHEN SERVICIO='EMOV' THEN (select SUM(total_RUBROS) from EMOV_TRANSA_RECAUDACION where SECUENCIA_CONSULTA=APP.codigo_referencia ) 
                    WHEN SERVICIO='MUN.CUENCA' THEN (select SUM(total_RUBROS) from MCUE_TRANSA_RECAUDACION where SECUENCIA_PAGO=APP.codigo_referencia ) 
                	WHEN SERVICIO='DPF_SMART' THEN (select capital from capta_certificados_deposito where NUMERO_CERTIFICADO=APP.codigo_referencia and estado='P') 
                    --    WHEN SERVICIO='CENTRO_SUR' THEN (SELECT monto_apertura FROM capta_fondo_smart where CODIGO_SECUENCIA=APP.CODIGO_REFERENCIA AND codigo_socio=app.codigo_socio and  estado='N')
                --   WHEN SERVICIO='CENTRO_SUR' THEN (SELECT monto_apertura FROM capta_fondo_smart where CODIGO_SECUENCIA=APP.CODIGO_REFERENCIA AND codigo_socio=app.codigo_socio and  estado='N')
                    END,0) VALOR,  
                    APP.*,
                    f_nombre_socio(CODIGO_SOCIO) SOCIO,
                    (select codigo_sucursal from socios where codigo_socio=PN_CODIGO_SOCIO) codigo_sucursal
                    from SIFV_AUDI_TRANSA_WEB_APP APP 
                    where codigo_socio=PN_CODIGO_SOCIO 
                    and trunc(fecha_sistema)=TRUNC(sysdate)
                    and servicio not in ('ORDEN_RETIRO','AUT.RET.CREDITO','S-TRANSF_SPI','PRECANCELA_AMOVIL','TRANSF_INTERNA','CREDITO_LINEA')
                ) tab
                where nvl(valor,0) >=5
              ) tab1 where plataforma in ('APP','ANDROID','IOS','WEB', 'WEB/APP')
              group by codigo_socio,servicio,valor,codigo_referencia, codigo_sucursal
         ) LOOP

              Lv_observaciones:='Asignacion Puntos por: ' || app.servicio || ' valor: ' || app.valor || ' referencia: ' 
              || app.codigo_referencia || ' fecha: ' || to_char(pd_fecha,'dd/mm/yyyy') || ' Empl: ' || lv_es_empleado; 
              
              if lv_es_empleado='S' then 
                 ln_total_puntos:=(app.total_puntos/2);
              else
                 ln_total_puntos:=app.total_puntos;
              end if; 
              
              ld_fecha_actual := SYSDATE;
    		  ld_fecha_inicio := TO_DATE('24/11/2023', 'DD/MM/YYYY'); 
    		  ld_fecha_fin := TO_DATE('27/11/2023', 'DD/MM/YYYY');
             
    		  IF ld_fecha_actual BETWEEN ld_fecha_inicio AND ld_fecha_fin THEN
    		   if lv_es_empleado='S' then 
                 ln_total_puntos:=app.total_puntos;
               else
                 ln_total_puntos:=(app.total_puntos*2);
               end if;
		      END IF;
              
              Lv_accion:='GRABAR';
              if ln_total_puntos>0 then 
                  PK_INCENTIVOS.P_MANT_TRANSA(Lv_accion, --PV_ACCION 
                                              APP.CODIGO_SOCIO, -- PN_CODIGO_SOCIO
                                              10, --PN_CODIGO_INCEN
                                              trim(substr(app.codigo_referencia,1,30)), --'PROC.AUTO', --PV_NUM_COMPRO
                                              PD_FECHA, --PD_FECHA_TRANSA
                                              'I', --PV_INGRESO_EGRESO
                                              ln_total_puntos, -- PN_TOTAL_TRANSACCION
                                              Lv_observaciones, --PV_OBERVACIONES
                                              1, --PN_CODIGO_EMPRESA 
                                              app.codigo_sucursal, -- PN_CODIGO_SUCURSAL
                                              3, --PN_CODIGO_USUARIO  
                                              'SERVER', --PV_CODIGO_MAQUINA
                                              0, --        IN NUMBER,
                                              null, --PN_USUARIO_ELIMINA
                                              null, --PD_FECHA_ELIMINA
                                              'N', --PV_MOVI_ESTADO
                                              0, --PN_CODIGO_OBSEQUIO
                                              Ln_codigo_movi, --PN_CODIGO_MOVI                 
                                              pv_error, --PV_MENSAJE 
                                              PV_ERROR
                                              );
                                 if pv_error is not null then
                                    pv_error:='T1. Socio: ' || APP.CODIGO_SOCIO || ' Observ : ' || Lv_observaciones || ' ' || pv_error;
                                    return;
                                 end if;
              end if;     
                            
              --ACTUALIZA EL SERVICIO COMO EJECUTADO LOS PUNTOS agregado el 16/11/2021 
              UPDATE SIFV_AUDI_TRANSA_WEB_APP APP 
              SET ESTADO='E'
              WHERE CODIGO_SOCIO=APP.CODIGO_SOCIO
              AND CODIGO_REFERENCIA=APP.CODIGO_REFERENCIA
              AND TRUNC(FECHA_SISTEMA)=TRUNC(SYSDATE)
              AND SERVICIO=APP.SERVICIO
              AND ESTADO='N';  
             --  Cuando realizamos un insert en DPF se multilpica por el numero de loop, lo cual se debe controlar
             --  en el caso de ser un DPF al primer insert hacemos que se termine el bucle
             EXIT WHEN '1'='1';
         END LOOP;
         
         
    EXCEPTION WHEN OTHERS THEN
         PV_ERROR:='Error General. ' || SQLERRM;
    END P_GENERA_PUNTOS_WEB_APP_DIRECTO;   
