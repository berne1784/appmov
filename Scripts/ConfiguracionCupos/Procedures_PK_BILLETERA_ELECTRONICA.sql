--------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-OCTUBRE-2023
-- Descripcion: Ejecución de Procedimientos, consulta y registro de CUPOS
---------------------------------------

/*----------------------------------------------------------------------------------------------------------------------
        		 CREAR DE PROCEDIMIENTOS EN PK_SERVICIOS_WEB2
*---------------------------------------------------------------------------------------------------------------------*/


/************************************************************************************/
/*------------------------- DECLARACION DEL PROCEDIMIENTOS -------------------------*/
/************************************************************************************/



--===================================================
-- Configuracion de beneficios
--===================================================
PROCEDURE P_OBTENER_BENEFICIO (PN_CODIGO_INSTITUCION        NUMBER,
                               PN_CODIGO_SUCURSAL           NUMBER,
                               C_DATOS  		          OUT ref_cursor,
                               PV_ERROR                  OUT VARCHAR2);

        
        

/*********************************************************************/
/*-------------------- CUERPO DEL PROCEDIMIENTOS --------------------*/
/*********************************************************************/



--===================================================
-- Configuracion de beneficios
-- Fecha Creacion: 22/09/2023
--===================================================

PROCEDURE P_OBTENER_BENEFICIO (PN_CODIGO_INSTITUCION        NUMBER,
                             PN_CODIGO_SUCURSAL           NUMBER,
                             C_DATOS  		          OUT ref_cursor,
                             PV_ERROR                  OUT VARCHAR2)
  IS
  BEGIN
      OPEN C_DATOS FOR
          SELECT DESCRIPCION FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO CBIFB
              WHERE CBIFB.CODIGO_INSTITUCION = PN_CODIGO_INSTITUCION
                AND CBIFB.CODIGO_SUCURSAL = PN_CODIGO_SUCURSAL
                AND CBIFB.FHASTA >= SYSDATE
                AND ROWNUM = 1
              ORDER BY CBIFB.ID DESC;
EXCEPTION WHEN OTHERS THEN
  PV_ERROR:='Error al obtener el numero de trx' || sqlerrm;
END P_OBTENER_BENEFICIO;