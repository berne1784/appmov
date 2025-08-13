


 --===========================================================================
 --Descripcion: Obtiene codigo transaccion y concepto para incentivos
 --===========================================================================
 PROCEDURE P_INFO_INCENTIVOS(pn_codigo_ip     in number,  
							 pn_codConfigura  in number,   
                             C_DATOS          out ref_cursor,
                             pv_error         out  varchar2) 
  IS
  BEGIN 
      OPEN C_DATOS FOR
         SELECT msc.CODIGO_PRODUCTO, msc.CODIGO_TRANSACCION, msc.CODIGO_CONCEPTO, 
         msc.COD_CONFIGURACION, mconf.DESCRIPCION 
         FROM MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE msc,
         MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES mconf
			WHERE msc.COD_CONFIGURACION = mconf.COD_CONFIGURACION 
			AND msc.COD_CONFIGURACION = pn_codConfigura
			AND msc.ID_ENTIDAD = pn_codigo_ip;	       
         
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_INFO_INCENTIVOS; 
  
  
 --===========================================================================
 --Descripcion: Obtiene codigo transaccion y concepto para incentivos
 --===========================================================================
 PROCEDURE P_INFO_INCENTIVOS(pn_codigo_ip  in number,    
							 pn_codConfigura  in number,
                                C_DATOS       out ref_cursor,
                                pv_error      out  varchar2);         