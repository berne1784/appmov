  PROCEDURE P_ORDENA_TRANSAC_WEB(PN_CUEN_NUMERO_CUENTA      IN NUMBER,
                                 PN_CODIGO_SOCIO            IN NUMBER,
                                 PN_CODIGO_PRODUCTO         IN NUMBER,
                                 PN_CODIGO_ACT_FINANCIERA   IN NUMBER,
                                 PN_CODIGO_TRANSACCION      IN NUMBER,
                                 PN_CODIGO_CONCEPTO         IN NUMBER,
                                 PN_TOTAL_TRANSA            IN NUMBER,
                                 PV_MOVI_OBSERVAC           IN VARCHAR2,
                                 PV_NOMBRE_BENEFICIARIO     IN VARCHAR2,
                                 PV_CEDULA_BENEFICIARIO     IN VARCHAR2,
                                 PV_ESTADO                  IN VARCHAR2,
                                 PV_DISPOSITIVO             IN VARCHAR2,
                                 PV_LATITUD                 IN VARCHAR2,
                                 PV_LONGITUD                IN VARCHAR2,
                                 PV_PLATAFORMA              IN VARCHAR2,
                                 PV_ID_DISPOSITIVO          IN VARCHAR2,
                                 Pn_codigo_bloqueo          IN NUMBER,
                                 Pv_numero_celular          IN VARCHAR2,
                                 Pv_correo_electronico      in VARCHAR2,
                                 Pv_Lugar_Transaccion       in VARCHAR2,
                                 Pv_numero_autorizacion     OUT VARCHAR2,
                                 Pv_error                   out varchar2)
  IS 
      lv_numero_autorizacion     varchar2(30):=null;
      lv_texto_encriptado        varchar2(200):=null;
      lv_genera                  varchar2(1):='S';
      ln_existe                  number:=0;
      Ln_saldo_disp              number:=0;
      Lv_RespuestaMensajeria     varchar2(900):=null;
      Lv_Mensaje_Celular         varchar2(400):=null;
      Lv_Numero_Celular          varchar2(15):=null;
      lv_mensaje_correo          varchar2(700):=null;
      lv_fecha_hora              varchar2(30):=null;
      lv_fecha_hora_hasta        varchar2(30):=null;
      lv_nombre_ordena_transa    varchar2(500):=null;

      ln_existe_persona                  number:=0;
      lv_es_socio                        varchar2(1); 
      lv_e_mail                          varchar2(60):=null; 
      lv_firm_telefonos                  varchar2(10):=null;    
      ln_existe_firmante                 number:=0;  
      ln_cupo_maximo                     number:=0;
  BEGIN
      lv_nombre_ordena_transa:=f_nombre_socio(PN_CODIGO_SOCIO);
      
      --ESTE IF SIRVER SOLO PARA VALIDAR EL CUPO DE RETIRO SMART VENTANILLA SOLO CUANDO HACEN DESDE LA APP
      IF Pv_Lugar_Transaccion NOT IN ('ATM') AND PV_DISPOSITIVO='APP' THEN
        begin
            select cupo_maximo 
            into ln_cupo_maximo
            from socios_det_serv_contratados
            where cuen_numero_cuenta=PN_CUEN_NUMERO_CUENTA 
            and codigo_producto=1 --ahorros  
            and codigo_servicio=6; --6=orden de retiro 
            
        exception when others then
            ln_cupo_maximo:=200;
        end;
        
        if ln_cupo_maximo<PN_TOTAL_TRANSA then 
           Pv_error:='Estimado Socio su cupo maximo para orden de retiro es de: $' || ln_cupo_maximo;
           return;
        end if;     
      END IF;          
      
      
      --ESTE IF SIRVER SOLO PARA VALIDAR EL CUPO DE RETIRO SMART ATM SOLO CUANDO HACEN DESDE LA APP
      IF Pv_Lugar_Transaccion IN ('ATM') AND PV_DISPOSITIVO='APP' THEN
          begin
              select cupo_maximo 
              into ln_cupo_maximo
              from socios_det_serv_contratados
              where cuen_numero_cuenta=PN_CUEN_NUMERO_CUENTA 
              and codigo_producto=1 --ahorros  
              and codigo_servicio=7; --7=orden de retiro atm
          exception when others then
              ln_cupo_maximo:=200;
          end;

          if ln_cupo_maximo<PN_TOTAL_TRANSA then 
              Pv_error:='Estimado Socio su cupo maximo para orden de retiro ATM es de: $' || ln_cupo_maximo;
              return;
          end if;     

          if PN_TOTAL_TRANSA>Ln_Cupo_maximo then
              Pv_error:='Limite de retiro ATM excedido. Su cupo maximo de retiro ATM es de: $' || ln_cupo_maximo;
              return;
          end if;     

          if PN_TOTAL_TRANSA>600 then--maximo 600 el retiro en atm
              Pv_error:='Limite de retiro ATM excedido. Su cupo maximo de retiro ATM es de: $' || ln_cupo_maximo;
              return;
          end if;
              
      END IF;          
      
      
      --obtiene saldo de la cuenta
      select F_SALDO_CUENTA(1,Pn_cuen_numero_cuenta,Pn_codigo_producto,1)
      into Ln_saldo_disp
      from dual;
        
      if Ln_saldo_disp < PN_TOTAL_TRANSA then 
         Pv_error:='Saldo insuficiente para realizar la transaccion..';
         return;
      end if;

      --bloquea el saldo de la cuenta.
      begin
        p_bloquea_valor_cuentas(pn_cuen_numero_cuenta,
                                1, --codigo_moneda,
                                pn_codigo_producto,
                                12, -- codigo de bloqueo
                                PN_TOTAL_TRANSA,
                                pv_error);
      exception when others then 
         Pv_error:='-PK_SERVICIOS_WEB-Error al intentar bloquear la cuenta..' || sqlerrm;
         return; 
      end;      
      --GENERA NUMERO AUTORIZACION
      WHILE lv_genera='S'
      LOOP
          lv_numero_autorizacion:=lpad(trunc((dbms_random.value(0, 999999)),0),6,'0')||pn_codigo_socio;
          --valida que no se repita el codigo de autorizacion
          select count(numero_autorizacion)
          into ln_existe
          from CAPTA_TRANSA_AUTORIZA_WEB
          where numero_autorizacion=lv_numero_autorizacion;
          
          if ln_existe=0 then 
             lv_genera:='N';
          end if;      
      END LOOP;    

      Pv_numero_autorizacion:=lv_numero_autorizacion;
      
      --ENCRIPTA EL NUMERO DE AUTORIZACION
      P_ENCRIPTA(Pv_numero_autorizacion, --texto encripta
                 lv_texto_encriptado,
                 Pv_error
                 );
                                               
      INSERT INTO CAPTA_TRANSA_AUTORIZA_WEB
      VALUES (
      lv_texto_encriptado,
      PN_CUEN_NUMERO_CUENTA,
      PN_CODIGO_SOCIO,
      PN_CODIGO_PRODUCTO,
      PN_CODIGO_ACT_FINANCIERA,
      PN_CODIGO_TRANSACCION,
      PN_CODIGO_CONCEPTO,
      PN_TOTAL_TRANSA,
      SYSDATE,
      PV_MOVI_OBSERVAC,
      PV_NOMBRE_BENEFICIARIO,
      PV_CEDULA_BENEFICIARIO,
      PV_ESTADO,
      PV_DISPOSITIVO,
      PV_LATITUD,
      PV_LONGITUD,
      PV_PLATAFORMA,
      PV_ID_DISPOSITIVO,
      NULL, --FECHA_CAMBIO_ESTADO   DATE,
      NULL, --PN_CODIGO_MOVIMIENTO     NUMBER
      Pn_codigo_bloqueo,
      Pv_numero_celular,
      Pv_correo_electronico,
      Pv_Lugar_Transaccion
      );   

      ---graba auditoria
      PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA('SOLI_ORDEN_RETIRO', --PV_SERVICIO          IN VARCHAR2,
                                         PV_PLATAFORMA, 
                                         PV_ID_DISPOSITIVO, 
                                         PN_CODIGO_SOCIO,
                                         PN_CUEN_NUMERO_CUENTA,
                                         PN_CODIGO_PRODUCTO,
                                         0, --PN_CODIGO_MOVIMIENTO IN NUMBER,
                                         lv_texto_encriptado,    
                                         Pv_error);
      if pv_error is not null then
         return;
      end if;
      -- 29/03/2022 SSEE Piden fecha de vigencia desde hasta
      lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI');
      lv_fecha_hora_hasta:=to_char(sysdate+1,'dd/mm/yyyy HH24:MI');
     
      --envia correo electronico.
      begin
             
           lv_mensaje_correo:='Estimado Socio(a), informamos a Ud. que se ha ejecutado satisfactoriamente 
           la &#243;rden de Retiro al Sr(a). <b>' || PV_NOMBRE_BENEFICIARIO || '</b><br>' ||
           '# Autorizaci&#243;n: <b>' || Pv_numero_autorizacion || '</b><br>' ||
           'Valor Transacci&#243;n: <b>' || PN_TOTAL_TRANSA || '</b><br>' ||
           'Observaciones: <b>' || PV_MOVI_OBSERVAC || '</b><br>' ||
           'Fecha de vigencia: <br>' ||
           'Desde: <b>' || lv_fecha_hora || '</b> Hasta: <b>' || lv_fecha_hora_hasta || '</b><br>' ||
           'Gracias por utilizar los servicios de su cooperativa CREA.';

             --verifica si existe una persona encargada del manejo de la cuenta en app y web
             SELECT count(*)
             into ln_existe_persona 
             FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
             where codigo_socio_titular=PN_CODIGO_SOCIO
             and tipo_usuario='N'; --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta       ;
             
             if ln_existe_persona>0 then
                SELECT es_socio, e_mail, firm_telefonos
                into lv_es_socio, lv_e_mail, lv_firm_telefonos
                FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
                where codigo_socio_titular=PN_CODIGO_SOCIO
                and tipo_usuario='N' --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta       
                and rownum=1;
                --envia correo a la persona que maneja las cuentas via app o web
                if lv_e_mail is not null then
                    IF PV_PLATAFORMA='WEB' THEN 
                        p_send_mail_nuevo(lv_e_mail,
                                   'Orden de Retiro', --asunto
                                   'Informaci&#243;n Orden de Retiro', --titulo
                                   lv_mensaje_correo, --mensaje
                                   1, --pn_codigo 1=WEB
                                   PN_CODIGO_SOCIO);
                    ELSE
                        p_send_mail_nuevo(lv_e_mail,
                                   'Orden de Retiro', --asunto
                                   'Informaci&#243;n Orden de Retiro', --titulo
                                   lv_mensaje_correo, --mensaje
                                   0, --pn_codigo 0=APP , 1=WEB
                                   PN_CODIGO_SOCIO);
                    END IF; --PLATAFORMA
                end if;
                            
             else
                --Envia correo socio
                begin
                  select email
                  into lv_e_mail
                  from socios where codigo_socio=Pn_Codigo_socio;
                exception when others then
                  Pv_error:='Error al tratar de obtener el email del socio..' || sqlerrm;
                  return;
                end;             

                IF PV_PLATAFORMA='WEB' THEN 
                        p_send_mail_nuevo(lv_e_mail,
                                   'Orden de Retiro', --asunto
                                   'Informaci&#243;n Orden de Retiro', --titulo
                                   lv_mensaje_correo, --mensaje
                                   1, --pn_codigo 1=WEB
                                   pn_codigo_socio);
                ELSE --APP
                        p_send_mail_nuevo(lv_e_mail,
                                   'Orden de Retiro', --asunto
                                   'Informaci&#243;n Orden de Retiro', --titulo
                                   lv_mensaje_correo, --mensaje
                                   0, --pn_codigo 0=APP 1=WEB
                                   PN_CODIGO_SOCIO
                                   );
                END IF;
             end if;

           --Envia correo a la cooperativa        
           lv_mensaje_correo:='Se ha registrado una Orden de Retiro 
           al Sr(a). ' || PV_NOMBRE_BENEFICIARIO || '</b><br>' ||
           'Valor Transacci&#243;n:' || PN_TOTAL_TRANSA || '</b><br>' ||
           'Fecha de Generaci&#243;n:' || lv_fecha_hora || '</b><br>' ||
           'Gracias por utilizar los servicios de su cooperativa CREA.';

            begin
                IF PV_PLATAFORMA='WEB' THEN 
                    p_send_mail_nuevo('ordenretiro@crea.fin.ec',
                                'Orden de Retiro', --pv_asunto,
                                'Informaci&#243;n Orden de Retiro', --pv_titulo,
                                lv_mensaje_correo, --pv_cuerpo,
                                1, --pn_codigo
                                pn_codigo_socio);
                ELSE --APP
                    p_send_mail_nuevo('ordenretiro@crea.fin.ec',
                                'Orden de Retiro', --pv_asunto,
                                'Informaci&#243;n Orden de Retiro', --pv_titulo,
                                lv_mensaje_correo, --pv_cuerpo,
                                0, --pn_codigo
                                pn_codigo_socio);
                END IF;
            end;

            --Envia correo a firmantes de la cuenta
            select count(*)
            into ln_existe_firmante
            from capta_firmantes 
            where cuen_numero_cuenta=PN_CUEN_NUMERO_CUENTA
            and codigo_producto=PN_CODIGO_PRODUCTO;
            
            if ln_existe_firmante>0 then 
                for firm in (
                    select firm_telefonos, e_mail
                    from capta_firmantes 
                    where cuen_numero_cuenta=PN_CUEN_NUMERO_CUENTA
                    and codigo_producto=PN_CODIGO_PRODUCTO
                ) loop
                    begin
                        IF PV_PLATAFORMA='WEB' THEN 
                            p_send_mail_nuevo(firm.e_mail,
                                        'Orden de Retiro', --pv_asunto,
                                        'Informaci&#243;n Orden de Retiro', --pv_titulo,
                                        lv_mensaje_correo, --pv_cuerpo,
                                        1, --pn_codigo
                                        PN_CODIGO_SOCIO);
                        ELSE --APP
                            begin
                              p_send_mail_nuevo(firm.e_mail,
                                          'Orden de Retiro', --pv_asunto,
                                          'Informaci&#243;n Orden de Retiro', --pv_titulo,
                                          lv_mensaje_correo, --pv_cuerpo,
                                          0, --pn_codigo
                                          PN_CODIGO_SOCIO);
                            exception when others then
                              return;
                            end;
                        END IF;
                    end;                    
                end loop;                
                
            end if;
            --fin envio correo firmantes

      exception when others then
           null;
      end;    

      --envia corro a persona autorizada.
      begin
         --  lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
         --  lv_fecha_hora_hasta:=to_char(sysdate+1,'dd/mm/yyyy HH24:MI:SS');
             
           lv_mensaje_correo:='Estimado(a) ' || PV_NOMBRE_BENEFICIARIO || ', informamos a Ud. que se ha generado 
           una &#243;rden de Retiro que tiene que hacerla efectiva en cualquiera 
           de las oficinas de la COOPERATIVA CREA. LTDA. ' || '</b><br>' ||
           'Ordenante: <b>' || lv_nombre_ordena_transa || '</b><br>' ||
           '# Autorizaci&#243;n: <b>' || Pv_numero_autorizacion || '</b><br>' ||
           'Valor Transacci&#243;n: <b>' || PN_TOTAL_TRANSA || '</b><br>' ||
           'Observaciones: <b>' || PV_MOVI_OBSERVAC || '</b><br>' ||
           'Fecha de vigencia: <br>' ||
           'Desde: <b>' || lv_fecha_hora || '</b> Hasta: <b>' || lv_fecha_hora_hasta || '</b><br>' ||
           'Lo estaremos siempre esperando en su cooperativa CREA. !!!!!';
           
        -- Call the procedure
           BEGIN
                IF PV_PLATAFORMA='WEB' THEN 
                    if Pv_correo_electronico is not null then
                        p_send_mail_nuevo(Pv_correo_electronico,
                        'Orden de Retiro', --pv_asunto
                        'Informaci&#243;n Orden de Retiro', --pv_titulo,
                        lv_mensaje_correo, --pv_cuerpo,
                        1, --pn_codigo
                        pn_codigo_socio);
                    end if;
                ELSE --APP
                    if Pv_correo_electronico is not null then
                        p_send_mail_nuevo(Pv_correo_electronico,
                        'Orden de Retiro', --pv_asunto
                        'Informaci&#243;n Orden de Retiro', --pv_titulo,
                        lv_mensaje_correo, --pv_cuerpo,
                        0, --pn_codigo
                        PN_CODIGO_SOCIO);
                    end if;
                
                END IF;
           EXCEPTION WHEN OTHERS THEN
                null;
           END;
      exception when others then
           null;
      end;  
            
        --envia mensaje de texto al socio
        IF PV_PLATAFORMA='WEB' THEN 
            begin
              select trim(numero),
                     'CREA informa que el # de aut es '
                     ||  Pv_numero_autorizacion ||
                     ' ordenado a ' || PV_NOMBRE_BENEFICIARIO ||
                     ' por el valor de $' || PN_TOTAL_TRANSA ||
                     ' valido hasta el ' || lv_fecha_hora_hasta ||
                     ', gracias por usar CREAenLinea'
              into Lv_Numero_Celular, Lv_Mensaje_Celular
              from socios_numeros_cel
              where codigo_socio=PN_CODIGO_SOCIO
              and codigo_empresa=1
              and rownum=1;
            exception when no_data_found then
              Lv_Numero_Celular:=NULL; 
              Lv_Mensaje_Celular:=NULL;
            end;          
        ELSE --APP
            begin
              select trim(numero),
                     'CREA informa que el # de aut es '
                     ||  Pv_numero_autorizacion ||
                     ' ordenado a ' || PV_NOMBRE_BENEFICIARIO ||
                     ' por el valor de $' || PN_TOTAL_TRANSA ||
                     ' valido hasta el ' || lv_fecha_hora_hasta ||
                     ', gracias por usar CREAMOVIL'
              into Lv_Numero_Celular, Lv_Mensaje_Celular
              from socios_numeros_cel
              where codigo_socio=PN_CODIGO_SOCIO
              and codigo_empresa=1
              and rownum=1;
            exception when no_data_found then
              Lv_Numero_Celular:=NULL; 
              Lv_Mensaje_Celular:=NULL;
            end;          
        END IF;

        --envia mensaje de texto a firmantes de la cuenta
        if ln_existe_firmante>0 then 
            for firm in (
                select firm_telefonos, e_mail
                from capta_firmantes 
                where cuen_numero_cuenta=PN_CUEN_NUMERO_CUENTA
                and codigo_producto=PN_CODIGO_PRODUCTO
            ) loop
                IF PV_PLATAFORMA='WEB' THEN 
                    begin
                      select trim(firm.firm_telefonos),
                             'CREA informa que el # de aut es '
                             ||  Pv_numero_autorizacion ||
                             ' ordenado a ' || PV_NOMBRE_BENEFICIARIO ||
                             ' por el valor de $' || PN_TOTAL_TRANSA ||
                             ' valido hasta el ' || lv_fecha_hora_hasta ||
                     		 ', gracias por usar CREAenLinea'
                      into Lv_Numero_Celular, Lv_Mensaje_Celular
                      from socios_numeros_cel
                      where codigo_socio=PN_CODIGO_SOCIO
                      and codigo_empresa=1
                      and rownum=1;
                    exception when no_data_found then
                      Lv_Numero_Celular:=NULL; 
                      Lv_Mensaje_Celular:=NULL;
                    end;          
                ELSE --APP
                    begin
                      select trim(firm.firm_telefonos),
                             'CREA informa que el # de aut es '
                             ||  Pv_numero_autorizacion ||
                             ' ordenado a' || PV_NOMBRE_BENEFICIARIO ||
                             ' por el valor de $' || PN_TOTAL_TRANSA ||
                             ' valido hasta el ' || lv_fecha_hora_hasta ||
                             ', gracias por usar CREAMOVIL'
                      into Lv_Numero_Celular, Lv_Mensaje_Celular
                      from socios_numeros_cel
                      where codigo_socio=PN_CODIGO_SOCIO
                      and codigo_empresa=1
                      and rownum=1;
                    exception when no_data_found then
                      Lv_Numero_Celular:=NULL; 
                      Lv_Mensaje_Celular:=NULL;
                    end;          
                END IF;
            end loop;                
        end if;
        --fin envio correo firmantes
        
