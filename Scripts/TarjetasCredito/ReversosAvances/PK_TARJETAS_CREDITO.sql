---Declaracion
  --===============================================================
  --===============================================================
  PROCEDURE P_ELIMINA_TABLA_AMORTIZACION_REVERSO_AVANCE(pv_numero_autorizacion  in varchar2,
					                                    pv_id_tarjeta       in varchar2,
					                                    pv_motivo_reverso   in varchar2,
					                                    pn_canal            IN NUMBER,
					                                    pv_error            out varchar2);


----Body
  --===============================================================
  --===============================================================
  PROCEDURE P_ELIMINA_TABLA_AMORTIZACION_REVERSO_AVANCE (pv_numero_autorizacion  in varchar2,
					                                    pv_id_tarjeta       in varchar2,
					                                    pv_motivo_reverso   in varchar2,
					                                    pn_canal            IN NUMBER,
					                                    pv_error            out varchar2)
  IS
  BEGIN
	 --Insertamos en la tabla de auditoria
	INSERT INTO coopcrea.tc_tabla_amortizacion_auditoria (
	    numero_autorizacion,
	    id_numero_tarjeta,
	    num_cuota,
	    valor_cuota,
	    interes,
	    capital,
	    saldo,
	    num_registro,
	    codigo_empresa,
	    codigo_sucursal,
	    codigo_agencia,
	    codigo_usuario,
	    nombre_maquina,
	    fecha_registro,
	    modulo,
	    total,
	    total_interes,
	    valor_solca,
	    fecha_pago,
	    auditoria_descripcion,
	    canal
	)
	    SELECT
	        numero_autorizacion,
	        id_numero_tarjeta,
	        num_cuota,
	        valor_cuota,
	        interes,
	        capital,
	        saldo,
	        num_registro,
	        codigo_empresa,
	        codigo_sucursal,
	        codigo_agencia,
	        codigo_usuario,
	        nombre_maquina,
	        fecha_registro,
	        modulo,
	        total,
	        total_interes,
	        valor_solca,
	        fecha_pago,
	        pv_motivo_reverso,
	        pn_canal
	    FROM
	        coopcrea.tc_tabla_amortizacion
	    WHERE
	            numero_autorizacion = pv_numero_autorizacion
	        AND id_numero_tarjeta = pv_id_tarjeta;
	 
	 --Eliminamos tabla de amoritzacion
	 DELETE FROM coopcrea.tc_tabla_amortizacion
	 WHERE
	        numero_autorizacion = pv_numero_autorizacion
	    AND id_numero_tarjeta = pv_id_tarjeta;
	 
 EXCEPTION WHEN OTHERS THEN
 	pv_error:='Error al eliminar tabla de amortizacion por reverso: ' || sqlerrm;
 END P_ELIMINA_TABLA_AMORTIZACION_REVERSO_AVANCE;


