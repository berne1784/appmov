/********  Parametrizacion nuevo menu en PAGOS - APP  ***********/
INSERT INTO mdt_pagoservicios.categorias_servicios_pagos (
    codigo_categoria,
    tipo,
    nombre,
    descripcion,
    icono,
    route,
    estilos,
    favorito,
    titulo,
    codigo_servicio,
    titulo_referencia,
    placeholder_referencia,
    estado
) VALUES (
    (select nvl(max(codigo_categoria), 0)+1 from mdt_pagoservicios.categorias_servicios_pagos),
    'Recaudaciones Varias',
    'Recaudaciones Varias',
    'Pago de pensiones, busetas, internet y cable',
    './assets/icons/pagos/Grupos/PAGOSVARIOS.svg',
    '/tabs/pagos/pagos-convenios',
    'aguapotable',
    'icononofavortio',
    null,
    null,
    'Número de identificación',
    'Ej. 0987815223',
    'A'
);

/******************************************************************************
        AGREGAR PROCEDIMIENTO EN COOPCREA.PK_RECAUDACION_INSTITUCIONES
******************************************************************************/     
   --================================================================================
   --================================================================================
   ---Declaracion
    PROCEDURE p_guarda_recaudacion_app_web (
        pn_codigo_institucion      IN NUMBER,
        pn_codigo_movimiento       IN NUMBER,
        pn_numero_carga            IN NUMBER,
        pv_codigo_persona          IN VARCHAR2,
        pd_fecha_recaudacion       IN DATE,
        pn_codigo_sucursal_recauda IN NUMBER,
        pn_codigo_usuario_recauda  IN NUMBER,
        pv_cedula_realiza_transa   IN VARCHAR2,
        pv_persona_realiza_transa  IN VARCHAR2,
        pn_valor_cancela           IN NUMBER,
        pv_observaciones_recauda   IN VARCHAR2,
        pv_terminal                IN VARCHAR2,
        pn_numero_comprobante      IN VARCHAR2,
        pn_codigo_canal            IN NUMBER,
        pv_error                   OUT VARCHAR2 -- ERROR QUE DEVUELVE EL PAQUETE
    );

   --================================================================================
   --================================================================================
   -------Body
    PROCEDURE p_guarda_recaudacion_app_web (
        pn_codigo_institucion      IN NUMBER,
        pn_codigo_movimiento       IN NUMBER,
        pn_numero_carga            IN NUMBER,
        pv_codigo_persona          IN VARCHAR2,
        pd_fecha_recaudacion       IN DATE,
        pn_codigo_sucursal_recauda IN NUMBER,
        pn_codigo_usuario_recauda  IN NUMBER,
        pv_cedula_realiza_transa   IN VARCHAR2,
        pv_persona_realiza_transa  IN VARCHAR2,
        pn_valor_cancela           IN NUMBER,
        pv_observaciones_recauda   IN VARCHAR2,
        pv_terminal                IN VARCHAR2,
        pn_numero_comprobante      IN VARCHAR2,
        pn_codigo_canal            IN NUMBER,
        pv_error                   OUT VARCHAR2 -- ERROR QUE DEVUELVE EL PAQUETE
    ) IS
    BEGIN
        UPDATE coopcrea.recauda_nomina
        SET
            codigo_movimiento = pn_codigo_movimiento,
            estado = 'C',
            fecha_recaudacion = pd_fecha_recaudacion,
            valor_cancela = pn_valor_cancela,
            codigo_sucursal_recauda = pn_codigo_sucursal_recauda,
            codigo_usuario_recauda = pn_codigo_usuario_recauda,
            cedula_realiza_transa = pv_cedula_realiza_transa,
            persona_realiza_transa = pv_persona_realiza_transa,
            observaciones_recauda = pv_observaciones_recauda,
            terminal = pv_terminal,
            numero_comprobante = pn_numero_comprobante,
            fecha_sistema_recauda = sysdate,
            codigo_canal = pn_codigo_canal
        WHERE
                numero_carga = pn_numero_carga
            AND codigo_persona = pv_codigo_persona
            AND codigo_institucion = pn_codigo_institucion;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al intentar guardar la recaudacion APP/WEB..' || sqlerrm;
    END p_guarda_recaudacion_app_web;
   
/******************************************************************************
                 ALTER TABLE:  COOPCREA.RECAUDA_NOMINA
******************************************************************************/  
---Se cambia longitud campo TERMINAL para guardar información de IP y el ID del despositivo móvil
ALTER TABLE coopcrea.recauda_nomina MODIFY terminal VARCHAR2(100);
ALTER table coopcrea.recauda_nomina add codigo_canal number(1) default 0;
COMMENT ON COLUMN coopcrea.recauda_nomina.codigo_canal IS 'Codigo de canal';
--ALTER TABLE coopcrea.recauda_nomina ADD CONSTRAINT fk_canal_recnomina FOREIGN KEY ( codigo_canal ) REFERENCES coopcrea.conf_canal ( codigo_canal );