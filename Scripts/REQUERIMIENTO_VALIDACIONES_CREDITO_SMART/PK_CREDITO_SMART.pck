create or replace noneditionable package PK_CREDITO_SMART is

  -- Author  : PAUL VILLALTA
  -- Created : 15/09/2022
  TYPE ref_cursor IS REF CURSOR; 
   
  ------------------------------------------------------------------------  
  PROCEDURE P_REQUISITOS_CREDITO (Pn_CodigoSocio       in number, 
                                  Pn_codigo_producto   in number, --61
                                  Pn_TipoCredito       in number,--1=NORMAL, 2=NOVADO
                                  C_DATOS_PRODUCTO     out ref_cursor,
                                  Pv_mensaje           out varchar2,
                                  Pv_error             out varchar2);
                                  
  ------------------------------------------------------------------------ 
  FUNCTION F_SOCIO_ES_EXTRANJERO(Pn_CodigoSocio in number,                                     
                                     Pv_Mensaje     out varchar2,
                                     Pv_Error       out varchar2) return char;  
                                     
  ------------------------------------------------------------------------ 
  FUNCTION F_SOCIO_ES_PERNATURAL(Pn_CodigoSocio in number,                                     
                                     Pv_Mensaje     out varchar2,
                                     Pv_Error       out varchar2) return char;
                                     
  ------------------------------------------------------------------------ 
  PROCEDURE P_VALIDA_PROD_CAPTA(Pn_CodigoSocio     in number,
                                Pn_codigo_producto in number,      
                                Pv_tiene_producto  out varchar2, 
                                Pn_SaldoCuenta     out number,                               
                                Pv_Error           out varchar2);
                                 
  ------------------------------------------------------------------------   
  PROCEDURE P_VERIFICA_POLIZAS_DISP_SOCIO(Pn_CodigoSocio     in number,
                                          Pv_dispone_polizas out varchar2, 
                                          Pv_Error           out varchar2);                                                                                                                                       

  ------------------------------------------------------------------------  
  PROCEDURE P_VALIDA_POLIZA (Pn_CodigoSocio       in number, 
                             Pn_monto_max_poliza  out number, 
                             Pv_error             out varchar2);                                  


  ------------------------------------------------------------------------  
  PROCEDURE P_GARANTIAS_CREDITOSMART( Pn_CodigoProducto in number,
                                      Pn_CodigoSocio    in number,
                                      C_GARANTIAS       out ref_cursor,
                                      pv_error          out varchar2);

  ------------------------------------------------------------------------ 
  PROCEDURE P_TIPO_GARANTIAS_CRED (Pn_codigo_empresa   number, 
                                   Pn_codigo_socio      number,
                                   C_TIPO_GARANTIAS     out ref_cursor,
                                   Pv_error             out varchar2);     

  -----------------------------------------------
  -----------------------------------------------
  function F_CALCULA_MONTO_MAXIMO_GARANTIA(Pn_codigo_referencia  number,
                                           Pn_codigo_producto    number) 
                                           return number;

  -----------------------------------------------
  function F_DEUDA_SOCIO(Pn_codigo_socio      number,
                         Pn_codigo_producto   number) 
                         return number;

  -----------------------------------------------    
  function F_DEUDA_CONYUGE(Pn_codigo_socio      number,
                           Pn_codigo_producto   number) 
                           return number;   

  ------------------------------------------------------------------------ 
  PROCEDURE P_VALIDA_CERT_APORTA(Pn_CodigoSocio     in number,
                                 Pv_mensaje         out varchar2,                                
                                 Pv_Error           out varchar2);
  ------------------------------------------------------------------------ 
 PROCEDURE P_GUARDA_CRED_LINEA_TEMP(Pn_CodigoEmpresa          in number, 
                                    Pv_cuenta                  in varchar2,
                                    Pn_CodigoProducto          in number,
                                    Pn_CodigoSocio             in number,
                                    Pn_MontoSolicitado         in number,
                                    Pn_PlazoNumCuotas          in number,
                                    Pv_ObsDestEcon             in varchar2,
                                    Pv_tipoAmortizacion        in varchar2,
                                    Pv_tipo_garantia           in varchar2,
                                    Pn_codigo_prod_garantia    in number,
                                    Pn_num_ref_garantia         in number, 
                                    Pn_NumeroCredito           out number,
                                    PV_ID_DISPOSITIVO          in varchar2,
                                    PV_PLATAFORMA              in varchar2,
                                    Pv_mensaje                 out varchar2,
                                    pv_error                   out varchar2,
                                    PD_FECHA_PRIM_PAGO         IN DATE DEFAULT sysdate);                                                                                                                                                                                                                                                                          
 
  ------------------------------------------------------------------------ 
  PROCEDURE P_GENERA_CREDITO_WEB_LINEA(Pn_CodigoEmpresa          in number,
                                       Pv_cuenta             in varchar2,
                                       Pn_CodigoSocio            in number,
                                       Pn_CodigoProducto         in number,
                                       Pn_Cod_DestinoEcon        in varchar2,
                                       Pv_Desc_DestinoEcon       in varchar2,
                                       Pn_MontoSolicitado        in number,
                                       Pn_PlazoNumCuotas         in number,
                                       Pv_tipoAmortizacion       in varchar2,
                                       Pv_ObsDestEcon            in varchar2,
                                       Pn_NumeroCreditoAnterior1 in number,
                                       Pn_NumeroCreditoAnterior2 in number,
                                       Pn_NumeroCredito          in number,
                                       PV_ID_DISPOSITIVO         in varchar2,
                                       PV_PLATAFORMA             in varchar2,
                                       Pv_tipo_garantia          in varchar2,
                                       Pn_codigo_prod_garantia   in number,
                                       Pn_num_ref_garantia       in number, --viene 0 si es q no existe con garantia de poliza                                      
                                       Pv_mensaje                out varchar2,
                                       Pv_Error                  out VARCHAR2,
                                       PD_FECHA_PRIM_PAGO  IN DATE DEFAULT sysdate);

  -----------------------------------------
  PROCEDURE P_GENERA_TABAMORTIZA(Pn_codigoEmpresa           in number,
                                 Pn_codigoSocio             in number,
                                 Pn_codigoProducto          in number,
                                 Pn_montoSolicitado         in number,
                                 Pn_PlazoNumCuotas          in out number,
                                 Pv_tipoAmortizacion        in varchar2,
                                 Pv_tipo_garantia           in varchar2,
                                 Pn_codigo_prod_garantia    in number,
                                 Pn_num_ref_garantia        in number, 
                                 C_IMPCRED                  out ref_cursor,
                                 C_RUBROS                   out ref_cursor,
                                 C_TABLA                    out ref_cursor,
                                 Pv_Error                   out varchar2,
                                 PD_FECHA_PRIM_PAGO         IN DATE DEFAULT sysdate);      
                                
                                
  --=======================================================================
  --=======================================================================
  PROCEDURE P_LISTA_OFICIALES(Pv_error             out varchar2,
                              C_LISTA_OFICIALES     out ref_cursor);
 
