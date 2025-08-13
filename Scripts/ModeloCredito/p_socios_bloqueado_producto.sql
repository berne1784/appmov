
-- SP para identificar bloqueos de socio PK_PK_SERVICIOS_WEB2
 
-- Declaracion


  --===========================================================================
  --===========================================================================
    PROCEDURE p_socios_bloqueado_producto (
        pn_codigo_empresa  IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pn_codigo_socio    IN VARCHAR2,
        pv_es_bloqueado    OUT VARCHAR2,
        pv_error           OUT VARCHAR2
    );

   -- Cuerpo

	--===========================================================================
    --===========================================================================
    PROCEDURE p_socios_bloqueado_producto (
        pn_codigo_empresa  IN NUMBER,
        pn_codigo_producto IN NUMBER,
        pn_codigo_socio    IN VARCHAR2,
        pv_es_bloqueado    OUT VARCHAR2,
        pv_error           OUT VARCHAR2
    ) IS
        ln_es_bloqueado NUMBER := 0;
    BEGIN
        pv_es_bloqueado := 'S';
        SELECT
            COUNT(*)
        INTO ln_es_bloqueado
        FROM
            coopcrea.analisis_socios_bloqueados b
        WHERE
                b.codigo_socio = pn_codigo_socio
            AND b.estado = 'A'
            AND codigo_empresa = pn_codigo_empresa
            AND codigo_producto = pn_codigo_producto;

        IF ln_es_bloqueado > 0 THEN
            pv_es_bloqueado := 'S';
        ELSE
            pv_es_bloqueado := 'N';
        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al momento de obtener los datos del Socio ' || sqlerrm;
            pv_es_bloqueado := 'S';
            RETURN;
    END p_socios_bloqueado_producto;