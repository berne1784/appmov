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
		chm.CODIGO_AHORRO_MOVIL, 
		chm.CODIGO_SOCIO AS MENOR_EDAD,
		ccs.COD_MENOR_EDAD AS REPRESENTANTE,
		chm.CUEN_NUMERO_CUENTA,
		chm.CAPITAL,
		chm.COD_MOVIMIENTO_DEB,
		chm.FECHA_CAPTACION,
		chm.FECHA_VENCIMIENTO,
		chm.CODIGO_SUCURSAL,
		case
				        when chm.CAPITAL between 5 and 100 then 0.5
				        when chm.CAPITAL between 100.01 and 1000 then 1
				        when chm.CAPITAL between 1000.01 and 10000 then 1.5
				        when chm.CAPITAL between 10000.01 and 20000 then 2
				        when chm.CAPITAL between 20000.01 and 999999 then 2.5 else 0
				    End as total_puntos
		FROM COOPCREA.CAPTA_AHORRO_MOVIL chm 
		JOIN COOPCREA.CAPTA_CUENTAS_SOCIOS ccs 
		ON ccs.CUEN_NUMERO_CUENTA  = chm.CUEN_NUMERO_CUENTA
		WHERE chm.FECHA_CAPTACION > TO_DATE('22/12/2022')
		AND ccs.CODIGO_SOCIO = chm.CODIGO_SOCIO
		AND ccs.CODIGO_PRODUCTO  = 1
		AND nvl(ccs.COD_MENOR_EDAD,0) <> 0
  		)
		LOOP
			-- mensaje de es empleado
			begin
	           	select 'S'
    	       		into lv_es_empleado
        	   	from nom_empleados
           		where codigo_socio=APP.REPRESENTANTE
	           	and fecha_salida is null;
         	   exception when others then
     	      			lv_es_empleado:='N';
         	end;
         	-- fin validacion de empleado

         	 Lv_observaciones:='Regulacion de asignacion Puntos por: AHORRO_SMART valor: ' || app.CAPITAL || ' referencia: '
              || app.CODIGO_AHORRO_MOVIL || ' fecha: ' || to_char(app.FECHA_CAPTACION,'dd/mm/yyyy') || ' Empl: ' || lv_es_empleado;


              ln_total_puntos := APP.total_puntos;


              Lv_accion:='GRABAR';
              if ln_total_puntos > 0 then
                  PK_INCENTIVOS.P_MANT_TRANSA(Lv_accion, --PV_ACCION
                                              APP.REPRESENTANTE, -- PN_CODIGO_SOCIO
                                              10, --PN_CODIGO_INCEN
                                              trim(substr(app.CODIGO_AHORRO_MOVIL,1,30)), --'PROC.AUTO', --PV_NUM_COMPRO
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
                                              APP.COD_MOVIMIENTO_DEB, --PN_CODIGO_MOVI
                                              pv_mensaje, --PV_MENSAJE
                                              PV_ERROR
                                              );
                                 if pv_error is not null then
                                    pv_error:='T1. Socio: ' || APP.REPRESENTANTE || ' Observ : ' || Lv_observaciones || ' ' || pv_error;
                                    return;
                                 end if;
              end if;
	END LOOP ;

   EXCEPTION WHEN OTHERS THEN
       Pv_CodigoError:='ERROR.....' ||sqlerrm;
END;