end PK_CREDITO_SMART;
/
create or replace noneditionable package body PK_CREDITO_SMART is

  -- Author  : PAUL VILLALTA
  -- Created : 15/09/2022

  ------------------------------------------------------------------------  
  PROCEDURE P_REQUISITOS_CREDITO (Pn_CodigoSocio       in number, 
                                  Pn_codigo_producto   in number, --61
                                  Pn_TipoCredito       in number,--1=NORMAL, 2=NOVADO
                                  C_DATOS_PRODUCTO     out ref_cursor,
                                  Pv_mensaje           out varchar2,
                                  Pv_error             out varchar2) 
  IS
    ln_monto_maximo              number:=0;
    Ln_SaldoProdCapta            number:=0;
    Lv_extranjero                char(1):='N';
    Lv_Pers_Natural              char(1):='S';
    lv_dispone_polizas           char(1):='N';
    Lv_dispone_certificados      varchar2(1):='N';
    Lv_dispone_cesantia          varchar2(1):='N';
  BEGIN
    
    --valida el tipo de persona
    Lv_Pers_Natural:= PK_CREDITO_SMART
                      .F_SOCIO_ES_PERNATURAL(Pn_CodigoSocio,                                     
                                           Pv_Mensaje,
                                           Pv_Error);
    if Pv_Error is not null then
      return;
    end if;    
    if Lv_Pers_Natural='N' then
       Pv_mensaje:='Credito disponible solo para personas naturales...';
       Pv_error:='Credito disponible solo para personas naturales. cod. socio:' || Pn_CodigoSocio;
       return;
    end if;
    
    -- valida que disponga de certificados de aportacion.
    PK_CREDITO_SMART.P_VALIDA_PROD_CAPTA(Pn_CodigoSocio,   
                                         2,  --certificados
                                         Lv_dispone_certificados,
                                         Ln_SaldoProdCapta,                                
                                         Pv_Error);                                         
    if pv_error is not null then
      Pv_error:='Error al obtener certificados de aportacion..' || sqlerrm;
      Pv_mensaje:='No se pudieron obtener los certificados de aportacion del socio..';
      return;
    end if;
       
    If Lv_dispone_certificados='N' then
      Pv_mensaje:='Socio no dispone de certificados de aportacion..';
      Pv_error:=Pv_mensaje; 
      return;
    end if;
    
    if Ln_SaldoProdCapta < 10 then
      Pv_mensaje:='Socio debe disponer un valor mayor o igual a $10 en certificados de aportacion..';
      Pv_error:=Pv_mensaje;
      return;
    end if;

    --obtiene el monto maximo de parametros para tipo de credito.
    begin
      select monto_final
      into ln_monto_maximo
      FROM Cred_Web_Param_Productos a
      where codigo_producto=Pn_codigo_producto
      and codigo_empresa=1;
    exception when others then
      Pv_mensaje:='No existe configurado el monto maximo de credito en parametros';
      pv_error:=sqlerrm;
      return;
    end;      
      
    -- valida si el socio tiene cuenta de cesantia.
    PK_CREDITO_SMART.P_VALIDA_PROD_CAPTA(Pn_CodigoSocio,   
                                         7, --cesantia
                                         Lv_dispone_cesantia, 
                                         Ln_SaldoProdCapta,                               
                                         Pv_Error);
    
    if pv_error is not null then
      Pv_error:='Error al obtener la cuenta de cesantia.. ' || sqlerrm;
      Pv_mensaje:='No se pudo obtener la cuenta de cesantia..';
      return;
    end if;
        
    --valida si dispone de garantias autoliquidables (polizas, cesantia)
     PK_CREDITO_SMART.P_VERIFICA_POLIZAS_DISP_SOCIO(Pn_CodigoSocio,
                                                    lv_dispone_polizas,
                                                    Pv_Error);
    
    
    if pv_error is not null then
       Pv_mensaje:='Existe un error al obtener las polizas del socio..';
       return;
    end if;
    
    --valida si el socio es extranjero
    Lv_extranjero:= PK_CREDITO_SMART
                    .F_SOCIO_ES_EXTRANJERO(Pn_CodigoSocio,                                     
                                           Pv_Mensaje,
                                           Pv_Error);
    if Pv_Error is not null then
      return;
    end if;
    
    if Lv_extranjero = 'S' THEN
       if lv_dispone_polizas='N' then 
          Pv_mensaje:='Socio extranjero.. debe disponer de una poliza para continuar con el credito..';
          Pv_error:=Pv_mensaje;
          return;     
       end if;
    end if; 
    
    --valida condiciones
    

    
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Error general....' || sqlerrm;
    return;
  END P_REQUISITOS_CREDITO;

       
                          
  ------------------------------------------------------------------------ 
  FUNCTION F_SOCIO_ES_EXTRANJERO(Pn_CodigoSocio in number,                                     
                                 Pv_Mensaje     out varchar2,
                                 Pv_Error       out varchar2)
  return char is
    Lv_extranjero   char;
  BEGIN
    --valida el tipo de persona
    begin 
      select upper(CODIGO_IDENTIFICACION) 
      into Lv_extranjero
      from socios 
      where codigo_socio=Pn_CodigoSocio;
    exception when others then
      pv_error:='No existe socio..... Socio #' || Pn_CodigoSocio;
      Pv_Mensaje:='El socio no existe';
      return 'N';
    end;
    
    if Lv_extranjero LIKE '%P%' THEN
      return 'S';
    end if;
    
    return 'N';
  END F_SOCIO_ES_EXTRANJERO; 
  
  ------------------------------------------------------------------------ 
  FUNCTION F_SOCIO_ES_PERNATURAL(Pn_CodigoSocio in number,                                     
                                 Pv_Mensaje     out varchar2,
                                 Pv_Error       out varchar2)
  return char is
    ln_tipo_persona number:=0;
  BEGIN
    --valida el tipo de persona
    begin 
      select sing_tipopersona
      into ln_tipo_persona
      from socios  
      where codigo_socio=Pn_CodigoSocio;
    exception when others then
      pv_error:='No existe socio..... Socio #' || Pn_CodigoSocio;
      Pv_Mensaje:='El socio no existe';
      return 'N';
    end;
    
    if ln_tipo_persona=1 THEN
      return 'S';
    end if;
    
    return 'N';
  END F_SOCIO_ES_PERNATURAL;
  
  ------------------------------------------------------------------------ 
  PROCEDURE P_VALIDA_PROD_CAPTA(Pn_CodigoSocio     in number,
                                Pn_codigo_producto in number,      
                                Pv_tiene_producto  out varchar2,
                                Pn_SaldoCuenta     out number,                                
                                Pv_Error           out varchar2)
  is
    lv_tiene_producto       varchar2(1):='N';
  BEGIN    
    -- valida que disponga de certificados de aportacion.
    begin 
      select sum(cuen_saldo_total)
      into Pn_SaldoCuenta
      from capta_cuentas_socios 
      where codigo_socio=Pn_CodigoSocio
      and codigo_producto=Pn_codigo_producto
      and codigo_estado not in (2);
      
      Pv_tiene_producto:='S';
    exception when others then
      Pv_tiene_producto:='N';
      pv_error:='No existe producto..';
      return;
    end;
    
    if nvl(Pn_SaldoCuenta,0)<=0 then
       Pv_tiene_producto:='N';
       return;
    end if;    
    
  END P_VALIDA_PROD_CAPTA;                                      

  ------------------------------------------------------------------------   
  PROCEDURE P_VERIFICA_POLIZAS_DISP_SOCIO(Pn_CodigoSocio     in number,
                                          Pv_dispone_polizas out varchar2, 
                                          Pv_Error           out varchar2)
  IS
    ln_count number:=0;
  BEGIN
    SELECT COUNT(*)
    INTO ln_count
    FROM Capta_Certificados_Deposito
    WHERE codigo_socio=Pn_CodigoSocio
    AND estado='P';
    
    if ln_count=0 then
      Pv_dispone_polizas:='N';
    else
      Pv_dispone_polizas:='S';
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error general.. ' || sqlerrm;
  END P_VERIFICA_POLIZAS_DISP_SOCIO;
  
  ------------------------------------------------------------------------  
  PROCEDURE P_VALIDA_POLIZA (Pn_CodigoSocio       in number, 
                             Pn_monto_max_poliza  out number, 
                             Pv_error             out varchar2) 
  IS
    ln_codigo_plazo         number:=0;  
    ln_monto_max_poliza     number:=0;
  BEGIN
    ----valida monto maximo de acuerdo a poliza
    Pn_monto_max_poliza:=0;
    begin
        select max(codigo_plazo)
        into ln_codigo_plazo
        from Capta_Certificados_Deposito
        where codigo_socio=Pn_CodigoSocio
        and estado='P'
        and capital=(
            select max(capital) 
            from Capta_Certificados_Deposito 
            where codigo_socio=Pn_CodigoSocio
            and estado='P' 
        );
        
        if nvl(ln_codigo_plazo,0)<>0 then 
            select capital 
            into ln_monto_max_poliza
            from Capta_Certificados_Deposito 
            where codigo_socio=Pn_CodigoSocio
            and codigo_plazo=ln_codigo_plazo
            and estado='P'; 
        end if;
        
    exception when others then
        ln_monto_max_poliza:=0;
    end;
    
    Pn_monto_max_poliza:=ln_monto_max_poliza;
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Error general....' || sqlerrm;
    return;
  END P_VALIDA_POLIZA;              
                                
  ------------------------------------------------------------------------  
  PROCEDURE P_GARANTIAS_CREDITOSMART( Pn_CodigoProducto in number,
                                      Pn_CodigoSocio    in number,
                                      C_GARANTIAS       out ref_cursor,
                                      pv_error          out varchar2)
  IS
    ln_total_debe_soc_cony     number:=0;
    ln_deuda_socio             number:=0;
    ln_deuda_conyuge           number:=0;
  BEGIN
      --calcula deuda del socio y conyuge
      ln_deuda_socio:=PK_CREDITO_SMART.F_DEUDA_SOCIO(Pn_CodigoSocio,61);
      ln_deuda_conyuge:=PK_CREDITO_SMART.F_DEUDA_CONYUGE(Pn_CodigoSocio,61);

      ln_total_debe_soc_cony:=ln_deuda_socio+ln_deuda_conyuge;
          
    -- si es poliza
    if Pn_CodigoProducto=0 then
      --obtiene el valor de creditos garantizados con la poliza
      
      OPEN C_GARANTIAS FOR
        select '04' tiga_codigo, 0 codigo_producto, referencia, valor,fecven,
        case when monto_max_cred>0 then monto_max_cred else 0 end monto_max_cred
        from (      
            select Codigo_Plazo referencia, 
                   capital valor,
                   to_char( trunc(fecha_vencimiento), 'dd/mm/yyyy' ) fecven,
                   --PK_CREDITO_SMART.F_CALCULA_MONTO_MAXIMO_GARANTIA(capital, Pn_CodigoProducto) - ln_total_debe_soc_cony monto_max_cred
                   PK_CREDITO_SMART.F_CALCULA_MONTO_MAXIMO_GARANTIA(codigo_plazo, 0) monto_max_cred
            from Capta_Certificados_Deposito 
            where codigo_socio=Pn_CodigoSocio
            and estado='P'
            and codigo_empresa=1
        ) tab;
      return;
    end if;  
  
    -- si es certificados de aportacion o Fondos de Cesantia
    if Pn_CodigoProducto=2 or Pn_CodigoProducto=7 then
      
      OPEN C_GARANTIAS FOR
        select '05' tiga_codigo, codigo_producto, referencia, valor,fecven,
        case when monto_max_cred>0 then monto_max_cred else 0 end monto_max_cred
        from (
            select codigo_producto,
                   Cuen_Numero_cuenta referencia,
                   Cuen_Saldo_Disp valor,
                   null fecven,
                   --PK_CREDITO_SMART.F_CALCULA_MONTO_MAXIMO_GARANTIA(cuen_numero_cuenta, Pn_CodigoProducto) - ln_total_debe_soc_cony monto_max_cred
                   PK_CREDITO_SMART.F_CALCULA_MONTO_MAXIMO_GARANTIA(cuen_numero_cuenta, Pn_CodigoProducto) monto_max_cred
            from Capta_Cuentas_Socios
            where codigo_socio=Pn_CodigoSocio
            and codigo_producto=Pn_CodigoProducto
            and codigo_estado not in (2) --cuenta activa
            and codigo_empresa=1
        ) tab;   
      return;
    end if;    
    
    pv_error:='El tipo de garantia escogido es incorrecto';
      
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error general.. ' || sqlerrm;
  END P_GARANTIAS_CREDITOSMART;
  
  ------------------------------------------------------------------------ 
  PROCEDURE P_TIPO_GARANTIAS_CRED (Pn_codigo_empresa   number, 
                                   Pn_codigo_socio      number,
                                   C_TIPO_GARANTIAS     out ref_cursor,
                                   Pv_error             out varchar2)
  IS
    ld_fecnaci     date:=null;
    ln_edad_socio  number;
  BEGIN
    
    select mcli_fecnaci
    into ld_fecnaci
    from socios 
    where codigo_socio=pn_codigo_socio;
    
    select (months_between(sysdate,ld_fecnaci)/12)
    into ln_edad_socio
    from socios
    where codigo_socio=Pn_codigo_socio;
        
    OPEN C_TIPO_GARANTIAS FOR
    select tab3.*
    
    from (
        select TIGA_CODIGO, DESCRIPCION, CODIGO_PRODUCTO, DESCRIPCION2, 
        case when codigo_producto=2 and edad_socio<=85 then 0 else TOTAL end total, EDAD_SOCIO 
        from (
            select tab.*,
            case when codigo_producto=0 then nvl((select sum(capital) from capta_certificados_deposito where codigo_socio=Pn_codigo_socio and estado='P'),0) 
            when codigo_producto=2 then nvl((select sum(cuen_saldo_disp) from capta_cuentas_socios where codigo_socio=Pn_codigo_socio and codigo_producto=2),0)
            when codigo_producto=7 then nvl((select sum(cuen_saldo_disp) from capta_cuentas_socios where codigo_socio=Pn_codigo_socio and codigo_producto=7),0)
            else 0
            end total,
            trunc(ln_edad_socio) edad_socio
            from (
                select tg.tiga_codigo,tiga_descripcion as descripcion , 0 codigo_producto,
                'PLAZO FIJO' descripcion2
                from cred_tipo_garantias tg
                where tiga_codigo in ('04')
                union 
                select '05' TIGA_CODIGO,
                descripcion, codigo_producto,
                case when codigo_producto=2 then 'CERTIFICADOS APORTACION' else descripcion end as descripcion2
                from conf_productos
                where codigo_act_financiera=1 
                and codigo_producto in (2,7) 
            ) tab
        ) tab2 
    ) tab3 where total <>0; 
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Eror al tratar de obtener tipos de garantias..';
    return;
  END P_TIPO_GARANTIAS_CRED;
  

  -----------------------------------------------
  function F_CALCULA_MONTO_MAXIMO_GARANTIA(Pn_codigo_referencia  number,
                                           Pn_codigo_producto    number) 
                                           return number
  is
        ln_monto_maximo     NUMBER:=0;
        ln_porcentaje       NUMBER:=0;
        ln_total_garantias  NUMBER:=0;
        ln_capital          NUMBER:=0;
  begin

      if pn_codigo_producto=0 then --poliza
         ln_porcentaje:=90;
         ln_monto_maximo:=15000;
         --
         select capital 
         into ln_capital
         from capta_certificados_deposito
         where codigo_plazo=Pn_codigo_referencia;
         
         ln_capital:=round((ln_capital*ln_porcentaje)/100,2);
         
         if ln_capital>ln_monto_maximo then
            ln_capital:=ln_monto_maximo; 
         end if; 
         --
         
         select sum(valor_garantia) 
         into ln_total_garantias
         from cred_garantias_polizas 
         where codigo_plazo=Pn_codigo_referencia;
         
         ln_monto_maximo:=round(ln_capital,2)-nvl(ln_total_garantias,0);
         
      end if;

      if pn_codigo_producto=2 then --certificados
         ln_porcentaje:=90;
         ln_monto_maximo:=5000;

         select sum(cuen_saldo_disp)
         into ln_capital
         from capta_cuentas_socios 
         where cuen_numero_cuenta=Pn_codigo_referencia 
         and codigo_producto=pn_codigo_producto
         and codigo_estado not in (2);
         
         ln_capital:=round((ln_capital*ln_porcentaje)/100,2);
         if ln_capital>ln_monto_maximo then
            ln_capital:=ln_monto_maximo; 
         end if;          
         
         ln_monto_maximo:=nvl(ln_capital,0);
                  
      end if;

      if pn_codigo_producto=7 then --cesantia
         ln_porcentaje:=100;
         ln_monto_maximo:=5000;
         
         select sum(cuen_saldo_disp)
         into ln_capital
         from capta_cuentas_socios 
         where cuen_numero_cuenta=Pn_codigo_referencia 
         and codigo_producto=pn_codigo_producto
         and codigo_estado not in (2);
         
         ln_capital:=round((ln_capital*ln_porcentaje)/100,2);
         if ln_capital>ln_monto_maximo then
            ln_capital:=ln_monto_maximo; 
         end if;          
         
         ln_monto_maximo:=nvl(ln_capital,0);
      end if;
      
      --ln_monto_credito:=round((pn_valor_capital*90)/100,2);
      return ln_monto_maximo;      

      
      
      
  end F_CALCULA_MONTO_MAXIMO_GARANTIA;  
  
  -----------------------------------------------
  function F_DEUDA_SOCIO(Pn_codigo_socio      number,
                         Pn_codigo_producto   number) 
                         return number  
  is
      ln_total_debe_socio     number:=0;
  begin                       
      select nvl(sum(capitalcal),0) 
      into ln_total_debe_socio 
      from Cred_Tabla_Amortiza_Variable a,Cred_Creditos b
      where a.Numero_Credito=b.Numero_Credito
      and a.Codigo_Empresa=b.Codigo_Empresa
      and estado_cred='L'
      and codigo_socio=Pn_codigo_socio
      and codigo_producto=Pn_codigo_producto
      and estadocal='P';
    
      return ln_total_debe_socio;
  end F_DEUDA_SOCIO;
    
  -----------------------------------------------    
  function F_DEUDA_CONYUGE(Pn_codigo_socio      number,
                           Pn_codigo_producto   number) 
                           return number  
  is
    ln_estado_civil           number;
    ln_codigo_soc_conyuge     number:=0;
    ln_total_debe_conyuge     number:=0;
  begin   
     
    begin
      select codigo_estado_civil  
      into ln_estado_civil
      from socios 
      where codigo_socio=Pn_codigo_socio;
    exception when others then
      return 0;
    end;
        
    if nvl(ln_estado_civil,0) in (1, 5) then --1=casado 5=union libre 
        --obtiene el codigo del socio del conyuge
        begin 
            select s.codigo_socio 
            into ln_codigo_soc_conyuge
            from socios_datos_conyuges c, socios s 
            where c.codigo_socio=Pn_codigo_socio
            and s.mcli_numero_id=c.codigo_numero_id;
        exception when others then
            ln_codigo_soc_conyuge:=0;
        end;

        --obtiene creditos smart del conyuge
        begin
            select nvl(sum(total_debe),0)
            into ln_total_debe_conyuge
            from (
                select 
                nvl((select sum(capitalcal) from cred_tabla_amortiza_variable where numero_credito=cc.numero_credito and estadocal='P'),0) total_debe
                from cred_creditos cc
                where codigo_socio=ln_codigo_soc_conyuge --socio conyuge
                and codigo_producto=Pn_codigo_producto
                and estado_cred='L'
            ) tab;
        exception when others then
            return 0;
        end;
        return ln_total_debe_conyuge;
    end if; --estado civil
  
    return 0;
  end F_DEUDA_CONYUGE;    

  ------------------------------------------------------------------------ 
  PROCEDURE P_VALIDA_CERT_APORTA(Pn_CodigoSocio     in number,
                                 Pv_mensaje         out varchar2,                                
                                 Pv_Error           out varchar2)
  is
    lv_tiene_producto       varchar2(1):='N';
    Ln_saldo_cuenta         number:=0;
  BEGIN    
    -- valida que disponga de certificados de aportacion.
    begin 
      select sum(cuen_saldo_total)
      into Ln_saldo_cuenta
      from capta_cuentas_socios 
      where codigo_socio=Pn_CodigoSocio
      and codigo_producto=2
      and codigo_estado not in (2);
      
    exception when others then
      pv_error:='No existe producto..';
      return;
    end;
    
    if nvl(Ln_saldo_cuenta,0)<10 then
       Pv_mensaje:='Estimado Socio su saldo en certificados de aportacion es menor a $10.. no puede continuar...';
       Pv_Error:='Estimado Socio su saldo en certificados de aportacion es menor a $10.. no puede continuar...';
       return;
    end if;    
    
  END P_VALIDA_CERT_APORTA;  
  
  ------------------------------------------------------------------------ 
 PROCEDURE P_GUARDA_CRED_LINEA_TEMP(Pn_CodigoEmpresa          in number, 
                                    Pv_cuenta                  in varchar2,
                                    Pn_CodigoProducto          in number,
                                    Pn_CodigoSocio             in number,
                                    Pn_MontoSolicitado         in number,
                                    Pn_PlazoNumCuotas          in number,
                                    Pv_ObsDestEcon             in varchar2,
                                    Pv_tipoAmortizacion        in varchar2,
                                    Pv_tipo_garantia           in varchar2,
                                    Pn_codigo_prod_garantia    in number,
                                    Pn_num_ref_garantia         in number, 
                                    Pn_NumeroCredito           out number,
                                    PV_ID_DISPOSITIVO          in varchar2,
                                    PV_PLATAFORMA              in varchar2,
                                    Pv_mensaje                 out varchar2,
                                    pv_error                   out varchar2,
                                    PD_FECHA_PRIM_PAGO         IN DATE DEFAULT sysdate)
  IS
      Ln_numero_credito        number;
      Ld_FechaGenera           date:=TRUNC(sysdate);
      Ln_Tasa_Interes          number(16,2):=0;
      Ln_Mora                  number(16,2):=0;
      Ln_CodigoUsuario         number:=716;
      Ln_Codigo_Sucursal       number:=0;
      Ln_CodigoGrupo           number:=0;
      lv_destino_geo           varchar2(20):=null;
      Ln_carga_tablas          number:=0;
      Ln_Codigo_Agencia        number:=1;
      Ln_Codigo_Moneda         number:=1;
      Lv_MismoDia              varchar2(1):='S';
      Ln_NumDias               number:=0;
      Ln_Per_Gracia            number:=0;
      Ln_Per_Gracia1           number:=0;
      Ln_Total_Rubros          number(16,2):=0;
      Ln_TotalRub_SV           number(16,2):=0;
      Ln_Tea                   number(16,2):=0;
      Ln_Tir                   number(16,2):=0;
      Ln_Cuenta_Socio          number;
      Lv_extranjero            varchar2(10);
      Ln_montomaximo           number:=0;
      
      Lv_Error                 varchar2(500):=null;
      Ln_ValorPoliza            number(16,2):=0;
      Ld_fechaVencimientoPoliza date:=null;
      Ln_Dias_Plazo             number:=0;      
      Ln_PlazoNumCuotas         number:=Pn_PlazoNumCuotas;
      
      C_IMPCRED                ref_cursor;
      C_RUBROS                 ref_cursor;
      C_TABLA                  ref_cursor;
      Pn_Tea                   number(16,8):=0;
      Ln_total_debe_socio      number:=0;
      Ln_total_debe_cony       number:=0;
      Ln_total_debe_sociedad   number:=0;

      ln_dias_periodo          number:=0;
      ln_score_deudor          number:=0;
      ln_existe_cuenta         number:=0;
      ln_existe_garantia       number:=0;
  BEGIN
     --valida que la cuenta de credito sea la del socio
     Ln_Cuenta_Socio:=to_number(nvl(Pv_cuenta,'0'));
     select count(*)
     into ln_existe_cuenta
     from capta_cuentas_socios 
     where cuen_numero_cuenta=Ln_Cuenta_Socio
     and codigo_socio=Pn_CodigoSocio
     and codigo_producto=1
     and codigo_estado not in (2);
    
     IF nvl(ln_existe_cuenta,0)<=0 THEN
       Pv_Error:= 'Estimado socio(a) ud. no tiene asignada una cuenta o su cuenta esta cerrada. Por favor comunicarse con cualquier oficina de la Institucion..  ';
       Pv_mensaje:='Estimado socio(a) ud. no tiene asignada una cuenta o su cuenta esta cerrada. Por favor comunicarse con cualquier oficina de la Institucion..  ';
       return;
     END IF;        
     
     --verifica que no supere el valor de 30000 en deudas del socio y el conyuge seg?n req. 09/09/2021 FORMULARIO DE ASEGURABILIDAD 2
     if nvl(Pv_tipo_garantia,'00') not in ('04','05') then --si es con garantias no valida el saldo de la deuda
         PK_SERVICIOS_WEB.P_DEUDA_SOCIO_CONYUGE(Pn_CodigoSocio,
                                                Pn_codigoProducto,
                                                Ln_total_debe_socio,
                                                Ln_total_debe_cony,
                                                Ln_total_debe_sociedad,
                                                PV_ERROR); 
         if Ln_total_debe_sociedad+NVL(Pn_MontoSolicitado,0) > 30000 then
            Pv_mensaje:='El total de créditos supera los $30.000,00 favor acercarse a nuestras oficinas para solicitar su nueva operación de credito..';
            Pv_Error:='El total de créditos supera los $30.000,00 favor acercarse a nuestras oficinas para solicitar su nueva operación de credito..';
            return;
         end if;     
           
         --valida que exista score obligatorio cuando el credito es sin garantias
         select max(score_deudor)
         into ln_score_deudor
         FROM cred_equifax_lincre
         where codigo_socio=Pn_CodigoSocio
         --and monto_credito=4000--Pn_MontoSolicitado
         and trunc(fecha_consulta)>=trunc(sysdate-15) --seg?n correo del 17/09/2021 enviado con el nombre de Cambio parametrizaci?n consulta Equifax
         and score_deudor>0;
            
         if nvl(ln_score_deudor,0)<900 then
             Pv_mensaje:='No cumple con el score necesario..' || ln_score_deudor;
             Pv_Error:='No cumple con el score necesario..' || ln_score_deudor;
             return;
         end if;  
     else -- el credito es con garantia
         --valida que las garantias sean del socio
         if nvl(Pv_tipo_garantia,'00')='04' then --plazo fijo
            select count(*)
            into ln_existe_garantia
            from capta_certificados_deposito
            where codigo_socio=pn_codigosocio
            and codigo_plazo=Pn_num_ref_garantia
            and estado='P'; 
            
            if nvl(ln_existe_garantia,0)<=0 then 
               Pv_mensaje:='No encuentra la garantia del credito..';
               Pv_Error:='No encuentra la garantia del credito..';
               return;              
            end if;
         end if;
         
         if nvl(Pv_tipo_garantia,'00')='05' then --cuentas del socio
            select count(*)
            into ln_existe_garantia
            from capta_cuentas_socios
            where codigo_socio=pn_codigosocio
            and cuen_numero_cuenta=Pn_num_ref_garantia
            and codigo_producto=Pn_codigo_prod_garantia
            and codigo_estado not in (2)
            and cuen_saldo_disp>0;
            
            if nvl(ln_existe_garantia,0)<=0 then 
               Pv_mensaje:='No encuentra la garantia del credito..';
               Pv_Error:='No encuentra la garantia del credito..';
               return;              
            end if;
         end if;
         
     end if;
     
     
    
    --Obtenemos la configuracion
    PK_SOLICITUD_CREDITO.P_CONFIGURACION_PRODUCTO_CRED (0,
                                                        Pn_CodigoEmpresa,
                                                        1, --Codigo_Moneda,
                                                        Pn_CodigoProducto,
                                                        Pn_CodigoSocio,
                                                        Pn_montoSolicitado,
                                                        Pn_PlazoNumCuotas,
                                                        'P',
                                                        Ln_Tasa_Interes,
                                                        Ln_Mora,
                                                        C_IMPCRED,
                                                        Pv_Error);
                                                                                                   
    if Pv_Error is not null then
      Pv_Error:='Estimado Socio(a).' ||Pv_Error;
      Pv_mensaje:='No se puede procesar el crédito...';
      return;
    end if;  

    -- Validacion para extranjeros --17/09/2021 por MV.
    Lv_extranjero:=pk_credito_smart.F_SOCIO_ES_EXTRANJERO(Pn_CodigoSocio,pv_error,Pv_Error);

    /*
    begin
      SELECT SUBSTR(nvl(MCLI_LUGNACI,'00'),1,2) --upper(CODIGO_IDENTIFICACION) 
      INTO Lv_extranjero 
      FROM SOCIOS 
      WHERE CODIGO_SOCIO = Pn_CodigoSocio;
    exception when others then
      pv_error:='No se puede localizar socio ' || pn_codigosocio || ' ' || SQLERRM;
      return;
    end;     
    */   
    --if Lv_extranjero LIKE '%P%' THEN
    
    if Lv_extranjero = 'S' THEN
        if Pv_tipo_garantia='04' then 
            IF nvl(Pn_num_ref_garantia,0) = 0 THEN
                pv_error:='Para solicitar un Credito SMART socio extranjero, debe disponer y seleccionar una Poliza.' || Pn_CodigoSocio ||'-'|| Lv_extranjero;
                pv_mensaje:='Para solicitar un Credito SMART socio extranjero, debe disponer y seleccionar una Poliza.' || Pn_CodigoSocio ||'-'|| Lv_extranjero;
                return;
            ELSE
              SELECT ((CAPITAL*90)/100) 
              INTO Ln_montomaximo 
              FROM capta_certificados_deposito 
              WHERE CODIGO_PLAZO = Pn_num_ref_garantia ;
                  
              IF Pn_MontoSolicitado>nvl(Ln_montomaximo,0) THEN
                pv_error:='Monto maximo permitido del Credito SMART, de acuerdo a su Poliza es de : ' || Ln_montomaximo;
                pv_mensaje:='Monto maximo permitido del Credito SMART, de acuerdo a su Poliza es de : ' || Ln_montomaximo;
                  return;       
              END IF;
            END IF;
        end if; 
    END IF; 
    -- fin 2/09/2021
    
    --verifico que exista creada la cuenta del socio
      -- 03/09/2021 liquidacion en cuenta mas antigua principal activa que no se sean firmas conjuntas
     
     
    --OBTENGO LA SUCURSAL DEL SOCIO DONDE SE APLICARA EL CREDITO
    begin
      select codigo_sucursal 
      into Ln_Codigo_Sucursal
      from socios
      where codigo_socio=Pn_codigoSocio
      and codigo_empresa=Pn_codigoEmpresa;
    exception when no_data_found then
      Pv_Error:= 'Estimado socio(a) ud. no tiene asignada una sucursal para su cuenta. Por favor comunicarse con cualquier oficina de la Institucion..  ';
      pv_mensaje:='Estimado socio(a) ud. no tiene asignada una sucursal para su cuenta. Por favor comunicarse con cualquier oficina de la Institucion..  ';
      return;
    end;
    
    --verifico que el producto este configurado el grupo de credito
    begin
      select codigo_grupo 
      into Ln_CodigoGrupo 
      from Conf_Productos
      where codigo_producto=Pn_CodigoProducto
      and codigo_act_financiera=2
      and codigo_empresa=Pn_CodigoEmpresa;
    exception when no_data_found then
      Pv_Error:= 'Estimado socio(a) existe inconvenientes al generar el credito smart (CodigoGrupo). Por favor comunicarse con cualquier oficina de la Institucion..  ';
      Pv_mensaje:='Estimado socio(a) existe inconvenientes al generar el credito smart (CodigoGrupo). Por favor comunicarse con cualquier oficina de la Institucion..  ';
      return;
    end;
  
    BEGIN
      select '01'||codigo_prov||codigo_cant||codigo_parr
      into lv_destino_geo
      from tes_sb07 t
      where t.codigo_sucursal = ln_codigo_sucursal;
    exception when no_data_found then
      lv_destino_geo:='01010101';
    end;
    
    begin
      --obtengo informacion del numero de credito
      SELECT SECUENCIA 
      INTO ln_numero_credito 
      FROM CONF_SECUENCIAS_SISTEMA 
      WHERE CODIGO_SECUENCIA=12;
      
      UPDATE CONF_SECUENCIAS_SISTEMA 
      SET SECUENCIA=SECUENCIA+1 
      WHERE CODIGO_SECUENCIA=12;
    exception when others then
      pv_error:='Error al momento de obtener la secuencia del credito: ' || sqlerrm;
      pv_mensaje:='Error al momento de obtener la secuencia del credito.';
      return;
    end;
    
    begin
      --inserto datos en la cabecera del credito.
    INSERT INTO CRED_CREDITOS VALUES (ln_numero_credito,--numero_credito
                                      Pn_CodigoEmpresa,--codigo_empresa
                                      2,--codigo_act_financiera
                                      1,--codigo_tipo_cli
                                      1,--codigo_moneda
                                      Pn_CodigoProducto,--codigo_producto
                                      Pn_CodigoSocio,--codigo_socio
                                      Ld_FechaGenera, --fecha_credito
                                      'ME' , --codigo_perioc
                                      'P',--codigo_orirec
                                      'S', --deb_aut
                                      Pn_MontoSolicitado ,--cant_soli
                                      Pn_MontoSolicitado,--tot_innversion
                                      0,--base_credito
                                      Pn_PlazoNumCuotas,--num_cuotas
                                      ln_tasa_interes,--tasa_interes
                                      ln_mora,--mora
                                      'P', --tab_amortiza
                                      0,--tot_dias_mora
                                      0,--tot_num_moras
                                      'P',--estado_cred
                                      'N',--estado
                                      0, --per_gracia
                                      Pn_MontoSolicitado,--capital_porpag
                                      'S',--mismodia
                                      0,--numdias
                                      Ln_CodigoUsuario, --oficre
                                      'Credito Generado via WEB', --obs
                                      Ln_Codigo_Sucursal,--codigo_sucursal
                                      1, --codigo_agencia
                                      'N',--pigper
                                      'S',--interes_fijo mod. MV. 10/01/2022
                                      0, --porc_pig
                                      Ld_FechaGenera,--fecini
                                      Ld_FechaGenera,--fecfin
                                      'N', --judicial
                                      Ln_CodigoGrupo, --codigo_grupo
                                      'OT',--codigo_destino_financiero
                                      '12',--codigo_sector
                                      '1223', --codigo_subsector
                                      0, --costo_judicial
                                      0,--notificaciones
                                      0, --gestion_cobro
                                      NULL,--fecha_gestion_cobro
                                      'N', --desem_parc
                                      Pn_MontoSolicitado, --monto_real
                                      Pn_MontoSolicitado, --saldo_capital
                                      Ln_CodigoUsuario, --codigo_usuario
                                      Pn_MontoSolicitado, --monto_acreditado
                                      nvl(Pv_ObsDestEcon,'Credito Generado de forma automatica..'), --obs_descre
                                      'N00',--codigo_industria_nivel1
                                      '020104|00010000001121', --numero_credito_anterior,
                                      '.',--documento_anterior_credito,
                                      'N', --credito_reestructurado,
                                      'N00000', --codigo_industria_nivel2,
                                      'N00N00000000',--codigo_clasificacion_credito
                                      Pn_MontoSolicitado,--Cantidad solicitada por el socio.
                                      6,
                                      '','',0,lv_destino_geo,'','','SERVER-WEB'); --Codigo Sector Economico

    exception when others then
      pv_error:='Error al momento de guardar la cabecera del credito: ' || sqlerrm;
      pv_mensaje:='Error al momento de guardar la cabecera del credito';
      return;
    end;
    
    --
    begin
      insert into cred_observ_estados
      values
      (Ln_numero_credito, 'P', substr('C.L.' || TRIM(PV_PLATAFORMA) || '/' || PV_ID_DISPOSITIVO,1,500), sysdate);
    exception when others then
      Pv_Error:='Error al insertar Observaciones de credito..'||sqlerrm;
      pv_mensaje:='Error al insertar Observaciones de credito..';
      return;
    end;    --

    begin
    --GENERA LAS TABLAS DE AMORTIZACION Y RUBROS
    delete 
    FROM CRED_TABLA_AMORTIZA_TEMP
    WHERE CODIGO_USUARIO=Pn_CodigoSocio; --en vez de codigo de usuario mandamos el codigo de socio

