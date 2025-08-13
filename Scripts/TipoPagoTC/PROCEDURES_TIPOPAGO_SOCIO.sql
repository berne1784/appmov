--------------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 26-DICIEMBRE-2022
-- Descripcion: Procedimientos para actualizar el tipo de pago TC
--------------------------------------------------------------------------------------
/*--------------------------------------------------------------------------------------------------------------------------
                                        Agregar a la Declaracion de PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/
--===========================================================================
--===========================================================================   
PROCEDURE P_OBTENER_TIPO_PAGOTC_SOCIO(
                        pn_codigo_socio     IN NUMBER,
                        pn_codigo_empresa   IN NUMBER,
                        c_datos             OUT ref_cursor,
                        Pv_error            out varchar2);
                        
--===========================================================================
--===========================================================================   
PROCEDURE P_ACTUALIZAR_TIPO_PAGOTC_SOCIO(
                        pn_codigo_socio     IN NUMBER,
                        pv_tipo_pago        IN varchar2,
                        Pv_error            out varchar2);  
                        
                        
--===========================================================================
--===========================================================================   
PROCEDURE P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO(
                                pn_codigo_socio         IN NUMBER,
                                pv_tipo_pago            IN VARCHAR2,
                                pv_terminal             IN VARCHAR2,
                                pn_codigo_canal         IN NUMBER,
                                pn_modifica_tipo_pago   IN NUMBER,
                                Pv_error                OUT VARCHAR2);      



/*--------------------------------------------------------------------------------------------------------------------------
                                          Agregar al Body de PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/
--===========================================================================
--===========================================================================   
PROCEDURE P_OBTENER_TIPO_PAGOTC_SOCIO(
                                                        pn_codigo_socio     IN NUMBER,
                        pn_codigo_empresa       IN NUMBER,
                                                        c_datos                         OUT ref_cursor,
                                                        Pv_error                        out varchar2)
IS
BEGIN
OPEN C_DATOS FOR 
    select s.mcli_nombres||' '||mcli_apellido_pat||' '||mcli_apellido_mat as nombre_socio,
    s.mcli_numero_id,
    ta.cupo, 
    ta.id_numero_tarjeta, 
    ta.codigo_modo_debito, --1: Pago mínimo, 2: Pago Total
    ta.cuen_numero_cuenta, ta.forma_pago,
    (select count(*) from tc_historico_tipo_pago_socio where codigo_socio=pn_codigo_socio) as tiene_historico 
    from tc_tarjetas_activas ta
    inner join coopcrea.socios s on 
    s.codigo_socio = ta.codigo_socio
    and s.codigo_empresa = pn_codigo_empresa
    where ta.estado_tarjeta = 0
    and ta.codigo_socio=pn_codigo_socio;
    exception when others then
        PV_ERROR:='-PK_SERVICIOS_WEB2.P_OBTENER_TIPO_PAGOTC_SOCIO- Error al obtener el tipo de debito en TC ' || SQLERRM;
END P_OBTENER_TIPO_PAGOTC_SOCIO;


--===========================================================================
--===========================================================================   
PROCEDURE P_ACTUALIZAR_TIPO_PAGOTC_SOCIO(
                                                        pn_codigo_socio     IN NUMBER,
                        pv_tipo_pago        IN varchar2,
                                                        Pv_error                        out varchar2)
IS
BEGIN
        UPDATE coopcrea.tc_solicitud_tc
        SET
            tipo_pago = pv_tipo_pago
        WHERE
                codigo_socio = pn_codigo_socio
            AND estado_cred = 'E'
            AND codigo_empresa = 1;

        UPDATE coopcrea.tc_tarjetas_activas
        SET
            codigo_modo_debito = pv_tipo_pago
        WHERE
                codigo_socio = pn_codigo_socio
            AND estado_tarjeta = 0
            AND codigo_empresa = 1;
        exception when others then
                PV_ERROR:='-PK_SERVICIOS_WEB2.P_ACTUALIZAR_TIPO_PAGOTC_SOCIO- Error al actualizar el tipo de pago ' || SQLERRM;
END P_ACTUALIZAR_TIPO_PAGOTC_SOCIO; 
    
--===========================================================================
--===========================================================================   
PROCEDURE P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO(
                                                                pn_codigo_socio         IN NUMBER,
                                pv_tipo_pago            IN VARCHAR2,
                                pv_terminal             IN VARCHAR2,
                                pn_codigo_canal         IN NUMBER,
                                pn_modifica_tipo_pago   IN NUMBER,
                                Pv_error                            OUT VARCHAR2)
IS
ln_tiene_historico number:=0;
BEGIN
        begin
            select count(*) 
            into ln_tiene_historico
            from coopcrea.tc_historico_tipo_pago_socio 
            where codigo_socio = pn_codigo_socio;
            exception when no_data_found then
            ln_tiene_historico:=0;
        end;

        --Caduca registro en caso de que tenga historico
        if ln_tiene_historico > 0 then
            update coopcrea.tc_historico_tipo_pago_socio set fhasta = systimestamp
            where codigo_socio = pn_codigo_socio
            and fhasta = to_date('31/12/2999','dd/mm/yyyy');
        end if;

        --Ingresa un nuevo historico
        INSERT
        INTO coopcrea.tc_historico_tipo_pago_socio (
            id_historico,
            codigo_socio,
            fdesde,
            tipo_pago,
            codigo_terminal,
            codigo_canal,
            modifica_tipo_pago,
            fhasta
        ) VALUES ( 
            (select nvl(max(id_historico),0) + 1 from coopcrea.tc_historico_tipo_pago_socio),
            pn_codigo_socio,
            systimestamp,
            pv_tipo_pago,
            pv_terminal,
            pn_codigo_canal,
            pn_modifica_tipo_pago,
            to_date('31/12/2999','dd/mm/yyyy')
        );        

        exception when others then
        PV_ERROR:='-PK_SERVICIOS_WEB2.P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO- Error al guardar el historico del Tipo de Pago TC ' || SQLERRM;
END P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO;    