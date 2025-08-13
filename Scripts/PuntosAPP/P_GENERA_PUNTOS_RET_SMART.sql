    PROCEDURE P_GENERA_PUNTOS_RET_SMART(PD_FECHA        IN DATE,
                                        PN_CODIGO_SOCIO IN NUMBER,
                                        PV_ERROR        OUT VARCHAR2) -- ERROR QUE DEVUELVE EL PAQUETE   
    IS
         Lv_observaciones        varchar2(1000):=null;
         Lv_accion               varchar2(10):=null;
         Ln_codigo_movi          number:=0;
         ld_fec_ini_mes          date:=null;
         ln_total_transa_mes     number:=0;
         lv_es_empleado          varchar2(1):='N';
         ln_num_ordenes          number:=0;
         ln_total_puntos         number:=0;
         ld_fecha_actual         date:=null;
         ld_fecha_inicio         date:=null;
      	 ld_fecha_fin            date:=null;
    BEGIN
         ---nuevo el 15/09/2021
         --caso especial para controlar las ORDENES DE RETIRO SMART.

         begin 
           select 'S'
           into lv_es_empleado 
           from nom_empleados 
           where codigo_socio=PN_CODIGO_SOCIO 
           and fecha_salida is null; 
         exception when others then
           lv_es_empleado:='N';
         end;
		-- Abril 2023 asignacion puntos por valores Empleados mitad
         ld_fec_ini_mes:=trunc(PD_FECHA,'MM');
         
         for t in (
              select 
              distinct codigo_socio
              from SIFV_AUDI_TRANSA_WEB_APP APP 
              where codigo_socio=PN_CODIGO_SOCIO
              and trunc(fecha_sistema)=TRUNC(PD_FECHA)
              and servicio in ('ORDEN_RETIRO')                  
         ) loop
              for C IN (
                  select distinct codigo_socio, cedula_beneficiario,
                  (select codigo_sucursal from socios where codigo_socio=tab.codigo_socio) codigo_sucursal
                  from (
                     select W.*, 
                           (SELECT cedula_beneficiario 
                           FROM CAPTA_TRANSA_AUTORIZA_WEB 
                           WHERE TRUNC(FECHA_SISTEMA)=TRUNC(w.fecha_sistema) 
                           AND CODIGO_SOCIO=w.codigo_socio and estado='E'
                           and numero_autorizacion=w.codigo_referencia) AS cedula_beneficiario
                     from SIFV_AUDI_TRANSA_WEB_APP W where servicio='ORDEN_RETIRO'
                     and trunc(fecha_sistema)=TRUNC(PD_FECHA)
                     and codigo_socio=t.codigo_socio    
                     AND ESTADO='N' 
                  ) tab              
              ) loop
                  select count(*)
                  into ln_total_transa_mes
                  from (
                  --
                     select W.*,  
                     (SELECT cedula_beneficiario 
                     FROM CAPTA_TRANSA_AUTORIZA_WEB 
                     WHERE TRUNC(FECHA_SISTEMA)=TRUNC(w.fecha_sistema) 
                     AND CODIGO_SOCIO=w.codigo_socio 
                     and estado='E'
                     and numero_autorizacion=w.codigo_referencia) cedula_beneficiario
                     from SIFV_AUDI_TRANSA_WEB_APP W where servicio='ORDEN_RETIRO'
                     and trunc(fecha_sistema) between ld_fec_ini_mes and trunc(pd_fecha)
                     and codigo_socio=t.codigo_socio                   
                  --
                  ) tab1  where 
                  codigo_socio=c.codigo_socio
                  and cedula_beneficiario=nvl(c.cedula_beneficiario,'.');
                  
                  if ln_total_transa_mes=1 then --usa sola transaccion por retiro smart al mismo beneficiario
                     --verifica si se han realizado mas de 5 ordenes de retiro al mes
                     SELECT count(*)
                     into ln_num_ordenes
                     FROM CAPTA_TRANSA_AUTORIZA_WEB 
                     where trunc(fecha_sistema) between ld_fec_ini_mes and trunc(pd_fecha)
                     AND CODIGO_SOCIO=c.codigo_socio
                     and estado='E';
                     
                     if ln_num_ordenes<5 then --maximo 5 ordenes al mes                       
                         FOR APP IN (                  
                             select codigo_socio,servicio,valor, codigo_referencia, codigo_sucursal, 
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
                                      select tab0.*,
                                      (select codigo_sucursal from socios where codigo_socio=tab0.codigo_socio) codigo_sucursal
                                      from (
                                         select 
                                         NVL((SELECT SUM(MOVI_TOTAL_TRANSA) FROM CAPTA_TRANSACCIONES_TN WHERE CODIGO_MOVIMIENTO=(SELECT nvl(codigo_movimiento,0) from CAPTA_TRANSA_AUTORIZA_WEB where numero_autorizacion=w.CODIGO_REFERENCIA)),0) valor,
                                          W.*, 
                                         (SELECT cedula_beneficiario FROM CAPTA_TRANSA_AUTORIZA_WEB WHERE TRUNC(FECHA_SISTEMA)=TRUNC(w.fecha_sistema) AND CODIGO_SOCIO=w.codigo_socio and estado='E'
                                         and numero_autorizacion=w.codigo_referencia) cedula_beneficiario
                                         from SIFV_AUDI_TRANSA_WEB_APP W where servicio='ORDEN_RETIRO'
                                         and trunc(fecha_sistema)=trunc(pd_fecha)
                                         and codigo_socio=t.codigo_socio   
                                      ) tab0 where 
                                      codigo_socio=c.codigo_socio
                                      and cedula_beneficiario=c.cedula_beneficiario
                                  ) tab
                                where valor >=5
                              ) tab1 where plataforma in ('APP','ANDROID','IOS','WEB')
                              group by codigo_socio,servicio,valor,codigo_referencia,codigo_sucursal 

                         ) LOOP                          
                              --Lv_observaciones:='Asignacion de Puntos por ORDEN DE RETIRO SMART ' || app.total_movimientos || ' transacciones de la fecha: ' || to_char(pd_fecha,'dd/mm/yyyy');
                              Lv_observaciones:='Asignacion Puntos por RETIRO SMART ' || ' valor: ' || app.valor || ' referencia: ' 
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
                                                              12, --PN_CODIGO_INCEN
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
                              AND TRUNC(FECHA_SISTEMA)=TRUNC(PD_FECHA)
                              AND SERVICIO=APP.SERVICIO
                              AND ESTADO='N';                              
                         END LOOP;
                     end if; --ln_num_ordenes<5                  
                  end if; --ln_total_transa_mes=1
                    
              end loop;         
         end loop;
         -- fin ordenes de retiro         
         
    EXCEPTION WHEN OTHERS THEN
         PV_ERROR:='Error General. ' || SQLERRM;
    END P_GENERA_PUNTOS_RET_SMART;  