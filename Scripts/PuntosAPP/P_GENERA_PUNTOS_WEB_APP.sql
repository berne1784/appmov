    PROCEDURE P_GENERA_PUNTOS_WEB_APP(PD_FECHA        IN DATE,
                                      PN_CODIGO_SOCIO IN NUMBER,
                                      PV_ERROR        OUT VARCHAR2) -- ERROR QUE DEVUELVE EL PAQUETE   
    IS
         Lv_observaciones        varchar2(1000):=null;
         Lv_accion               varchar2(10):=null;
         Ln_codigo_movi          number:=0;
         Ln_codigo_socio         number:=0;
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
		-- Abril 2023 se asigna puntos en ragso de valores empleados la mitad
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
                    nvl(CASE WHEN SERVICIO='TRANSF_SPI' THEN (SELECT MOVI_TOTAL_EFEC FROM CAPTA_TRANSACCIONES_TRANSFP WHERE CODIGO_MOVIMIENTO=APP.CODIGO_REFERENCIA)
                    --WHEN SERVICIO IN ('TRANSF_INTERNA') THEN (SELECT sum(MOVI_TOTAL_TRANSA) FROM CAPTA_TRANSACCIONES_TN WHERE CODIGO_MOVIMIENTO=APP.CODIGO_MOVIMIENTO)
                    --WHEN SERVICIO='ORDEN_RETIRO' THEN NVL((SELECT SUM(MOVI_TOTAL_TRANSA) FROM CAPTA_TRANSACCIONES_TN WHERE CODIGO_MOVIMIENTO=(SELECT nvl(codigo_movimiento,0) from CAPTA_TRANSA_AUTORIZA_WEB where numero_autorizacion=APP.CODIGO_REFERENCIA)),0)
                    --WHEN SERVICIO='DPF_SMART' THEN (select capital from capta_certificados_deposito where codigo_plazo=APP.CODIGO_MOVIMIENTO and estado='P')                   
                    WHEN SERVICIO='FONDO_SMART' THEN (SELECT monto_apertura FROM capta_fondo_smart where CODIGO_SECUENCIA=APP.CODIGO_REFERENCIA AND codigo_socio=app.codigo_socio and  estado='N')
                    WHEN SERVICIO='AGUA_BANOS' THEN (select tr.total_pagado from BANIOS_TRANSA_RECAUDACION tr where tr.plataforma = 'W' and tr.codigo_movimiento_ot = APP.CODIGO_MOVIMIENTO and tr.codigo_socio = APP.codigo_socio)                      
                    --van por el else los servicios que se toman de capta_transacciones_tn
                    ELSE --NORMALMENTE ENTRA PARA LOS SERVICIOS DE FACILITO 16/11/2020
                    (SELECT SUM(movi_total_transa) FROM CAPTA_TRANSACCIONES_TN WHERE CODIGO_MOVIMIENTO=APP.CODIGO_MOVIMIENTO and trunc(movi_fecha_transa)=trunc(app.fecha_sistema))
                    END,0) VALOR,  
                    APP.*,
                    f_nombre_socio(CODIGO_SOCIO) SOCIO,
                    (select codigo_sucursal from socios where codigo_socio=app.codigo_socio) codigo_sucursal
                    from SIFV_AUDI_TRANSA_WEB_APP APP 
                    where codigo_socio=PN_CODIGO_SOCIO 
                    and trunc(fecha_sistema)=TRUNC(sysdate)
                    -- Se comento esta linea para que se agrege puntaje a los DPF con estado = P __ 1/02/2022
                    AND ESTADO='N'
                    and servicio not in ('ORDEN_RETIRO','AUT.RET.CREDITO','S-TRANSF_SPI','PRECANCELA_AMOVIL','TRANSF_INTERNA','CREDITO_LINEA')
                ) tab
                where nvl(valor,0) >=5
              ) tab1 where plataforma in ('APP','ANDROID','IOS','WEB')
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
              
              -- cambio para asignar puntos a menor de edad
             	SELECT 
					nvl(COD_MENOR_EDAD,0)  INTO Ln_codigo_socio
				FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs 
				WHERE ccs.CODIGO_SOCIO = APP.CODIGO_SOCIO
				AND CODIGO_PRODUCTO = 1
				and rownum=1;
			
			  IF Ln_codigo_socio = 0 THEN
			  	Ln_codigo_socio := APP.CODIGO_SOCIO;
			  END IF;
              -- fin cambio menor
              
              Lv_accion:='GRABAR';
              if ln_total_puntos>0 then 
                  PK_INCENTIVOS.P_MANT_TRANSA(Lv_accion, --PV_ACCION 
                                              Ln_codigo_socio, -- PN_CODIGO_SOCIO - 21/03/2023 para asiganar puntos menor de edad quito APP.CODIGO_SOCIO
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
             EXIT WHEN app.servicio='DPF_SMART';
         END LOOP;
         
         --caso especial para controlar las transferencias internas
         ld_fec_ini_mes:=trunc(PD_FECHA,'MM');
         ln_total_puntos:=0;
         
         for t in (
              select 
              distinct codigo_socio
              from SIFV_AUDI_TRANSA_WEB_APP APP 
              where codigo_socio=PN_CODIGO_SOCIO  
              and trunc(fecha_sistema)=TRUNC(PD_FECHA)
              and servicio in ('TRANSF_INTERNA')                  
         ) loop
              for C IN (
                  select distinct codigo_socio, cuenta_origen, cuenta_destino
                  from (
                     select W.*, 
                     (select MAX(NUM_CUENTA_D) from capta_transf_entre_cuen where numero_transfer=W.CODIGO_REFERENCIA AND CUENTA_ORIGEN=W.CUENTA_ORIGEN) cuenta_destino
                     from SIFV_AUDI_TRANSA_WEB_APP W where servicio='TRANSF_INTERNA'
                     and trunc(fecha_sistema)=TRUNC(PD_FECHA)
                     and codigo_socio=t.codigo_socio     
      
                  )              
              ) loop
                  select count(*)
                  into ln_total_transa_mes
                  from (
                     select W.*, 
                     (select max(NUM_CUENTA_D) from capta_transf_entre_cuen where numero_transfer=W.CODIGO_REFERENCIA AND CUENTA_ORIGEN=W.CUENTA_ORIGEN) cuenta_destino
                     from SIFV_AUDI_TRANSA_WEB_APP W where servicio='TRANSF_INTERNA'
                     and trunc(fecha_sistema) between ld_fec_ini_mes and trunc(pd_fecha)
                     and codigo_socio=t.codigo_socio            
                  ) where 
                  codigo_socio=c.codigo_socio
                  and cuenta_origen=c.cuenta_origen
                  and cuenta_destino=c.cuenta_destino;
                  
                  if ln_total_transa_mes<=2 then 
                     FOR APP IN (                  
                         select codigo_socio,servicio,valor,codigo_referencia,codigo_sucursal, 
                         count(*) total_movimientos, 
                         nvl(sum(total_puntos),0) total_puntos  
                         from (
                            select case when valor between 5 and 100 then 0.5
                            when valor between 100.01 and 1000 then 1
                            when valor between 1000.01 and 10000 then 1.5
                            when valor between 10000.01 and 20000 then 2
                            when valor between 20000.01 and 999999 then 2.5
                            end total_puntos, 
                            tab.*
                            from (
                                  select *
                                  from (
                                     select 
                                     (SELECT SUM(MOVI_TOTAL_TRANSA) FROM CAPTA_TRANSACCIONES_TN WHERE CODIGO_MOVIMIENTO=W.CODIGO_MOVIMIENTO) VALOR,                     
                                     W.*, 
                                     (select max(NUM_CUENTA_D) from capta_transf_entre_cuen where numero_transfer=W.CODIGO_REFERENCIA AND CUENTA_ORIGEN=W.CUENTA_ORIGEN) cuenta_destino,
                                     (select codigo_sucursal from socios where codigo_socio=W.codigo_socio) codigo_sucursal
                                     from SIFV_AUDI_TRANSA_WEB_APP W where servicio='TRANSF_INTERNA'
                                     and trunc(fecha_sistema)=trunc(pd_fecha) --between ld_fec_ini_mes and trunc(pd_fecha)
                                     and codigo_socio=t.codigo_socio   
                                     AND ESTADO='N'          
                                  ) where 
                                  codigo_socio=t.codigo_socio
                                  and cuenta_origen=c.cuenta_origen
                                  and cuenta_destino=c.cuenta_destino
                              ) tab
                            where valor >=5
                          ) tab1 where plataforma in ('APP','ANDROID','IOS','WEB')
                          group by codigo_socio,servicio,valor,codigo_referencia,codigo_sucursal 
                     ) LOOP                          
                          --Lv_observaciones:='Asignacion de Puntos por Transf. internas: ' || app.total_movimientos || ' transacciones de la fecha: ' || to_char(pd_fecha,'dd/mm/yyyy');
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
                                                          11, --PN_CODIGO_INCEN
                                                          trim(substr(app.codigo_referencia,1,30)), --'PROC.AUTO', --PV_NUM_COMPRO
                                                          PD_FECHA, --PD_FECHA_TRANSA
                                                          'I', --PV_INGRESO_EGRESO
                                                          ln_total_puntos, --APP.TOTAL_PUNTOS, -- PN_TOTAL_TRANSACCION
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
                                pv_error:='Socio: ' || APP.CODIGO_SOCIO || ' Observ: ' || Lv_observaciones || ' ' || pv_error;
                                return;
                             end if;
                          end if; --total puntos
 
                         --ACTUALIZA EL SERVICIO COMO EJECUTADO LOS PUNTOS
                          UPDATE SIFV_AUDI_TRANSA_WEB_APP APP 
                          SET ESTADO='E'
                          WHERE CODIGO_SOCIO=APP.CODIGO_SOCIO
                          AND CODIGO_REFERENCIA=APP.CODIGO_REFERENCIA
                          AND TRUNC(FECHA_SISTEMA)=TRUNC(SYSDATE)
                          AND SERVICIO=APP.SERVICIO
                          AND ESTADO='N';
                     END LOOP;                  
                  end if; --ln_total_transa_mes<=2
              end loop;         
         end loop;
         
         --genera puntos por ?rdnes de retiro smart.
         pk_incentivos.P_GENERA_PUNTOS_RET_SMART(PD_FECHA,PN_CODIGO_SOCIO,PV_ERROR);
         if PV_ERROR is not null then
            return;
         end if;   
         --
         
    EXCEPTION WHEN OTHERS THEN
         PV_ERROR:='Error General. ' || SQLERRM;
    END P_GENERA_PUNTOS_WEB_APP;   
