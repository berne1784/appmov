--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 14-06-2023
-- Descripcion: Procedimientos para APP Crea Movil flujo de pago Agil V2
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL
*--------------------------------------------------------------------------------------------------------------------------*/


    /*----- DECLARACION DEL PROCEDIMIENTO -----*/


  --===========================================================================
    --Descripcion: Obtiene un codigo de servicio de pago agil
  --===========================================================================
  
    PROCEDURE P_OBTIENE_SERVICIOS_PAGO_AGIL_APPWEB( pn_codigo       in number,                                    
                                                    c_datos         out ref_cursor,
                                                    pv_error        out varchar2);


    /*----- CUERPO DEL PROCEDIMIENTO-----*/

    --===========================================================================
    --Descripcion: Obtiene servicio de pago agil segun el listado de pago. 
  --===========================================================================
  
   PROCEDURE P_OBTIENE_SERVICIOS_PAGO_AGIL_APPWEB(  pn_codigo       in number,                                    
                                                    c_datos         out ref_cursor,
                                                    pv_error        out varchar2) 
    IS
        
    BEGIN
        
        OPEN c_datos for
        select lp.ID, pg.SERVICIO_NOMBRE,  pg.codigo_servicio_pago_agil, lp.TIPO_PAGO_REFERENCIA, 
        lp.nombre, lp.id_grupo, lp.tipo_pago, pg.codigo_servicio_pago_agil         
        from MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS lp
        inner join MDT_PAGOSERVICIOS.mdt_servicios_pago_agil pg
        on lp.id = pg.id_servicio_empresa
        where pg.tipo_canal = 'D' and 
        pg.id_servicio_empresa = pn_codigo;
                
        
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Empresa Pago Agil. ' || sqlerrm;
    END P_OBTIENE_SERVICIOS_PAGO_AGIL_APPWEB;
