CREATE OR REPLACE PACKAGE MDT_PAGOSERVICIOS.PK_MDT_PAGOPROGRAMADO
AS
TYPE ref_cursor IS REF CURSOR;
-- Package header
 --===========================================================================
--Descripcion: Consulta categorias que se encuentran en el EXTREME MEDIATOR
 --===========================================================================    
   PROCEDURE p_consulta_categorias (
       c_datos  OUT ref_cursor,
       pv_error OUT VARCHAR2
   ); 
 --===========================================================================
 -- Descripción: Lista los servicios al momento de seleccionar la categoria que se encuentren dentro del EXTREME MEDIATOR
 --===========================================================================    
    PROCEDURE p_consulta_servicios_pagos (
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );
    
 --===========================================================================
 -- Descripción: Grabar los contratos de pagos programados
 --===========================================================================        
PROCEDURE P_GRABAR_CONTRATO(pn_codigo_socio IN NUMBER,
							pv_forma_pago			IN VARCHAR2,
							pv_cuenta_tarjeta_debito		IN VARCHAR2,
							pn_categoria			IN NUMBER,
							pn_servicio				IN NUMBER,
							pn_empresa				IN NUMBER,
							pv_referencia_pago		IN VARCHAR2,
							pv_descripcion			IN VARCHAR2,
							pd_finicio				IN DATE,
							pd_ffinal				IN DATE,
							pn_contrato_indefinido 	IN NUMBER,
							pv_estado				IN VARCHAR2,
							pv_email_notificador	IN VARCHAR2,
							pv_tipo_referencia		IN VARCHAR2,
							pn_id_canal				IN NUMBER,
							pn_cuenta_tarjeta		IN VARCHAR2,
							pv_nombre_servicio IN VARCHAR2,
							pv_id_servicio			IN VARCHAR2,
							PV_CEDULA_SOCIO         IN VARCHAR2,
        					PV_UUID_DISPOSITIVO  	IN NVARCHAR2,
        					PV_PLATAFORMA_DISPOSITIVO IN NVARCHAR2,
        					PV_LATITUD            	IN NVARCHAR2,
        					PV_LONGITUD        		IN NVARCHAR2,
        					PV_IP_DISPOSITIVO    	IN NVARCHAR2,
        					PV_ESTADOPP             	IN NVARCHAR2,
        					PN_CODIGO_CONTRATO      IN NUMBER,
        					PV_OBSERVACIONES      	IN NVARCHAR2,
                            pv_error 				OUT VARCHAR2);    
									
 --===================================================================================
 -- Descripción: Verificar clave en contrato
 --===================================================================================
PROCEDURE P_EXISTE_CONTRATO(pv_referencia	IN VARCHAR2,
							pv_codCategoria	IN VARCHAR2,
							pv_codServicio	IN VARCHAR2,
							pv_codEmpresa	IN VARCHAR2,
							pv_existe		OUT VARCHAR2,
							pv_error 		OUT VARCHAR2);						
						
--===========================================================================
--Descripcion: Listar convenios programados por usuario
--=========================================================================== 

    PROCEDURE p_listar_convenios(pv_codigoSocio	IN VARCHAR2,
							        c_datos  OUT ref_cursor,
							        pv_error OUT VARCHAR2) ;						
							       
 --===========================================================================
   --Descripcion: Cancelar un contrato programado
 --=========================================================================== 
   
PROCEDURE P_CANCELA_CONTRATO(pv_codigo_contrato	IN VARCHAR2,
							pv_error 		OUT VARCHAR2);							
						
 --===========================================================================
--Descripcion: Listar historial de pagos dentro de un rango
 --=========================================================================== 
   
PROCEDURE P_HISTORIAL_PAGOS(pv_codigoSocio	IN VARCHAR2,
							pv_empresa 		IN VARCHAR2,
							pv_categoria	IN VARCHAR2,
							pv_servicio		IN VARCHAR2,
							pv_finicio		IN VARCHAR2,
							pv_ffinal		IN VARCHAR2,
							c_datos  		OUT ref_cursor,
							pv_error 		OUT VARCHAR2);
						
						
--===========================================================================
--Descripcion: Información de un pago programado
--=========================================================================== 
 
    PROCEDURE p_info_contrato(pv_codigo_contrato	IN VARCHAR2,
							        c_datos  OUT ref_cursor,
							        pv_error OUT VARCHAR2); 				
							 
--===========================================================================
--Descripcion: Encera el estado = 0, para realizar el pago en el siguiente mes 
--=========================================================================== 

    PROCEDURE p_reset_estado_pago_batch (pn_codigo_pago    	IN NUMBER,
    									  pn_codigo_contrato	IN NUMBER,
							              pv_error OUT VARCHAR2); 			
							      							      
--===========================================================================
-- Descripcion: Contrato de Pagos Programados
--===========================================================================   
							             
PROCEDURE p_contrato_pp (
        pv_categoria IN VARCHAR2,
        pv_servicio IN VARCHAR2,
        pv_referencia IN VARCHAR2,
        pv_cuentaTarjeta IN VARCHAR2,
        pv_id_forma_pago IN VARCHAR2,
        pv_fecha_fin IN VARCHAR2,
		pn_codigo_socio   IN NUMBER,
		pn_canal   IN NUMBER,
        c_contrato        OUT ref_cursor,
        pv_error          OUT VARCHAR2
    ); 							             
END PK_MDT_PAGOPROGRAMADO;