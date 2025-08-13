--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 29-12-2022
-- Descripcion: procedimientos para APP Crea Movil flujo de pago Agil
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL
*--------------------------------------------------------------------------------------------------------------------------*/


    /*----- DECLARACION DEL PROCEDIMIENTO -----*/


  --===========================================================================
  --===========================================================================  
  
    PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_APP(
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );


    /*----- CUERPO DEL PROCEDIMIENTO-----*/

    --===========================================================================
    --===========================================================================  
  
   PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_APP (
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
        SELECT  
            case when lp.id_grupo = 3 then lp.nombre||'-'||sc.descripcion else lp.nombre end as nombre, 
            lp.tipo_pago, 
            sc.descripcion, 
            lp.codigo_ref1, 
            lp.codigo_ref2, 
            lp.nombre_referencia, 
            lp.id_entidad,
            lp.id,
            case when lp.tipo_pago='a' then 
                    (select distinct(ag.codigo_servicio_pago_agil) from MDT_PAGOSERVICIOS.mdt_servicios_pago_agil ag where ag.id_servicio_empresa=lp.id) 
                else 0 end  as pago_agil
            FROM mdt_pagoservicios.lista_servicios_pagos lp 
            INNER JOIN coopcrea.sifv_ciudades sc ON lp.id_ciudad = sc.codigo_ciudad
            AND lp.id_pais = sc.codigo_pais
            AND lp.id_provincia = sc.codigo_provincia
            WHERE lp.id_grupo = pv_grupo AND lp.estado = 1
            ORDER BY sc.descripcion, lp.nombre ASC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Pagos para APP Crea Movil. ' || sqlerrm;        
    END P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_APP;
