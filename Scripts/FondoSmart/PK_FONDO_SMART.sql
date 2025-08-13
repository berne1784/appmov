--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 05-DICIEMBRE-2022
-- Descripcion: Procedimiento para mostar informacion de fondo smart
---------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_FONDO_SMART
*--------------------------------------------------------------------------------------------------------------------------*/


/*----- DECLARACION DEL PROCEDIMIENTO <<P_DATOS_FONDO_SMART>>-----*/

	--===========================================================================
	--=========================================================================== 
  	PROCEDURE P_DATOS_FONDO_SMART(  Pn_Codigo_Socio            in number,
                                    Pn_Numero_Cuenta           in number,
                                    C_DATOS                    out ref_cursor,
                                    Pv_error                   out varchar2);  


/*----- CUERPO DEL PROCEDIMIENTO <<P_DATOS_FONDO_SMART>>-----*/

    --===========================================================================
	--=========================================================================== 
  	PROCEDURE P_DATOS_FONDO_SMART(  Pn_Codigo_Socio            in number,
                                    Pn_Numero_Cuenta           in number,
                                    C_DATOS                    out ref_cursor,
                                    Pv_error                   out varchar2)

    IS
    BEGIN
     open C_DATOS for 
        select 
            cfs.cuen_numero_cuenta_fs,
            cfs.plazo_meses,
            cfs.tasa_interes,
            cfs.fecha_vencimiento,
            cfs.plazo_meses - ROUND (((cfs.fecha_vencimiento -sysdate)/30), 0) AS meses
            from 
            capta_fondo_smart cfs
            where codigo_socio = Pn_Codigo_Socio
            and cuen_numero_cuenta_fs = Pn_Numero_Cuenta ;
    END P_DATOS_FONDO_SMART; 

