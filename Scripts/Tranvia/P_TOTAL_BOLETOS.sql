-- Declaracion

PROCEDURE P_TOTAL_BOLETOS( pn_codigoSocio      IN number,
                             Pn_NumeroBoletos  out number,
                             Pv_error             out varchar2); 


-- Cuerpo

PROCEDURE P_TOTAL_BOLETOS( pn_codigoSocio      IN number,
                             Pn_NumeroBoletos  out number,
                             Pv_error          out varchar2)
 IS 
 boletosComprados number := 0;
 BEGIN
 
  SELECT SUM(mtcb.TOTAL_BOLETOS)
	 INTO boletosComprados
	FROM MDT_PAGOSERVICIOS.MDT_TRANVIA_COMPRA_BOLETOS mtcb WHERE CODIGO_SOCIO = pn_codigoSocio 
	AND TRUNC(FECHA_SISTEMA) BETWEEN trunc(to_date('24/05/2023','dd/mm/yyyy')) AND trunc(to_date('25/05/2023','dd/mm/yyyy'));

Pn_NumeroBoletos:=  boletosComprados;

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error en P_TOTAL_BOLETOS al momento de obtener las transacciones.' || sqlerrm;
   
    

  END P_TOTAL_BOLETOS;