--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 09/11/2022
-- Descripcion: Procedimiento para listar movimientos de billetera movil
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_BILLETERA_ELECTRONICA 
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTO */

 	--========================================================================== 
	--===========================================================================

	PROCEDURE P_MOVIMIENTOS_BILLETERA(
	 							 Pn_Codigo_Empresa     in number,
                                 Pn_codigo_moneda      in number,
                                 Pn_Codigo_tipo_Cli    in number,
                                 Pn_codigo_producto    in number,
                                 Pn_Cuen_numero_Cuenta in number,
                                 Pd_FechaInicio        in date,
                                 Pd_FechaFin           in date,
                                 C_Momvimientos        out ref_cursor,
								 Pv_error 			out varchar2);





	/*----- CUERPO DEL PROCEDIMIENTO -----*/ 


    	--===========================================================================
	--===========================================================================

PROCEDURE P_MOVIMIENTOS_BILLETERA(
	 							 Pn_Codigo_Empresa     in number,
                                 Pn_codigo_moneda      in number,
                                 Pn_Codigo_tipo_Cli    in number,
                                 Pn_codigo_producto    in number,
                                 Pn_Cuen_numero_Cuenta in number,
                                 Pd_FechaInicio        in date,
                                 Pd_FechaFin           in date,
                                 C_Momvimientos        out ref_cursor,
								 Pv_error 			out varchar2)
	IS
		 ln_ultimos_dias  number:=0;
	BEGIN
		--valida la fecha inicial de la consulta
	    ln_ultimos_dias:=trunc(pd_fechafin)-trunc(pd_fechainicio);
	    
	   if ln_ultimos_dias>366 then 
	      Pv_error:='Solo se puede consultar los ultimos doce meses..'; 
	      return;
    	end if;  
	    
	   open C_Momvimientos FOR
	   SELECT to_char(trunc(MOVI_FECHA_TRANSA),'dd/mm/yyyy') AS FECHA_TRANSA,
 		  CODIGOTRANSACCION AS CODIGO_TRANSACCION,
          (SELECT DESCRIPCION FROM CONF_TRANSACCIONES_TN CF
          WHERE CF.CODIGO_TRANSACCION = CODIGOTRANSACCION
          AND   CF.CODIGO_PRODUCTO =    CODIGOPRODUCTO
          AND   CF.CODIGO_MONEDA =      CODIGOMONEDA
          AND   CF.CODIGO_EMPRESA =     CODIGOEMPRESA
          AND   CF.CODIGO_TIPO_CLI =    CODIGOTIPOCLI)AS TRANSACCION,
          CODIGOCONCEPTO AS CODIGO_CONCEPTO,
          (SELECT DESCRIPCION FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
          WHERE CODIGO_CONCEPTO = CODIGOCONCEPTO
          AND   CODIGO_TRANSACCION =CODIGOTRANSACCION
          AND   CODIGO_PRODUCTO = CODIGOPRODUCTO
          AND   CODIGO_MONEDA = CODIGOMONEDA
          AND   CODIGO_EMPRESA = CODIGOEMPRESA
          AND   DESCRIPCION LIKE '%PAGO BILLETERA%'
          AND   CODIGO_TIPO_CLI = CODIGOTIPOCLI) AS CONCEPTO,
          ABREVIADO,EFECTIVO_INGRESO,CHEQUE_INGRESO,EFECTIVO_EGRESO,CHEQUE_EGRESO,
          (nvl(EFECTIVO_INGRESO,0) + nvl(CHEQUE_INGRESO,0)) -(nvl(EFECTIVO_EGRESO,0) +nvl(CHEQUE_EGRESO,0))AS TOTAL ,
          SALDO_TRANSA AS SALDO,movi_observac AS OBSERVACIONES,MOVI_FECHA_SISTEMA AS FECHA_SISTEMA,
          (SELECT (USU_NOMBRES||' '||USU_APELLIDOS) FROM SIFV_USUARIOS_SISTEMA
          WHERE CODIGO_USUARIO=CODIGOUSUARIO)AS USUARIO,
          TERMINAL, Num_Movimiento, Comprobante,
          (SELECT DESCRIPCION FROM SIFV_AGENCIAS
          WHERE CODIGO_AGENCIA=CODIGOAGENCIA
          AND CODIGO_SUCURSAL=CODIGOSUCURSAL
          AND CODIGO_EMPRESA=CODIGOEMPRESA)
          AS AGENCIA_ELAB_TRANSA,
          nvl(EFECTIVO_INGRESO,0) + nvl(CHEQUE_INGRESO,0) as deposito,
          nvl(EFECTIVO_EGRESO,0) + nvl(CHEQUE_EGRESO,0) as retiro
          FROM
    	(select MOVI_FECHA_TRANSA,abreviado,
            CASE WHEN DEB_CRE='C' THEN MOVI_TOTAL_EFEC ELSE 0 END  AS EFECTIVO_INGRESO,
            CASE WHEN DEB_CRE='C' THEN MOVI_TOTAL_cheq ELSE 0 END  AS CHEQUE_INGRESO,
            CASE WHEN DEB_CRE='D' THEN MOVI_TOTAL_EFEC ELSE 0 END  AS EFECTIVO_EGRESO,
            CASE WHEN DEB_CRE='D' THEN MOVI_TOTAL_cheq ELSE 0 END  AS CHEQUE_EGRESO,
            SALDO_TRANSA,movi_observac,TN.CODIGO_TRANSACCION AS CODIGOTRANSACCION,
            CODIGO_PRODUCTO AS CODIGOPRODUCTO,CODIGO_MONEDA AS CODIGOMONEDA ,
            CODIGO_EMPRESA AS CODIGOEMPRESA,CODIGO_TIPO_CLI AS CODIGOTIPOCLI,
            CODIGO_CONCEPTO AS CODIGOCONCEPTO,MOVI_FECHA_SISTEMA,CODIGO_USUARIO AS CODIGOUSUARIO,
            CODIGO_AGENCIA AS CODIGOAGENCIA, CODIGO_SUCURSAL AS CODIGOSUCURSAL
            ,CODIGO_MAQUINA AS TERMINAL,
            codigo_movimiento as  Num_Movimiento,
            movi_numero_comprob as Comprobante
      FROM CAPTA_TRANSACCIONES_TN TN
            WHERE cuen_numero_cuenta = Pn_Cuen_numero_Cuenta
            AND    codigo_empresa = Pn_Codigo_Empresa
            AND   codigo_producto = Pn_Codigo_Producto
            AND   codigo_moneda = Pn_Codigo_Moneda
            AND   abreviado like '%BILL%'
            and trunc(movi_fecha_transa)>=trunc(Pd_FechaInicio)
            and trunc(movi_fecha_transa)<=trunc(Pd_FechaFin)
            order by MOVI_FECHA_sistema desc,codigo_movimiento desc,ABREVIADO desc);
            
	END P_MOVIMIENTOS_BILLETERA;
  