--
        if ln_existe_persona>0 then
            --cuando existe una persona diferente al socio para el manejo de cuenta app web.
            IF lv_firm_telefonos IS NOT NULL THEN
              Lv_RespuestaMensajeria:=f_soap_request(lv_firm_telefonos,Lv_Mensaje_Celular);
              insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,PN_CODIGO_SOCIO,lv_firm_telefonos,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
            END IF;
        else
            IF Lv_Numero_Celular IS NOT NULL THEN
              Lv_RespuestaMensajeria:=f_soap_request(Lv_Numero_Celular,Lv_Mensaje_Celular);
              insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,PN_CODIGO_SOCIO,Lv_Numero_Celular,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
            END IF;
        end if;
--        
        
        commit;
        Pv_Error:=null;

        --envia mensaje de texto a beneficiario
        IF PV_PLATAFORMA='WEB' THEN 
            begin
              select Pv_numero_celular,
                     'CREA informa que el # de aut es '
                     ||  Pv_numero_autorizacion ||
                     ' ordenado por ' || lv_nombre_ordena_transa ||
                     ' por el valor de $' || PN_TOTAL_TRANSA ||
                     ' valido hasta el ' || lv_fecha_hora_hasta ||
                     ', gracias por usar CREAenLinea'
              into Lv_Numero_Celular, Lv_Mensaje_Celular
              from dual;
            exception when no_data_found then
              Lv_Numero_Celular:=NULL; 
              Lv_Mensaje_Celular:=NULL;
            end;          
        ELSE --APP
            begin
              select Pv_numero_celular,
                     'CREA informa que el # de aut es '
                     ||  Pv_numero_autorizacion ||
                     ' ordenado por ' || lv_nombre_ordena_transa ||
                     ' por el valor de $' || PN_TOTAL_TRANSA ||
                     ' valido hasta el ' || lv_fecha_hora_hasta ||
                     ', gracias por usar CREAMOVIL'
              into Lv_Numero_Celular, Lv_Mensaje_Celular
              from dual;
            exception when no_data_found then
              Lv_Numero_Celular:=NULL; 
              Lv_Mensaje_Celular:=NULL;
            end;          
        END IF;        

        IF Pv_numero_celular IS NOT NULL THEN
          Lv_RespuestaMensajeria:=f_soap_request(Pv_numero_celular,Lv_Mensaje_Celular);
          insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,PN_CODIGO_SOCIO,Pv_numero_celular,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
        END IF;
        
        commit;
        Pv_Error:=null;
--      
        
  EXCEPTION WHEN OTHERS THEN
      Pv_error:='-PK_SERVICIOS_WEB.P_ORDENA_TRANSAC_WEB- Error al insertar la orden de Transaccion.. ' || sqlerrm;
  END P_ORDENA_TRANSAC_WEB; 
