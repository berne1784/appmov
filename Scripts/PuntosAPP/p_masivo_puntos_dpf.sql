-- Para ejecutar masivos de DPF
DECLARE
	Pv_CodigoError        varchar2(200):=null;
    lv_es_empleado          varchar2(1):='N';
    Lv_observaciones        varchar2(1000):=null;
    Lv_accion               varchar2(10):=null;
    Ln_codigo_movi          number:=0;
    ld_fec_ini_mes          date:=null;
    ln_total_transa_mes     number:=0;
    ln_total_puntos         number:=0;
    pv_error               varchar2(1000):=null;
    pv_mensaje               varchar2(1000):=null;
BEGIN
	FOR APP IN (
  	 SELECT
		ccd.CODIGO_PLAZO,
		ccd.CODIGO_SOCIO,
		ccd.CODIGO_SUCURSAL,
		ccd.DIASPLAZO,
		ccd.CAPITAL,
		ccd.TASA_INTERES,
		ccd.CODIGO_MOVIMIENTO,
		ccd.TOTAL,
		ccd.ESTADO,
		ccd.FECHA_CAPTACION,
		ccd.FECHA_VENCIMIENTO,
		ccd.NUMERO_CERTIFICADO,
		ccd.FECHA_SISTEMA,
		sat.ACREDITA,
		   case
		        when ccd.CAPITAL between 5 and 100 then 0.5
		        when ccd.CAPITAL between 100.01 and 1000 then 1
		        when ccd.CAPITAL between 1000.01 and 10000 then 1.5
		        when ccd.CAPITAL between 10000.01 and 20000 then 2
		        when ccd.CAPITAL between 20000.01 and 999999 then 2.5 else 0
		    End as total_puntos
		FROM coopcrea.capta_certificados_deposito ccd
		JOIN coopcrea.capta_cuentas_cert_deposito sat
		ON ccd.CODIGO_PLAZO = sat.CODIGO_PLAZO
	WHERE  ccd.FECHA_SISTEMA >TO_DATE('07/12/2022')
		AND ccd.ESTADO in ('C', 'P')
		AND ACREDITA = 1
	and ccd.CODIGO_USUARIO = 3
		 order by FECHA_CAPTACION desc)
		LOOP
			-- mensaje de es empleado
			begin 
	           	select 'S'
    	       		into lv_es_empleado 
        	   	from nom_empleados 
           		where codigo_socio=APP.CODIGO_SOCIO 
	           	and fecha_salida is null; 
         	   exception when others then
     	      			lv_es_empleado:='N';
         	end;
         	-- fin validacion de empleado
         	
         	 Lv_observaciones:='Regulacion de asignacion Puntos por: DPF_SMART valor: ' || app.CAPITAL || ' referencia: ' 
              || app.CODIGO_PLAZO || ' fecha: ' || to_char(app.FECHA_CAPTACION,'dd/mm/yyyy') || ' Empl: ' || lv_es_empleado; 
              
           
              ln_total_puntos := APP.total_puntos;
              
              
              Lv_accion:='GRABAR';
              if ln_total_puntos > 0 then 
                  PK_INCENTIVOS.P_MANT_TRANSA(Lv_accion, --PV_ACCION 
                                              APP.CODIGO_SOCIO, -- PN_CODIGO_SOCIO
                                              10, --PN_CODIGO_INCEN
                                              trim(substr(app.CODIGO_PLAZO,1,30)), --'PROC.AUTO', --PV_NUM_COMPRO
                                              sysdate, --PD_FECHA_TRANSA
                                              'I', --PV_INGRESO_EGRESO
                                              ln_total_puntos, -- PN_TOTAL_TRANSACCION
                                              Lv_observaciones, --PV_OBERVACIONES
                                              1, --PN_CODIGO_EMPRESA 
                                              app.CODIGO_SUCURSAL, -- PN_CODIGO_SUCURSAL
                                              3, --PN_CODIGO_USUARIO  
                                              'SERVER', --PV_CODIGO_MAQUINA
                                              0, --        IN NUMBER,
                                              null, --PN_USUARIO_ELIMINA
                                              null, --PD_FECHA_ELIMINA
                                              'N', --PV_MOVI_ESTADO
                                              0, --PN_CODIGO_OBSEQUIO
                                              APP.CODIGO_MOVIMIENTO, --PN_CODIGO_MOVI                 
                                              pv_mensaje, --PV_MENSAJE 
                                              PV_ERROR
                                              );
                                 if pv_error is not null then
                                    pv_error:='T1. Socio: ' || APP.CODIGO_SOCIO || ' Observ : ' || Lv_observaciones || ' ' || pv_error;
                                    return;
                                 end if;
              end if;
	END LOOP ;
		          
   EXCEPTION WHEN OTHERS THEN
       Pv_CodigoError:='ERROR.....' ||sqlerrm;	
END;	