--
        PK_SERVICIOS_WEB.P_CALCULA_FECHA_PAGO(case when Pv_tipo_garantia='04' then Pn_num_ref_garantia else 0 end,
                                              Pn_codigoempresa,
                                              PD_FECHA_PRIM_PAGO,
                                              Lv_mismoDia,
                                              Ln_PlazoNumCuotas,
                                              Ln_dias_periodo,
                                              Ln_NumDias,
                                              pv_error);
        if pv_error is not null then
           pv_mensaje:='No se puede calcular la fecha de pago..';
           return; 
        end if; 
       
        PK_SOLICITUD_CREDITO.P_TABLAS(Pn_codigoEmpresa,
                 Ln_Codigo_Sucursal,
                 Ln_Codigo_Agencia,
                 Ln_Codigo_Moneda,
                 Pn_CodigoSocio, -- Ln_Codigo_Usuario,
                 Ln_Tasa_Interes,
                 Ln_PlazoNumCuotas,
                 ln_dias_periodo,
                 Ln_PlazoNumCuotas,
                 Pn_montoSolicitado,
                 Pn_codigoProducto,
                 Lv_MismoDia,
                 Ln_NumDias,
                 Ln_Per_Gracia,
                 Ln_Per_Gracia1,
                 Pv_tipoAmortizacion,
                 Ln_Total_Rubros,
                 Ln_TotalRub_SV,
                 trunc(sysdate),--Pd_fecha,
                 --
                 Pn_codigoSocio,
                 'N', --Pv_tipo_operacion      in varchar2,--N=nueva, V=novada, E=reestructurada, F=refinanciada
                 0, --Pn_num_cred_novado     in number,
                 0, --Pn_porc_aporte_patri   in number,
                 --                 
                 C_RUBROS, --no se ocupa en front
                 C_TABLA,  --no se ocupa en front
                 Pv_Error,
                 Ln_carga_tablas);

                 --condiciones para los rubros
                 
                 IF Pv_tipo_garantia is not null and Pn_codigo_prod_garantia in (0,2) then --puede ser 04 plazo fijo y 05 productos captacion
                     UPDATE CRED_TABLA_AMORTIZA_TEMP 
                     SET rubros=0
                     WHERE CODIGO_USUARIO=Pn_codigoSocio
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1;
                     
                     delete from cred_rubros_temp 
                     where codigo_ot_rub_ad=3 
                     and codigo_usuario=Pn_codigoSocio;

                     UPDATE CRED_TABLA_AMORTIZA_TEMP 
                     SET TOTAL=CAPITAL+INTERES+RUBROS
                     WHERE CODIGO_USUARIO=Pn_codigoSocio
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1;
                 end if;       

        if pv_error is not null then
           pv_error:='Error en guardar credito temp ' || pv_error;
           pv_mensaje:='Error en guardar credito temp ';
           return; 
        end if;                       
    exception when others then
      pv_error:='Error al momento de generar la tabla de amortizacion: ' || sqlerrm;
      pv_mensaje:='Error al momento de generar la tabla de amortizacion';
      return;
    end;
    
    begin
        INSERT INTO CRED_TABLA_AMORTIZA_CONTRATADA
        SELECT ln_numero_credito,orden_cuota,fecha_vence,
                saldo,capital,interes,pago,rubros,
                total,Pn_CodigoEmpresa,'P',0
          FROM CRED_TABLA_AMORTIZA_TEMP
          WHERE CODIGO_USUARIO=Pn_CodigoSocio --en vez de codigo de usuario mandamos el codigo de socio
          order by orden_cuota;

        insert  into cred_rubros_tabla
        select codigo_empresa, codigo_moneda, codigo_ot_rub_ad,ln_numero_credito, orden, valor_rubro
        from cred_rubros_tabla_temp
        where codigo_usuario=Pn_CodigoSocio
        and codigo_empresa=Pn_CodigoEmpresa;

    exception when others then
      pv_error:='Error al momento de guardar la tabla de amortizacion: ' || sqlerrm;
      pv_mensaje:='Error al momento de guardar la tabla de amortizacion' ;
      return;
    end;
  
    BEGIN
      select MAX(TEA_BC) 
      into ln_tea
      from bce_seg_oper_creditos s
      where s.codigo_segmento = Ln_CodigoGrupo
      and Pn_MontoSolicitado BETWEEN  RANGOINICIAL and RANGOFINAL;
    exception when others then 
       pv_error:='No se puede obtener el TEA.. comuniquese con su asesor..';
       Pv_mensaje:='No se puede obtener el TEA.. comuniquese con su asesor..';
       return;          
    end;
   
    P_TEA(ln_numero_credito,PN_TEA,LN_TIR,PV_ERROR);
    
    PN_TEA:=ROUND(PN_TEA*100,2);
    Ln_Tir:=ROUND(Ln_Tir*100,2);

    --validacion TEA BANCO CENTRAL
    IF (NVL(PN_TEA,0) > nvl(ln_tea,0)) THEN
      PV_ERROR:='Del Credito Actual supera el porcentaje del valor del TEA BANCO CENTRAL '||PN_TEA;
      pv_mensaje:='Del Credito Actual supera el porcentaje del valor del TEA BANCO CENTRAL '||PN_TEA;
      RETURN;
    END IF;
     
     INSERT INTO CRED_REGISTRA_TASA_TIR_TEA 
      VALUES (Pn_CodigoEmpresa,ln_numero_credito,PN_TEA,Ln_Tir,SYSDATE);
      
    ------------------
    
    --INSERTA LA CUENTA DE AHORROS
    begin
      INSERT INTO cred_relacion_cuentas_capta 
      values (ln_numero_credito,1,Ln_Codigo_Moneda,Ln_Cuenta_Socio,
              0,0,0,1,0,'S',1,'N');
    exception when others then
      pv_error:='Error al momento de guardar la cuenta del socio: ' || sqlerrm;
      pv_mensaje:='Error al momento de guardar la cuenta del socio';
      return;
    end;
    
    --inserta la informacion financiera del socio
    Pk_Servicios_Web.CARGA_INFORMACION_FINANCIERA (ln_numero_credito,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoSocio,
                                                   Pv_Error);
    if Pv_Error is not null then
      Pv_Error:=pv_error;
      pv_mensaje:='No se puede guardar la informacion financiera..';
      return;
    end if; 
    
    -- Prevencion de repeticion de creditos
    BEGIN
      insert into cred_creditos_liquidados values(
      ln_numero_credito,
      Pn_CodigoProducto,
      pn_codigosocio,
      trunc(sysdate),
      sysdate,
      'P',
      Pn_MontoSolicitado
    );
        
    EXCEPTION WHEN OTHERS THEN
      pv_error:='No se puede generar mas de 1 credito en el dia.';
      pv_mensaje:='No se puede generar mas de 1 credito en el dia.';
      return;
    END; 

    Pn_NumeroCredito:=ln_numero_credito;
                                               
  EXCEPTION WHEN OTHERS THEN
   pv_error:='Error al momento de generar el credito temporal: ' || sqlerrm;     
   pv_mensaje:='No se puede procesar el credito..';                                   
  END P_GUARDA_CRED_LINEA_TEMP;
  
  ------------------------------------------------------------------------ 
  PROCEDURE P_GENERA_CREDITO_WEB_LINEA(Pn_CodigoEmpresa          in number,
                                       Pv_cuenta             in varchar2,
                                       Pn_CodigoSocio            in number,
                                       Pn_CodigoProducto         in number,
                                       Pn_Cod_DestinoEcon        in varchar2,
                                       Pv_Desc_DestinoEcon       in varchar2,
                                       Pn_MontoSolicitado        in number,
                                       Pn_PlazoNumCuotas         in number,
                                       Pv_tipoAmortizacion       in varchar2,
                                       Pv_ObsDestEcon            in varchar2,
                                       Pn_NumeroCreditoAnterior1 in number,
                                       Pn_NumeroCreditoAnterior2 in number,
                                       Pn_NumeroCredito          in number,
                                       PV_ID_DISPOSITIVO         in varchar2,
                                       PV_PLATAFORMA             in varchar2,
                                       Pv_tipo_garantia          in varchar2,
                                       Pn_codigo_prod_garantia   in number,
                                       Pn_num_ref_garantia       in number, --viene 0 si es q no existe con garantia de poliza                                      
                                       Pv_mensaje                out varchar2,
                                       Pv_Error                  out VARCHAR2,
                                       PD_FECHA_PRIM_PAGO  IN DATE DEFAULT sysdate)
  is
    Ln_Cuenta_Socio number;
    Ln_numeroTRX number;
    Lv_Error varchar2(500):=null;
    lv_destino_geo varchar2(20):=null;
    Ln_CodigoUsuario number:=716;
    Ld_FechaGenera date:=sysdate;

    Ln_Codigo_Sucursal number:=0;
    Ln_Codigo_Agencia number:=1;
    Ln_Codigo_Moneda number:=1;
    Lv_MismoDia varchar2(1):='S';
    Ln_NumDias number:=0;
    Ln_Per_Gracia number:=0;
    Ln_Per_Gracia1 number:=0;
    Ln_Total_Rubros number(16,2):=0;
    Ln_TotalRub_SV number(16,2):=0;
    Ln_carga_tablas number:=0;
    Ln_Tasa_Interes number(16,2):=0;
    Ln_Mora number(16,2):=0;
    C_IMPCRED ref_cursor;
    C_RUBROS ref_cursor;
    C_TABLA ref_cursor;
    Ln_Tea number(16,8):=0;
    Ln_Tir number(16,8):=0;
    Ln_CodigoGrupo  number:=0;
    Ln_Tipo_Cartera number:=0;
    --para los cursores
    --impuestos
    Ln_codigo_tipo_impuesto number:=0;
    Lv_descripcion varchar2(30):=null;
    Lv_tabla varchar2(30):=null;
    Lv_campo varchar2(30):=null;
    Lv_valor_porc varchar2(30):=null;
    Ln_valor number:=0;
    Ln_valor_total number:=0;
    Lv_modifica_interes varchar2(100):=null;
    --rubros
    Ln_CodigoOtRubAd number:=0;
    Lv_ValorPorcRub varchar2(10):=null;
    Ln_ValorCodigoOtRub number:=0;
    Ln_ValorRubroFlat number:=0;
    Ln_ValorRubro_SV number:=0;
    Ln_ValorRubro_SV_SC number:=0;
    Ln_FormaAplicaRub number:=0;
    Ln_CuenNumeroCuentaRub number:=0;
    Ln_CodigoProdCaptaRub number:=0;
    Ln_TipoCuentaRub varchar2(10):=null;
    lv_tipoCalculo varchar2(10):=null;
    lv_cuecodigo varchar2(10):=null;
    lv_modvalor varchar2(10):=null;

    codigo_transaccion_cap number:=0;
    codigo_concepto_cap    number:=0;
    codigo_producto_cap    number:=0;
    Lv_IdentificacionSocio Varchar2(20):=null;
    Pn_CodigoSucursalSocio number:=0;
    
    Ln_numero_formaliza       number:=0;
    Ln_ValorPoliza            number(16,2):=0;
    Ld_fechaVencimientoPoliza date:=null;
    Ln_Dias_Plazo             number:=0;
    ln_existe_cred            number:=0;
    Ln_ejecutado_proceso      number:=0;
    Lv_extranjero             Varchar2(20):=null;
    Ln_montomaximo            number(16,2):=0;
    Ln_PlazoNumCuotas         number:=Pn_PlazoNumCuotas;
    Pn_Tea                    number(16,8):=0;
    ln_dias_periodo           number:=0;
    lv_nombres_conyuge          varchar2(60):=''; 
    lv_apellidos_conyuge        varchar2(60):=''; 
    lv_cedula_conyuge           varchar2(13):='';
    ln_codigo_est_civil         number(2):=0;

  BEGIN    
    --mod. 20/08/2021 para que se genere el cr?dito ?nicamente si estan ejecutados los procesos autom?ticos.
    BEGIN
        SELECT count(*) 
        into Ln_ejecutado_proceso 
        FROM sifv_control_procesos_auto
        where PRAU_CODIGO=99 
        AND TRUNC(FECHA_PROCESO) = TRUNC(SYSDATE);
    EXCEPTION WHEN NO_DATA_FOUND THEN
        Ln_ejecutado_proceso := 0;      
    END;
   
    -- Prevencion de repeticion de creditos
    BEGIN
      insert into cred_creditos_liquidados values(
      pn_numerocredito,
      Pn_CodigoProducto,
      pn_codigosocio,
      trunc(sysdate),
      sysdate,
      'L',
      Pn_MontoSolicitado
      );
    EXCEPTION WHEN OTHERS THEN
      pv_error:='No se puede generar mas de 1 credito en el dia.';
      pv_mensaje:='No se puede generar mas de 1 credito en el dia.';
      return;
    END;  

    -- Validacion para extranjeros --17/09/2021 por MV.
    Lv_extranjero:=pk_credito_smart.F_SOCIO_ES_EXTRANJERO(Pn_CodigoSocio,pv_error,Pv_Error);
    
    if Lv_extranjero = 'S' THEN
        if Pv_tipo_garantia='04' then 
            IF nvl(Pn_num_ref_garantia,0) = 0 THEN
                pv_error:='Para solicitar un Credito SMART socio extranjero, debe disponer y seleccionar una Poliza.' || Pn_CodigoSocio ||'-'|| Lv_extranjero;
                pv_mensaje:='Para solicitar un Credito SMART socio extranjero, debe disponer y seleccionar una Poliza.' || Pn_CodigoSocio ||'-'|| Lv_extranjero;
                return;
            ELSE
              SELECT ((CAPITAL*90)/100) 
              INTO Ln_montomaximo 
              FROM capta_certificados_deposito 
              WHERE CODIGO_PLAZO = Pn_num_ref_garantia ;
                  
              IF Pn_MontoSolicitado>nvl(Ln_montomaximo,0) THEN
                pv_error:='Monto maximo permitido del Credito SMART, de acuerdo a su Poliza es de : ' || Ln_montomaximo;
                pv_mensaje:='Monto maximo permitido del Credito SMART, de acuerdo a su Poliza es de : ' || Ln_montomaximo;
                return;       
              END IF;
            END IF;
        end if; 
    END IF; 
   
    if Ln_ejecutado_proceso <= 0 then
        pv_error:='No se puede generar creditos sin estar ejecutados los procesos autom?ticos!!!';
        pv_mensaje:='No se puede generar el credito en este momento por favor intente luego de 30 minutos';
        return;
    end if;  
        
    --mod. 19/08/2021
    if Pn_CodigoProducto=61 then --smart
       select count(*)
       into ln_existe_cred
       from cred_creditos cc
       where codigo_socio=Pn_CodigoSocio
       and trunc(fecha_credito)=trunc(sysdate)
       and estado_cred='L'
       and cant_soli=Pn_MontoSolicitado;
           
       if ln_existe_cred>=1 then
           pv_error:='No se puede grabar mas de un credito smart en el dia....!!!';
           pv_mensaje:='No se puede grabar mas de un credito smart en el dia....!!!';
           RETURN;
       end if;
    end if;       
    --fin
    
    --borra los datos del credito pendiente.
    begin
      delete from cred_rubros_tabla where numero_credito=Pn_NumeroCredito;
      delete from cred_tabla_amortiza_contratada where numero_credito=Pn_NumeroCredito;
      delete from cred_observ_estados where numero_credito=Pn_NumeroCredito;
      delete from Cred_Registra_Tasa_Tir_Tea where numero_credito = Pn_NumeroCredito;
      delete from cred_relacion_cuentas_capta where numero_credito = Pn_NumeroCredito;
      delete from cred_garantias_polizas where numero_credito = Pn_NumeroCredito;
      delete from Cred_Activos_Pasivos_Credito where numero_credito = Pn_NumeroCredito;
      delete from Cred_Ingresos_Egresos_Credito where numero_credito = Pn_NumeroCredito;
      delete from Cred_Info_Financiera_Credito where numero_credito = Pn_NumeroCredito;
      delete from cred_creditos where numero_credito=Pn_NumeroCredito;
    exception when others then
      rollback;
      Lv_Error:=sqlerrm;
      Pv_Error:='Error al crear nuevo credito..';
      pv_mensaje:='No se puede generara nuevo credito.. intentelo mas tarde.';
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2. Error al crear nuevo credito..', sysdate
      );
      commit;    
      return;
    end;
          
    --
    begin
      Select mcli_numero_id,codigo_sucursal 
      into Lv_IdentificacionSocio,Pn_CodigoSucursalSocio 
      from socios
      where codigo_socio=Pn_CodigoSocio
      and codigo_empresa=Pn_CodigoEmpresa;
    exception when others then
      rollback;
      Lv_Error:=sqlerrm;
      Pv_Error:='Error al tratar de obtener el numero de identifiacion del socio..';
      pv_mensaje:='No se puede obtener la identificacion del socio.';
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB Error al obtener la cedula y sucursal del socio', sysdate
      );
      commit;    
      return;
    end;
    --PRIMERO VERIFICO SI ES NOVACION DE CREDITO

    if (Pn_NumeroCreditoAnterior1>0 or Pn_NumeroCreditoAnterior2>0) then
      --inserto o actualizo los creditos a novar
      for crenov in (select numero_credito credito_a_novar, sum(capitalcal) saldo_capital_pendiente,sum(interescal) Int_Pend_original from Cred_Tabla_Amortiza_Variable 
                     where numero_credito in (Pn_NumeroCreditoAnterior1,Pn_NumeroCreditoAnterior2)
                     and estadocal='P'
                     and codigo_empresa=Pn_CodigoEmpresa
                     group by numero_credito
                     order by numero_credito)
      loop          
        PK_SOLICITUD_CREDITO.P_REGISTRA_CRED_NOVADO(Pn_CodigoEmpresa, 
                                                    Ln_CodigoUsuario, 
                                                    Pn_CodigoSucursalSocio, 
                                                    crenov.Credito_a_Novar, 
                                                    Pn_CodigoProducto, 
                                                    trunc(sysdate), 
                                                    Pn_MontoSolicitado, 
                                                    crenov.Saldo_Capital_Pendiente, 
                                                    crenov.Int_Pend_Original,
                                                    Pn_NumeroCredito,
                                                    pv_error);
                                                    
        if pv_error is not null then 
            pv_mensaje:='No se puede registrar credito novado.';
            rollback;
            insert into CRED_AUDI_ERROR_CRED_LINEA values (
            Pn_NumeroCredito, pv_error, 'PK_SERVICIOS_WEB2 Error al tratar de registrar credito novado', sysdate
            );
            commit;
            return;    
        end if;
        
        --segundo: Genero la transaccion de deposito de los creditos a novar 
        PK_SOLICITUD_CREDITO.P_GENERA_TRANSACCION_PAGO (Pn_CodigoEmpresa,
                                                        Pn_CodigoSucursalSocio,
                                                        Pn_NumeroCredito,
                                                        Pn_CodigoSocio,
                                                        3,--Pn_codigoUsuarioCaja,
                                                        Pv_Error);
        if pv_error is not null then 
            pv_mensaje:='No se puede generar la transaccion de pago.';
            rollback;
            insert into CRED_AUDI_ERROR_CRED_LINEA values (
            Pn_NumeroCredito, pv_error, 'PK_SERVICIOS_WEB2 Error al generar la transaccion de Pago del credito novado.', sysdate
            );
            commit;
            return;    
        end if;        

      end loop;
      
    end if;

    --Verifica el cupo en vinculado
    Pk_Solicitud_Credito.P_ACTUALIZA_CUPO_VINCULADO(Pn_CodigoEmpresa,
                                                    Pn_MontoSolicitado,
                                                    'L',
                                                    Lv_IdentificacionSocio,
                                                    Lv_error);
    if Lv_error is not null then 
      pv_error:= 'No se puede actualizar el cupo de credito vinculado..';
      pv_mensaje:='No se puede actualizar el cupo de credito vinculado..';
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_error, 'PK_SERVICIOS_WEB2 Error al actualizar cupo de vinculado.', sysdate
      );
      commit;    
      return;
    end if;

    --OBTENGO LA SUCURSAL DEL SOCIO DONDE SE APLICARA EL CREDITO
    begin
      select codigo_sucursal into Ln_Codigo_Sucursal
      from socios
      where codigo_socio=Pn_codigoSocio
      and codigo_empresa=Pn_codigoEmpresa;
    exception when no_data_found then
      Pv_Error:= 'Error al tratar de obtener la sucursal del socio. ';
      pv_mensaje:='NO se puede obtener la sucursal del socio. ';
      lv_error:=sqlerrm;
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, lv_error, 'PK_SERVICIOS_WEB2 Error al tratar de obtener la sucursal del socio.', sysdate
      );
      commit;    
      return;
    end;

    --verifico que el producto este configurado el grupo de credito
    begin
      select codigo_grupo 
      into Ln_CodigoGrupo 
      from Conf_Productos
      where codigo_producto=Pn_CodigoProducto
      and codigo_act_financiera=2
      and codigo_empresa=Pn_CodigoEmpresa;
    exception when no_data_found then
      Pv_Error:= 'Estimado socio(a) existe inconvenientes al generar el credito smart (CodigoGrupo). Por favor comunicarse con cualquier oficina de la Institucion..  ';
      pv_Mensaje:='No se puede generar el credito smart';
      Lv_Error:=sqlerrm;
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al tratar de obtener el grupo contable del credito', sysdate
      );
      commit;    
      return;
    end;

    --verifico que exista creada la cuenta del socio
    BEGIN
      
    Ln_Cuenta_Socio := to_number(Pv_cuenta);
     
    exception when others then
      Pv_Error:= 'Estimado socio(a) ud. no tiene asignada una cuenta. Por favor comunicarse con cualquier oficina de la Institucion..  ';
      pv_mensaje:='Estimado socio(a) ud. no tiene asignada una cuenta. Por favor comunicarse con cualquier oficina de la Institucion..  ';
      Lv_Error:=sqlerrm;
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al tratar de obtener el numero de cuenta del socio', sysdate
      );
      commit;    
      return;
    end;

    --OBTENGO LOS DATOS DE CONFIGURACION DEL PRODUCTO SELECCIONADO
    PK_SOLICITUD_CREDITO.P_CONFIGURACION_PRODUCTO_CRED (0,
                                                        Pn_CodigoEmpresa,
                                                        1, --Codigo_Moneda,
                                                        Pn_CodigoProducto,
                                                        Pn_CodigoSocio,
                                                        Pn_montoSolicitado,
                                                        Pn_PlazoNumCuotas,
                                                        'P',
                                                        Ln_Tasa_Interes,
                                                        Ln_Mora,
                                                        C_IMPCRED,
                                                        Lv_Error);
                                                                                                   
    if Lv_Error is not null then
      Pv_Error:='No se puede generar el credito .. no se puede obtener datos de configuacion del producto.';
      Pv_mensaje:='No se puede generar el credito .. no se puede obtener datos de configuacion del producto.';
      Lv_Error:=sqlerrm;
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB no se puede obtener datos de configuacion del producto', sysdate
      );
      commit;    
      return;
    end if;

    BEGIN
      select '01'||codigo_prov||codigo_cant||codigo_parr
      into lv_destino_geo
      from tes_sb07 t
      where t.codigo_sucursal = ln_codigo_sucursal;
    exception when no_data_found then
      lv_destino_geo:='01010101';
    end;

    --inserto datos en la cabecera del credito.
    BEGIN
        INSERT INTO CRED_CREDITOS VALUES (Pn_NumeroCredito,--numero_credito
                                          Pn_CodigoEmpresa,--codigo_empresa
                                          2,--codigo_act_financiera
                                          1,--codigo_tipo_cli
                                          1,--codigo_moneda
                                          Pn_CodigoProducto,--codigo_producto
                                          Pn_CodigoSocio,--codigo_socio
                                          trunc(Ld_FechaGenera), --fecha_credito
                                          'ME' , --codigo_perioc
                                          'P',--codigo_orirec
                                          'S', --deb_aut
                                          Pn_MontoSolicitado ,--cant_soli
                                          Pn_MontoSolicitado,--tot_innversion
                                          0,--base_credito
                                          Pn_PlazoNumCuotas,--num_cuotas
                                          ln_tasa_interes,--tasa_interes
                                          ln_mora,--mora
                                          'P', --tab_amortiza
                                          0,--tot_dias_mora
                                          0,--tot_num_moras
                                          'L',--estado_cred
                                          'N',--estado
                                          0, --per_gracia
                                          Pn_MontoSolicitado,--capital_porpag
                                          'S',--mismodia
                                          0,--numdias
                                          Ln_CodigoUsuario, --oficre
                                          'Credito Generado via WEB', --obs
                                          Ln_Codigo_Sucursal,--codigo_sucursal
                                          1, --codigo_agencia
                                          'N',--pigper
                                          'S',--interes_fijo --mod. 10/01/2022 mv.
                                          0, --porc_pig
                                          Ld_FechaGenera,--fecini
                                          Ld_FechaGenera,--fecfin
                                          'N', --judicial
                                          Ln_CodigoGrupo, --codigo_grupo
                                          'OT',--codigo_destino_financiero
                                          '12',--codigo_sector
                                          '1223', --codigo_subsector
                                          0, --costo_judicial
                                          0,--notificaciones
                                          0, --gestion_cobro
                                          NULL,--fecha_gestion_cobro
                                          'N', --desem_parc
                                          Pn_MontoSolicitado, --monto_real
                                          Pn_MontoSolicitado, --saldo_capital
                                          Ln_CodigoUsuario, --codigo_usuario
                                          Pn_MontoSolicitado, --monto_acreditado
                                          nvl(Pv_ObsDestEcon,'Credito Generado de forma automatica..'), --obs_descre
                                          'N00',--codigo_industria_nivel1
                                          '020104|00010000001121', --numero_credito_anterior,
                                          '.',--documento_anterior_credito,
                                          'N', --credito_reestructurado,
                                          'N00000', --codigo_industria_nivel2,
                                          'N00N00000000',--codigo_clasificacion_credito
                                          Pn_MontoSolicitado,--Cantidad solicitada por el socio.
                                          6,
                                          '','',0,lv_destino_geo,'','','SERVER-WEB'); --Codigo Sector Economico
    EXCEPTION WHEN OTHERS THEN 
        Pv_Error:='No se puede generar el credito.. completar informaci&oacute;n.';
        pv_mensaje:='No se puede generar el credito.. completar informaci&oacute;n.';
        Lv_Error:=sqlerrm;
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB No puede insertar la informaci&oacute;n en cred_creditos', sysdate
        );
        commit;    
        return;
    END;

    --
    begin
      insert into cred_observ_estados
      values
      (Pn_NumeroCredito, 'L', substr('C.L.' || TRIM(PV_PLATAFORMA) || '/' || PV_ID_DISPOSITIVO,1,500), sysdate);
    exception when others then
      Pv_Error:='Error al insertar Observaciones de credito..';
      pv_mensaje:='Error al insertar Observaciones de credito..';
      Lv_Error:=sqlerrm;
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al insertar Observaciones de credito.', sysdate
      );
      commit;    
      return;
    end;
    

    PK_SERVICIOS_WEB.P_CALCULA_FECHA_PAGO(case when Pv_tipo_garantia='04' then Pn_num_ref_garantia else 0 end,
                                          Pn_codigoempresa,
                                          PD_FECHA_PRIM_PAGO,
                                          Lv_mismoDia,
                                          Ln_PlazoNumCuotas,
                                          Ln_dias_periodo,
                                          Ln_NumDias,
                                          pv_error);
    IF PV_ERROR IS NOT NULL THEN
      pv_mensaje:='No se puede calcular la fecha de pago.';
      RETURN; 
    END IF;

    --GENERA LAS TABLAS DE AMORTIZACION Y RUBROS
    begin
        PK_SOLICITUD_CREDITO.P_TABLAS(Pn_codigoEmpresa,
                 Ln_Codigo_Sucursal,
                 Ln_Codigo_Agencia,
                 Ln_Codigo_Moneda,
                 Pn_CodigoSocio, --Ln_Codigo_Usuario,
                 Ln_Tasa_Interes,
                 Ln_PlazoNumCuotas,
                 ln_dias_periodo,
                 Ln_PlazoNumCuotas,
                 Pn_montoSolicitado,
                 Pn_codigoProducto,
                 Lv_MismoDia,
                 Ln_NumDias,
                 Ln_Per_Gracia,
                 Ln_Per_Gracia1,
                 Pv_tipoAmortizacion,
                 Ln_Total_Rubros,
                 Ln_TotalRub_SV,
                 trunc(sysdate),
                 --
                 Pn_codigoSocio,
                 'N', --Pv_tipo_operacion      in varchar2,--N=nueva, V=novada, E=reestructurada, F=refinanciada
                 0, --Pn_num_cred_novado     in number,
                 0, --Pn_porc_aporte_patri   in number,
                 --                 
                 C_RUBROS,
                 C_TABLA,
                 Pv_Error,
                 Ln_carga_tablas);        

                 --condiciones para los rubros
                 IF Pv_tipo_garantia is not null and Pn_codigo_prod_garantia in (0,2) then --puede ser 04 plazo fijo y 05 productos captacion (0=poliza, 2=certificados, 7=cesantia
                     UPDATE CRED_TABLA_AMORTIZA_TEMP 
                     SET rubros=0
                     WHERE CODIGO_USUARIO=Pn_codigoSocio
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1;
                     
                     delete from cred_rubros_temp 
                     where codigo_ot_rub_ad=3 
                     and codigo_usuario=Pn_codigoSocio;

                     UPDATE CRED_TABLA_AMORTIZA_TEMP 
                     SET TOTAL=CAPITAL+INTERES+RUBROS
                     WHERE CODIGO_USUARIO=Pn_codigoSocio
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1;
                 end if;
                         
        if Pv_Error is not null then 
            lv_error:=Pv_Error;        
            pv_mensaje:='No se puede generar tabla de amortizacion.';

            rollback;
            insert into CRED_AUDI_ERROR_CRED_LINEA values (
            Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al generar la tabla de amortizacion.', sysdate
            );
            commit;    
            return;
        end if;
    EXCEPTION WHEN OTHERS THEN 
        Pv_Error:='No se puede generar tabla de amortizacion.'||sqlerrm;
        pv_mensaje:='No se puede generar tabla de amortizacion.';
        Lv_Error:=sqlerrm;
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar al procedimiento P_TABLAS', sysdate
        );
        commit;    
        return;
    END;
    
    --GRABA LAS TABLAS DE AMORTIZACION Y RUBROS
    begin
        PK_SOLICITUD_CREDITO.P_GRABA_TABLAS ( Pn_CodigoEmpresa,
                                              Ln_Codigo_Moneda,
                                              Pn_CodigoSocio, --- Ln_Codigo_Usuario,
                                              Pn_NumeroCredito);
    exception when others then
        lv_error:=sqlerrm;        
        pv_error:='No se puede grabar tabla de amortizacion.'||sqlerrm;
        pv_mensaje:='No se puede grabar tabla de amortizacion.';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar PK_SOLICITUD_CREDITO.P_GRABA_TABLAS', sysdate
        );
        commit;    
        return;   
    end;
    
    --INSERTA LA CUENTA DE AHORROS
    begin
        INSERT INTO cred_relacion_cuentas_capta values (Pn_NumeroCredito,1,Ln_Codigo_Moneda,Ln_Cuenta_Socio,
                                                        0,0,0,1,0,'S',1,'N');
    exception when others then 
        lv_error:=sqlerrm;        
        pv_error:='No se puede grabar relacion de cuentas en credito...comuniquese con su asesor.'||sqlerrm;
        pv_mensaje:='No se puede grabar relacion de cuentas en credito...comuniquese con su asesor.';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al insertar en cred_relacion_cuentas_capta', sysdate
        );
        commit;    
        return;      
    end;

    --GRABA LOS IMPUESTOS DEL CREDITO
    LOOP
      FETCH C_IMPCRED INTO Ln_codigo_tipo_impuesto,Lv_descripcion,Lv_tabla, Lv_campo, Lv_valor_porc, Ln_valor,Ln_valor_total,Lv_modifica_interes;
      EXIT WHEN C_IMPCRED%NOTFOUND;
        if Ln_codigo_tipo_impuesto is not null then
          begin
              INSERT INTO CRED_IMPUESTOS_CREDITO
              VALUES(Pn_NumeroCredito,Ln_codigo_tipo_impuesto,Lv_valor_porc,Ln_valor,Ln_valor_total,
              'BL_DATCRE','CANSOL',Pn_CodigoEmpresa);
          exception when others then
              lv_error:=sqlerrm;        
              pv_error:='No se puede gragar impuestos del credito.. comuniquese con su asesor'||sqlerrm;
              pv_mensaje:='No se puede gragar impuestos del credito.. comuniquese con su asesor';
              rollback;
              insert into CRED_AUDI_ERROR_CRED_LINEA values (
              Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al tratar de insertar en CRED_IMPUESTOS_CREDITO', sysdate
              );
              commit;    
              return;            
          end;
        end if;
    END LOOP;
    CLOSE C_IMPCRED;

    --GRABA LOS RUBROS DEL CREDITO DE ACUERDO AL PRODUCTO DE CREDITO
    LOOP
      FETCH C_RUBROS INTO Ln_FormaAplicaRub,Ln_CodigoOtRubAd,Lv_descripcion,Ln_CodigoProdCaptaRub,
                          Ln_CuenNumeroCuentaRub,Lv_tabla,Lv_campo,Lv_ValorPorcRub,Ln_ValorCodigoOtRub,
                          Ln_ValorRubroFlat,Ln_ValorRubro_SV,Ln_ValorRubro_SV_SC,
                          lv_tipoCalculo,lv_cuecodigo,lv_modvalor,Ln_TipoCuentaRub;
      EXIT WHEN C_RUBROS%NOTFOUND;
        BEGIN
            PK_SOLICITUD_CREDITO.P_GRABA_RUBROS_CRED ( Pn_CodigoEmpresa,
                                                       Ln_CodigoOtRubAd,
                                                       Lv_ValorPorcRub,
                                                       Ln_ValorCodigoOtRub,
                                                       Ln_ValorRubroFlat,
                                                       Ln_ValorRubro_SV,
                                                       Ln_ValorRubro_SV_SC,
                                                       Ln_FormaAplicaRub,
                                                       Ln_CuenNumeroCuentaRub,
                                                       Ln_CodigoProdCaptaRub,
                                                       Pn_CodigoSocio,
                                                       Ln_TipoCuentaRub,
                                                       Pn_NumeroCredito);
        EXCEPTION WHEN OTHERS THEN 
          lv_error:=sqlerrm;        
          pv_error:='No se puede grabar rubros de credito.. comuniquese con su asesor..'||sqlerrm;
          pv_mensaje:='No se puede grabar rubros de credito.. comuniquese con su asesor..';
          rollback;
          insert into CRED_AUDI_ERROR_CRED_LINEA values (
          Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar PK_SOLICITUD_CREDITO.P_GRABA_RUBROS_CRED', sysdate
          );
          commit;    
          return;          
        END;
    END LOOP;
    CLOSE C_RUBROS;   

    BEGIN
      SELECT CODIGO
      INTO LN_TIPO_CARTERA
      FROM bce_seg_oper_creditos
      WHERE CODIGO_SEGMENTO=Ln_CodigoGrupo
      AND Pn_MontoSolicitado BETWEEN RANGOINICIAL AND RANGOFINAL;
    exception when no_data_found then
      Pv_Error:= 'Estimado socio(a) existe inconvenientes al generar el credito smart (Tipo de Cartera). Por favor comunicarse con cualquier oficina de la Institucion..  ';
      pv_mensaje:='Estimado socio(a) existe inconvenientes al generar el credito smart (Tipo de Cartera). ';
      lv_error:=sqlerrm;        
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al obtener el tipo de cartera.', sysdate
      );
      commit;    
      return;          
    end;
  
    P_TEA(Pn_NumeroCredito,PN_TEA,Ln_Tir,PV_ERROR);
 
    PN_TEA:=ROUND(PN_TEA*100,2);
    Ln_Tir:=ROUND(Ln_Tir*100,2);
    
    BEGIN
      select MAX(TEA_BC) 
      into ln_tea
      from bce_seg_oper_creditos s
      where s.codigo_segmento = Ln_CodigoGrupo
      and Pn_MontoSolicitado BETWEEN  RANGOINICIAL and RANGOFINAL;
    exception when others then 
        lv_error:=sqlerrm;        
        pv_error:='No se puede obtener el TEA.. comuniquese con su asesor..'||sqlerrm;
        pv_mensaje:='No se puede obtener el TEA.. comuniquese con su asesor..';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al obtener el TEA.', sysdate
        );
        commit;    
        return;          
    end;
        --validacion TEA BANCO CENTRAL
    IF (NVL(PN_TEA,0) > nvl(ln_tea,0)) THEN
      PV_ERROR:='Del Credito Actual supera el porcentaje del valor del TEA BANCO CENTRAL '||Ln_Tea;
      pv_mensaje:='Del Credito Actual supera el porcentaje del valor del TEA BANCO CENTRAL '||Ln_Tea;
      lv_error:=PV_ERROR;        
      rollback;
      insert into CRED_AUDI_ERROR_CRED_LINEA values (
      Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB NVL(PN_TEA,0) > nvl(ln_tea,0)', sysdate
      );
      commit;    
      return;          
    END IF;

    begin
        INSERT INTO CRED_REGISTRA_TASA_TIR_TEA VALUES (Pn_CodigoEmpresa,Pn_NumeroCredito,Pn_Tea,Ln_Tir,SYSDATE);
        exception when others then 
        lv_error:=sqlerrm;        
        pv_error:='No se puede registrar TEA.. comuniquese con su asesor..'||sqlerrm;
        pv_mensaje:='No se puede registrar TEA.. comuniquese con su asesor..';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error no se puede insertar CRED_REGISTRA_TASA_TIR_TEA', sysdate
        );
        commit;    
        return;          
    end;

    begin
        INSERT INTO CRED_REGISTRA_SEGMENTO_CRED_BC VALUES (Pn_CodigoEmpresa,Pn_NumeroCredito,
                                                          LN_TIPO_CARTERA,
                                                          Ln_CodigoGrupo,SYSDATE);
    exception when others then 
        lv_error:=sqlerrm;        
        pv_error:='No se puede registrar SEGMENTO BC.. comuniquese con su asesor..'||sqlerrm;
        pv_mensaje:='No se puede registrar SEGMENTO BC.. comuniquese con su asesor..';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error no se puede insertar CRED_REGISTRA_SEGMENTO_CRED_BC', sysdate
        );
        commit;    
        return;          
    end;

    



    --Genero la transaccion en captaciones de acreditacion del credito
    BEGIN
        SELECT CODIGO_TRANSACCION,CODIGO_CONCEPTO,CODIGO_PRODUCTO
        into codigo_transaccion_cap,codigo_concepto_cap,codigo_producto_cap
        FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
        WHERE ID_TRANSA=3
        AND  CODIGO_ACT_FINANCIERA=1
        AND CODIGO_MONEDA=Ln_Codigo_Moneda
        AND CODIGO_TIPO_CLI=1
        and codigo_producto = 1;
    EXCEPTION WHEN OTHERS THEN
        lv_error:=sqlerrm;        
        pv_error:='No se pueden obtener transaccion para acreditacion del credito..'||sqlerrm;
        pv_mensaje:='No se pueden obtener transaccion para acreditacion del credito..';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB No se pueden obtener transaccion para acreditacion del credito..', sysdate
        );
        commit;    
        return;  
    END;
    
    begin
        Select mcli_numero_id,codigo_sucursal 
        into Lv_IdentificacionSocio,Pn_CodigoSucursalSocio 
        from socios
        where codigo_socio=Pn_CodigoSocio
        and codigo_empresa=Pn_CodigoEmpresa;
    exception when others then
        lv_error:=sqlerrm;        
        pv_error:='No se pueden obtener el numero de identificacion y sucursal del socio.. comunique a su asesor.'||sqlerrm;
        pv_mensaje:='No se pueden obtener el numero de identificacion y sucursal del socio.. comunique a su asesor.';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB No se pueden obtener el numero de identificacion y sucursal del socio..', sysdate
        );
        commit;    
        return;     
    end;
    
    PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_CodigoEmpresa,
                                         1,
                                         1,--Tipo_Cliente,
                                         codigo_producto_cap,
                                         Ln_Codigo_Moneda,
                                         codigo_concepto_cap,
                                         Ln_Cuenta_Socio, --cuenta
                                         Lv_IdentificacionSocio, --cedula
                                         codigo_transaccion_cap,
                                         Pn_NumeroCredito,
                                         Pn_MontoSolicitado,
                                         0,
                                         '.',
                                         Ln_Codigo_Sucursal,
                                         Ln_Codigo_Agencia,
                                         'inspiron',
                                         Ln_CodigoUsuario,
                                         Pn_CodigoSucursalSocio,--sucursal del socio
                                         NULL,
                                         Ln_numeroTRX,
                                         Lv_Error);
    if Lv_Error is not null then
        pv_error:='No se puede grabar transaccion..comuniquese con su asesor.. '||sqlerrm;
        pv_mensaje:='No se puede grabar transaccion..comuniquese con su asesor..';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar PK_GENERA_MOVIMIENTOS.P_TRANSACCION (pt)', sysdate
        );
        commit;    
        return;  
    end if;

     --GENERA LAS TRANSACCIONES DE ACUERDO A LOS RUBROS FLAT
    PK_SOLICITUD_CREDITO.P_GENERA_TRANSA_RUBROS ( Pn_CodigoEmpresa,
                                                  Ln_Codigo_Moneda,
                                                  Ln_Codigo_Sucursal,
                                                  Ln_Codigo_Agencia,
                                                  Ln_CodigoUsuario,
                                                  Pn_NumeroCredito,
                                                  Pn_CodigoSocio,
                                                  Lv_Error);
    if Lv_Error is not null then
        pv_error:=lv_error;
        pv_mensaje:='No se puede grabar transaccion de rubros..comuniquese con su asesor..';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar PK_SOLICITUD_CREDITO.P_GENERA_TRANSA_RUBROS', sysdate
        );
        commit;    
        return;  
    end if;
                                                  
    begin
        insert into cred_web_creditos
        values
          (Pn_codigoEmpresa, Pn_NumeroCredito, Pn_codigoSocio, Pn_codigoProducto, Pn_montoSolicitado, Pn_PlazoNumCuotas, Pn_Cod_DestinoEcon, Pv_Desc_DestinoEcon);
    exception when others then 
        pv_error:=sqlerrm;
        pv_mensaje:='No se puede insertar datos del credito en web ..comuniquese con su asesor..';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al insertar en cred_web_creditos', sysdate
        );
        commit;    
        return;  
    
    end;
    --CONTABILIZA EL CREDITO
    IF PV_ERROR IS NULL THEN
      
      PK_SERVICIOS_WEB.P_CONTABILIZA_CREDITO( Pn_CodigoEmpresa,
                                              Ln_Codigo_Moneda,
                                              Ln_CodigoGrupo,
                                              Pn_CodigoProducto,
                                              Ln_CodigoUsuario,
                                              Pn_NumeroCredito,
                                              Pn_MontoSolicitado,
                                              Ln_Codigo_Sucursal,
                                              Pv_Error);
      if Pv_Error is not null then
        Lv_Error:=pv_error;
        pv_mensaje:='Estimado socio(a) existe inconvenientes al generar el credito smart (Contabilidad). Por favor comunicarse con cualquier oficina de la Institucion..  ';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar PK_SERVICIOS_WEB.P_CONTABILIZA_CREDITO', sysdate
        );
        commit;    
        return;  
      end if;
      
      
    END IF;

    
    Pk_Solicitud_Credito.P_GENERA_PAGO_TOTAL (Pn_CodigoEmpresa,
                                              Pn_CodigoSucursalSocio,
                                              Pn_NumeroCredito,
                                              Pn_CodigoSocio,
                                              3,--Pn_codigoUsuarioCaja,
                                              Pv_Error);
    if Pv_Error is not null then
        Lv_Error:=pv_error;
        Pv_mensaje:='Estimado socio(a) existe inconvenientes al generar el PAGO TOTAL. Por favor comunicarse con cualquier oficina de la Institucion..  ';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar Pk_Solicitud_Credito.P_GENERA_PAGO_TOTAL', sysdate
        );
        commit;    
        return;  
    end if;
    
    --graba la garantia bajo poliza
    if Pn_num_ref_garantia>0 then
      begin
        select mcli_nombres,mcli_apellidos, codigo_numero_id
        into lv_nombres_conyuge, lv_apellidos_conyuge, lv_cedula_conyuge
        from socios_datos_conyuges 
        where codigo_socio=Pn_CodigoSocio;
      exception when others then
        lv_nombres_conyuge:='';
        lv_apellidos_conyuge:='';
        lv_cedula_conyuge:='';
      end;
      
      begin
        select codigo_estado_civil
        into ln_codigo_est_civil
        from socios
        where codigo_socio=Pn_codigoSocio;
      exception when others then
        ln_codigo_est_civil:='';
      end;
      
      SELECT SEC_FORMALIZA_GAR.nextval
      INTO   Ln_numero_formaliza
      FROM   sys.dual;
      /* comentario el 24/10/2022 no se encuentra sentido de la consulta
      IF Pv_tipo_garantia='04' then 
          begin
            select capital 
            into Ln_ValorPoliza 
            from Capta_Certificados_Deposito
            where codigo_plazo=Pn_num_ref_garantia
            and codigo_empresa=Pn_CodigoEmpresa;
          exception when no_data_found then
            Ln_ValorPoliza:=0;
          when others then
            Lv_Error:=sqlerrm;
            pv_error:=lv_error;
            pv_mensaje:='Error al tratar de obtener el valor de la poliza.. comuniquese con su asesor. ';
            rollback;
            insert into CRED_AUDI_ERROR_CRED_LINEA values (
            Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al tratar de obtener el valor de la poliza', sysdate
            );
            commit;    
            return;        
          end;  
      end if;
      */
      begin
        INSERT INTO CRED_GARANTIAS_CREDITOS VALUES (
          Pv_tipo_garantia,
          Pn_codigoSocio,
          Pn_numeroCredito,
          Pn_CodigoEmpresa, 
          'N',
          lv_apellidos_conyuge, --Pv_Apellidos_cony_socio,
          lv_nombres_conyuge, --Pv_Nombres_cony_socio,
          lv_cedula_conyuge, --Pv_Cedula_cony_socio,
          ln_codigo_est_civil, --Pn_Estado_civil_socio,
          0, --numero de formalizacion,
          3, 
          sysdate,
          substr(PV_ID_DISPOSITIVO,1,60)
          ); 
      exception when others then
        pv_error:='Error al momento de guardar el tipo de garantia: ' || sqlerrm;
        pv_mensaje:='Error al momento de guardar el tipo de garantia.' || pv_tipo_garantia;
        return;
      end;
      
      IF Pv_tipo_garantia='04' then 
          begin  
              insert into cred_garantias_polizas
                values
                (Pn_numeroCredito, Pn_num_ref_garantia, Ln_numero_formaliza , Pn_codigoEmpresa, Pn_MontoSolicitado, 'Garantia por Credito Smart Nro: ' || Pn_NumeroCredito);
          exception when others then
              Lv_Error:=sqlerrm;
              pv_error:=lv_error;
              pv_mensaje:='Error al tratar de insertar las garantias de poliza.. comuniquese con su asesor. ';
              rollback;
              insert into CRED_AUDI_ERROR_CRED_LINEA values (
              Pn_NumeroCredito, Lv_Error, 'PK_CREDITO_SMART.P_GENERA_CREDITO_WEB_LINEA Error al tratar de insertar en cred_garantias_polizas', sysdate
              );
              commit;    
              return;       
          end;
      end if; --garantia con poliza 
      
      --garantia con cuentas 
      IF Pv_tipo_garantia='05' then 
          begin  
              insert into cred_garantias_cuentas
                values
                (Pn_numeroCredito,Pn_codigoEmpresa,Pn_CodigoSocio, Pn_codigo_prod_garantia, 
                Pn_num_ref_garantia, Pn_MontoSolicitado,'Garantia por Credito Smart Nro: ' || Pn_NumeroCredito, Ln_numero_formaliza);
              
              --bloquea el valor de la garantia.
              P_BLOQUEA_VALOR_CUENTAS(Pn_num_ref_garantia, --PN_CUEN_NUMERO_CUENTA   IN NUMBER,
                                      1, -- PN_CODIGO_MONEDA        IN NUMBER,
                                      Pn_codigo_prod_garantia, --PN_CODIGO_PRODUCTO      IN NUMBER,
                                      9, --PN_CODIGO_BLOQUEO       IN NUMBER,
                                      Pn_MontoSolicitado, --PN_VALOR_BLOQUEO        IN NUMBER,
                                      PV_ERROR);
              if pv_error is not null then
                  pv_mensaje:='Error al tratar de bloquear el valor de la cuenta.. comuniquese con su asesor. ';
                  rollback;
                  insert into CRED_AUDI_ERROR_CRED_LINEA values (
                  Pn_NumeroCredito, Pv_Error, 'PK_CREDITO_SMART.P_GENERA_CREDITO_WEB_LINEA Error al tratar de bloquear valor de cuenta', sysdate
                  );
                  commit;    
                  return;       
              end if;
          exception when others then
              Lv_Error:=sqlerrm;
              pv_error:=lv_error;
              pv_mensaje:='Error al tratar de insertar las garantias con cuentas.. comuniquese con su asesor. ';
              rollback;
              insert into CRED_AUDI_ERROR_CRED_LINEA values (
              Pn_NumeroCredito, Lv_Error, 'PK_CREDITO_SMART.P_GENERA_CREDITO_WEB_LINEA Error al tratar de insertar en cred_garantias_cuentas', sysdate
              );
              commit;    
              return;       
          end;
          
      end if; --garantia con cuentas       

    end if;  --si tiene garantia

    --inserta la informacion financiera del socio
    Pk_Servicios_Web.CARGA_INFORMACION_FINANCIERA (Pn_NumeroCredito,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoSocio,
                                                   Pv_Error);
    if Pv_Error is not null then
        Lv_Error:=pv_error;
        pv_mensaje:='No se puede cargar la informacion financiera... Por favor comunicarse con cualquier oficina de la Institucion..  ';
        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar Pk_Solicitud_Credito.P_GENERA_PAGO_TOTAL', sysdate
        );
        commit;    
        return;  
    end if;  

    ---graba auditoria
    PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA('CREDITO_LINEA', --PV_SERVICIO          IN VARCHAR2,
                                       PV_PLATAFORMA, 
                                       PV_ID_DISPOSITIVO, 
                                       Pn_CodigoSocio,
                                       0, --PN_CUEN_NUMERO_CUENTA,
                                       Pn_CodigoProducto,
                                       Pn_NumeroCredito, --PN_CODIGO_MOVIMIENTO IN NUMBER,
                                       to_char(Pn_NumeroCredito),    
                                       Pv_error);
    if pv_error is not null then
        Lv_Error:=pv_error;
        Pv_mensaje:='No se puede grabar auditoria... Por favor comunicarse con cualquier oficina de la Institucion..  ';

        rollback;
        insert into CRED_AUDI_ERROR_CRED_LINEA values (
        Pn_NumeroCredito, Lv_Error, 'PK_SERVICIOS_WEB2 Error al llamar PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA', sysdate
        );
        commit;    
        return;  
    end if;

  EXCEPTION WHEN OTHERS THEN
    lv_error:=(sqlerrm);
    pv_mensaje:='Error al tratar de liquidar el credito... comuniquese con su asesor..';
    rollback;
    insert into CRED_AUDI_ERROR_CRED_LINEA values (
    Pn_NumeroCredito, lv_error, 'Error General en Liquidacion Credito', sysdate
    );
    commit;
  END P_GENERA_CREDITO_WEB_LINEA;

  -----------------------------------------
  PROCEDURE P_GENERA_TABAMORTIZA(Pn_codigoEmpresa           in number,
                                 Pn_codigoSocio             in number,
                                 Pn_codigoProducto          in number,
                                 Pn_montoSolicitado         in number,
                                 Pn_PlazoNumCuotas          in out number,
                                 Pv_tipoAmortizacion        in varchar2,
                                 Pv_tipo_garantia           in varchar2,
                                 Pn_codigo_prod_garantia    in number,
                                 Pn_num_ref_garantia        in number, 
                                 C_IMPCRED                  out ref_cursor,
                                 C_RUBROS                   out ref_cursor,
                                 C_TABLA                    out ref_cursor,
                                 Pv_Error                   out varchar2,
                                 PD_FECHA_PRIM_PAGO         IN DATE DEFAULT sysdate)
  IS
      Ln_Codigo_Sucursal number:=0;
      Ln_Codigo_Agencia number:=1;
      Ln_Codigo_Moneda number:=1;
      Ln_Codigo_Usuario number:=Pn_codigoSocio;
      Ln_Tasa_Interes number(16,2):=0;
      Lv_MismoDia varchar2(1):='S';
      Ln_NumDias number:=0;
      Ln_Per_Gracia number:=0;
      Ln_Per_Gracia1 number:=0;
      Ln_Total_Rubros number(16,2):=0;
      Ln_TotalRub_SV number(16,2):=0;
      Ln_carga_tablas number:=0;
      --Pv_Error varchar2(200):=null;
      Ln_Mora number(16,2):=0;
      ld_fecha_vencimiento_poliza date:=null;
      ln_dias_periodo   number:=0;
  BEGIN
  
      select codigo_sucursal 
      into Ln_Codigo_Sucursal 
      from socios where codigo_socio=Pn_codigoSocio 
      and codigo_empresa=Pn_codigoEmpresa;

      PK_SOLICITUD_CREDITO.P_CONFIGURACION_PRODUCTO_CRED (0,
                                                          Pn_CodigoEmpresa,
                                                          Ln_Codigo_Moneda,
                                                          Pn_CodigoProducto,
                                                          Pn_CodigoSocio,
                                                          Pn_montoSolicitado,
                                                          Pn_PlazoNumCuotas,
                                                          'P',
                                                          Ln_Tasa_Interes,
                                                          Ln_Mora,
                                                          C_IMPCRED,
                                                          Pv_Error);  
       If Pv_Error is not null then
          return;
       end if;
       

       PK_SERVICIOS_WEB.P_CALCULA_FECHA_PAGO(case when Pv_tipo_garantia='04' then Pn_num_ref_garantia else 0 end,
                                             Pn_codigoempresa,
                                             PD_FECHA_PRIM_PAGO,
                                             Lv_mismoDia,
                                             Pn_PlazoNumCuotas,
                                             Ln_dias_periodo,
                                             Ln_NumDias,
                                             pv_error);
       
       if pv_error is not null then
          return; 
       end if; 
                                
       PK_SOLICITUD_CREDITO.P_TABLAS(Pn_codigoEmpresa,
                 Ln_Codigo_Sucursal,
                 Ln_Codigo_Agencia,
                 Ln_Codigo_Moneda,
                 Ln_Codigo_Usuario,
                 Ln_Tasa_Interes,
                 Pn_PlazoNumCuotas,
                 ln_dias_periodo,
                 Pn_PlazoNumCuotas,
                 Pn_montoSolicitado,
                 Pn_codigoProducto,
                 Lv_MismoDia,
                 Ln_NumDias,
                 Ln_Per_Gracia,
                 Ln_Per_Gracia1,
                 Pv_tipoAmortizacion,
                 Ln_Total_Rubros,
                 Ln_TotalRub_SV,
                 trunc(sysdate),
                 --
                 Pn_codigoSocio,
                 'N', --Pv_tipo_operacion      in varchar2,--N=nueva, V=novada, E=reestructurada, F=refinanciada
                 0, --Pn_num_cred_novado     in number,
                 0, --Pn_porc_aporte_patri   in number,
                 --                 
                 C_RUBROS,
                 C_TABLA,
                 Pv_Error,
                 Ln_carga_tablas);


                 IF Pv_tipo_garantia is not null and Pn_codigo_prod_garantia in (0,2) then --puede ser 04 plazo fijo y 05 productos captacion
                     UPDATE CRED_TABLA_AMORTIZA_TEMP 
                     SET rubros=0
                     WHERE CODIGO_USUARIO=Ln_Codigo_Usuario
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1;
                     
                     delete from cred_rubros_temp 
                     where codigo_ot_rub_ad=3 
                     and codigo_usuario=Ln_Codigo_Usuario;

                     UPDATE CRED_TABLA_AMORTIZA_TEMP 
                     SET TOTAL=CAPITAL+INTERES+RUBROS
                     WHERE CODIGO_USUARIO=Ln_Codigo_Usuario
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1;
                        
                     OPEN C_RUBROS FOR
                     SELECT forma_aplica, codigo_ot_rub_ad, descripcion, codigo_producto_capta, cuen_numero_cuenta,
                            tabla, campo, porc_valor, valor, valor_total_flat, valor_total_dist_cansol, valor_total_dist_salcap,
                            tipo_calculo, cue_codigo, modifica_valor, tipo_cta
                     from cred_rubros_temp
                     WHERE CODIGO_USUARIO=Ln_Codigo_Usuario
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1
                     order by codigo_ot_rub_ad;

                     OPEN C_TABLA FOR
                     SELECT A.ORDEN_CUOTA,to_char(A.FECHA_VENCE,'dd/mm/yyyy') FECHA_VENCE,ROUND(A.SALDO,2) SALDO,ROUND(A.CAPITAL,2) CAPITAL,ROUND(A.INTERES,2) INTERES,ROUND(A.PAGO,2) PAGO,
                            ROUND(A.RUBROS,2) RUBROS,ROUND(A.TOTAL,2)TOTAL FROM CRED_TABLA_AMORTIZA_TEMP  A
                     WHERE CODIGO_USUARIO=Ln_Codigo_Usuario
                     AND CODIGO_MONEDA=1
                     AND CODIGO_EMPRESA=1
                     order by TO_NUMBER(orden_CUOTA);                     
                 end if;       

   

                          
  commit;      
  END P_GENERA_TABAMORTIZA;
 
 
 --=======================================================================
  --=======================================================================
  PROCEDURE P_LISTA_OFICIALES(Pv_error             out varchar2,
                              C_LISTA_OFICIALES     out ref_cursor)
	IS
	BEGIN
		open C_LISTA_OFICIALES FOR
		select
			sus.CODIGO_USUARIO,
			sus.USU_APELLIDOS,
			sus.USU_NOMBRES,
			sus.USU_CARGO,
			sus.CODIGO_SUCURSAL,
			sus.EMAIL,
			sus.USER_DIRECTORIO_ACTIVO
			FROM sifv_usuarios_sistema sus
			WHERE sus.ESTADO = 'A'
			AND sus.USU_FECHA_EXPIRACION > sysdate
			AND sus.CODIGO_USUARIO IN(
			select
			sur.CODIGO_USUARIO
			from SIFV_USUARIOS_ROLES sur
			WHERE sur.CODIGO_ROL = 'OFC_SR'
			OR sur.CODIGO_ROL = 'OFC_JR'
			);
		
	EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: ' || sqlerrm;
  END P_LISTA_OFICIALES;  
end PK_CREDITO_SMART;
/
