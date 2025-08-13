 PROCEDURE P_VALIDA_CUENTA2(PN_CUEN_NUMERO_CUENTA    IN VARCHAR2, 
                            PN_CODIGO_PRODUCTO       IN NUMBER,
                            C_CONSULTAS              out ref_cursor,
                            PV_ERROR                 out varchar2)
      IS
      Ln_existe             number:=0;
      Ln_cuen_numero_cuenta number(10):= 0;
       BEGIN   
         
        select count(*)
              into ln_existe
              from capta_cuentas_socios cap
              INNER JOIN SOCIOS s
              ON s.CODIGO_SOCIO = cap.CODIGO_SOCIO
              where s.MCLI_NUMERO_ID LIKE UPPER(PN_CUEN_NUMERO_CUENTA)
              and cap.codigo_producto=PN_CODIGO_PRODUCTO
              and cap.codigo_estado not in (2);

              if ln_existe<> 0 then
                  OPEN C_CONSULTAS FOR
                  SELECT C.*,
                  S.MCLI_NUMERO_ID,
                  CASE WHEN s.sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
                  else mcli_razon_social end socio,
                  (select descripcion from conf_productos where codigo_producto=c.codigo_producto and codigo_act_financiera=1) Nombre_producto,
                  s.email
                  FROM CAPTA_CUENTAS_SOCIOS C,
                  SOCIOS S,
                  CONF_PRODUCTOS_TRANSA_WEB pw
                  WHERE S.MCLI_NUMERO_ID LIKE UPPER(PN_CUEN_NUMERO_CUENTA)
                  and C.codigo_producto=PN_CODIGO_PRODUCTO
                  AND C.CODIGO_SOCIO=S.CODIGO_SOCIO
                  AND C.CODIGO_ESTADO not in (2)
                  and pw.codigo_producto=c.codigo_producto
	     	  	  and pw.tipo='O'  --T=TRANSFERENCIAS, R=RETIRO
	    		  AND NVL(C.TIPO_CUENTA,'PR')=case when pw.tipo='O' then nvl(c.tipo_cuenta,'PR') else 'PR' end;
	    		 
                  RETURN;
              end if;
           
       SELECT TO_NUMBER(
      					CASE WHEN REGEXP_LIKE(PN_CUEN_NUMERO_CUENTA, '[0-9]+') 
      					THEN REPLACE(PN_CUEN_NUMERO_CUENTA, '[0-9]+')
             			ELSE '0'
        			    END)
               into Ln_cuen_numero_cuenta 
               FROM DUAL;
     
      select count(*)
      into ln_existe 
      from capta_cuentas_socios
      where cuen_numero_cuenta=Ln_cuen_numero_cuenta
      and codigo_producto=PN_CODIGO_PRODUCTO
      and codigo_estado not in (2);
      
      if ln_existe=0 then
         pv_error:='Cuenta o numero de cedula no existe..';
      else
          OPEN C_CONSULTAS FOR
          SELECT C.*,
          S.MCLI_NUMERO_ID, 
          CASE WHEN s.sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
          else mcli_razon_social end socio,
          (select descripcion from conf_productos where codigo_producto=c.codigo_producto and codigo_act_financiera=1) Nombre_producto,
          s.email
          FROM CAPTA_CUENTAS_SOCIOS C, 
          SOCIOS S
          WHERE cuen_numero_cuenta=Ln_cuen_numero_cuenta
          and codigo_producto=PN_CODIGO_PRODUCTO 
          AND C.CODIGO_ESTADO not in (2)
          AND C.CODIGO_SOCIO=S.CODIGO_SOCIO;
      end if;
      
  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:='-PK_SERVICIOS_WEB.P_VALIDA_CUENTA- Error al validar la cuenta del socio. ' || sqlerrm;
  END P_VALIDA_CUENTA2;