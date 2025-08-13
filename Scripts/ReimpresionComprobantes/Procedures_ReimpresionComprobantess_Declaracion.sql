CREATE OR REPLACE PACKAGE coopcrea.pk_reimpresion_comprobantes AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 26-08-2022
    TYPE ref_cursor IS REF CURSOR;

  --===========================================================================
  --=========================================================================== 
    PROCEDURE p_consulta_tipo_comprobantes (
        pv_tipo_busqueda IN VARCHAR2,
        pn_filtro        IN NUMBER,
        c_datos          OUT ref_cursor,
        pv_error         OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_categorias (
        c_datos  OUT ref_cursor,
        pv_error OUT VARCHAR2
    );
    
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_servicios_pagos (
        pv_grupo     IN VARCHAR2,
        pv_tipo_pago IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );
    
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_pagos_socio (
        pn_entidad         IN NUMBER,
        pn_codigo_socio    IN NUMBER,
        pn_codigo_empresa  IN NUMBER,
        pv_finicio         IN VARCHAR2,
        pv_ffinal          IN VARCHAR2,
        pv_filtro_servicio IN VARCHAR2,
        c_datos            OUT ref_cursor,
        pv_error           OUT VARCHAR2
    );
    
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_transferencias_socio (
        pn_codigo_socio IN NUMBER,
        pv_finicio      IN VARCHAR2,
        pv_ffinal       IN VARCHAR2,
        c_datos         OUT ref_cursor,
        pv_error        OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_pagos_facilito (
        pv_id_producto    IN VARCHAR2,
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );
    
  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_pagos_mcuenca_emov (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        pn_entidad        IN NUMBER,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_pagos_centro_sur (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_pagos_agua_banios (
        pn_codigo_socio   IN NUMBER,
        pn_codigo_empresa IN NUMBER,
        pv_finicio        IN VARCHAR2,
        pv_ffinal         IN VARCHAR2,
        c_datos           OUT ref_cursor,
        pv_error          OUT VARCHAR2
	);

  /*************  Generar comprobantes PDF  ***************/

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_transferencias_interna (
        pn_codigo_socio      IN NUMBER,
        pn_codigo_movimiento IN NUMBER,
        c_datos              OUT ref_cursor,
        pv_error             OUT VARCHAR2
	);

  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_transferencias_externa_pd (
        pn_codigo_socio      IN NUMBER,
        pn_codigo_movimiento IN NUMBER,
        c_datos              OUT ref_cursor,
        pv_error             OUT VARCHAR2
	);


  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_transferencias_externa_spi (
        pn_codigo_socio      IN NUMBER,
        pn_codigo_movimiento IN NUMBER,
        c_datos              OUT ref_cursor,
        pv_error             OUT VARCHAR2
	);


  --===========================================================================
  --===========================================================================    
    PROCEDURE p_consulta_transferencias_billetera (
        pn_codigo_socio      IN NUMBER,
        pn_codigo_movimiento IN NUMBER,
        c_datos              OUT ref_cursor,
        pv_error             OUT VARCHAR2
	);

END pk_reimpresion_comprobantes;