--------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 05-FEBREO-2024

-- Descripcion: Billetera Externa: Procedimientos
--------------------------------------------------------------------------------

spool PROCEDIMIENTOS.log

/*--------------------------------------------------------------------------------------------------------------------------
                           SE CREA P_GUARDA_TRANSA_REVERSOS_BILLELECT EN PK_TRANSACCIONES
*--------------------------------------------------------------------------------------------------------------------------*/
---DECLARACION
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_TRANSA_REVERSOS_BILLELECT (pn_codigo_movimiento   in number,
                                       pn_codigo_movi_rev     in number,
                                       pn_codigo_movi_rev_des in number,
                                       pn_codigo_empresa      in number,
                                       pn_codigo_agencia      in number,
                                       pn_codigo_sucursal     in number,
                                       pn_codigo_usuario      in number,
                                       pv_nombre_maquina      in varchar2,
                                       pv_observaciones       in varchar2,
                                       pv_error               out varchar2);

---BODY
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_TRANSA_REVERSOS_BILLELECT (pn_codigo_movimiento   in number,
                                       pn_codigo_movi_rev     in number,
                                       pn_codigo_movi_rev_des in number,
                                       pn_codigo_empresa      in number,
                                       pn_codigo_agencia      in number,
                                       pn_codigo_sucursal     in number,
                                       pn_codigo_usuario      in number,
                                       pv_nombre_maquina      in varchar2,
                                       pv_observaciones       in varchar2,
                                       pv_error               out varchar2)                              
   IS
     ln_id                    number:=0;
     ln_existe                number:=0;
     
     ln_codigo_usuario_o      number:=0; 
     ln_codigo_agencia_o      number:=0; 
     ln_codigo_sucursal_o     number:=0;
     
     ln_codigo_usuario_r      number:=0; 
     ln_codigo_agencia_r      number:=0; 
     ln_codigo_sucursal_r     number:=0;
     
     ln_movi_total_transa_o   number(16,2):=0;
     ln_movi_total_transa_r   number(16,2):=0;
        
   BEGIN
     --Valida permisos
     /*p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'C26_TRANF_ENTRE_CUENTAS', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;*/
     --fin validacion permisos
     
     select count(*)
     into ln_existe
     from CAPTA_TRANSA_REVERSOS_TN
     where codigo_movimiento= pn_codigo_movimiento;
     
     if ln_existe > 0 then
       pv_error:='La transacci&oacute;n: ' || pn_codigo_movimiento || ' ya se encuentra reversada.';
       return;
     end if;
     
     --==Obtenemos los datos del usuario de la transaccion
     begin
       select tn.codigo_usuario, tn.codigo_agencia, tn.codigo_sucursal, tn.movi_total_transa 
       into ln_codigo_usuario_o, ln_codigo_agencia_o, ln_codigo_sucursal_o, ln_movi_total_transa_o
       from capta_transacciones_tn tn
       where tn.codigo_movimiento = pn_codigo_movimiento;
     exception when others then
       pv_error:='Error al momento de obtener los datos de la transacci&oacute;n: ' || sqlerrm;
       return;
     end;
     
     --==Obtenemos los datos del usuario del reverso
     begin
       select tn.codigo_usuario, tn.codigo_agencia, tn.codigo_sucursal, tn.movi_total_transa 
       into ln_codigo_usuario_r, ln_codigo_agencia_r, ln_codigo_sucursal_r, ln_movi_total_transa_r
       from capta_transacciones_tn tn
       where tn.codigo_movimiento = pn_codigo_movi_rev;
     exception when others then
       pv_error:='Error al momento de obtener los datos del reverso: ' || sqlerrm;
       return;
     end;
     
     --==Vamidamos que sea la misma informacion del usuario
     if ln_codigo_usuario_o || ln_codigo_agencia_o || ln_codigo_sucursal_o <>
        ln_codigo_usuario_r || ln_codigo_agencia_r || ln_codigo_sucursal_r then
        pv_error:='No se puede realizar el reverso debido a que los datos del usuario no son los correctos.<br>' || 
                  ln_codigo_usuario_o || ln_codigo_agencia_o || ln_codigo_sucursal_o || '<br>' ||
                  ln_codigo_usuario_r || ln_codigo_agencia_r || ln_codigo_sucursal_r || '<br>' ||
                  pn_codigo_movimiento;
        return;
     end if;
     
     if ln_movi_total_transa_o <> ln_movi_total_transa_r then
       pv_error:='El valor del reverso es diferente al valor de transaccion original.<br>' ||
                 'Valor orginal:' || ln_movi_total_transa_o || '<br>' ||
                 'Valor reverso:' || ln_movi_total_transa_r;
       return;
     end if;
           
     select nvl(max(id),0)+1
     into ln_id 
     from CAPTA_TRANSA_REVERSOS_TN;
     
     begin
       insert into CAPTA_TRANSA_REVERSOS_TN
       values(pn_codigo_movimiento,-- NUMBER(15) not null,
              pn_codigo_movi_rev,--   NUMBER(15),
              pn_codigo_movi_rev_des,--   NUMBER(15),
              pn_codigo_empresa,--    NUMBER(4),
              pn_codigo_agencia,--    NUMBER(4),
              pn_codigo_sucursal,--   NUMBER(4),
              pn_codigo_usuario,--    NUMBER(5),
              pv_nombre_maquina,--    VARCHAR2(100),
              sysdate,--fecha_registro    DATE,
              pv_observaciones,--     VARCHAR2(500),
              ln_id --                NUMBER
              );
     exception when others then
       pv_error:='Error al momento de guardar la informacion del reverso. Nro Transaccion: ' || pn_codigo_movimiento || ' ' || sqlerrm;
     END;
    
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR GENERAL REVERSO TRANSACCIONES: ' || sqlerrm;
   END P_GUARDA_TRANSA_REVERSOS_BILLELECT;

prompt Done. 
spool off

