  PROCEDURE P_DETALLE_TRANSA_AUTORIZADAS(Pn_CodigoSocio             IN  NUMBER,
                                         Pv_Cedula_Beneficiario     IN  VARCHAR2,
                                         C_CONSULTAS                out ref_cursor,
                                         Pv_error                   out varchar2
                                         )
  IS
      lv_texto_encriptado     varchar2(200):=null;
      ln_existe_autoriza      number:=0;
  BEGIN
        
        open C_CONSULTAS for 
        select F_DESENCRIPTA(NUMERO_AUTORIZACION) NUMERO_AUTORIZA_DESENCRIP, tw.*,
        F_NOMBRE_SOCIO(tw.codigo_socio) socio,
        (tw.FECHA_SISTEMA + 1) fhasta,
        (select descripcion from conf_productos
        where codigo_producto=tw.codigo_producto 
        and codigo_act_financiera=tw.codigo_act_financiera) producto
        from CAPTA_TRANSA_AUTORIZA_WEB tw
        where codigo_socio=Pn_CodigoSocio
        and CEDULA_BENEFICIARIO=Pv_Cedula_Beneficiario
        and estado not in ('A','E')
        order by fecha_sistema;        
        
         
  EXCEPTION WHEN OTHERS THEN
      Pv_error:='-PK_SERVICIOS_WEB-' || sqlerrm;
  END P_DETALLE_TRANSA_AUTORIZADAS; 