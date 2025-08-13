PROCEDURE P_PIN_RANDOMICO(Pn_CodigoSocio number,
                            Pv_Usuario     varchar2,
                            Pv_Condicion   varchar2 DEFAULT 'NO')
  is
    Pn_pin                  number:=0;
    Pv_fechaHora_Caduca     varchar2(30):=null;
    Lv_RespuestaMensajeria  varchar2(700):=null;
    Lv_Numero_Celular       varchar2(15):=null;
    Lv_Mensaje_Celular      varchar2(200):=null;
    lv_mensaje_correo       varchar2(500):=null;
    lv_fecha_hora           varchar2(30):=null;
    lv_error                varchar2(500):=null;
    ln_existe_persona       number:=0;
    lv_es_socio             varchar2(1); 
    ln_codigo_socio         number:=0; 
    lv_e_mail               varchar2(50):=null; 
    lv_firm_telefonos       varchar2(10):=null;
    ln_tiempo_espera        number:=0;    
    ln_existe               number:=0;
    lv_txt_usuario          varchar2(100):='';

    Ld_fechacaduca date:=null;
    Lv_Horacaduca varchar2(30):=null;
    Lv_HoraActual varchar2(30):=null;
    Ld_fechaActual date:=null;
    Ln_numero_intentos      number:=0;
    lv_tipo_usuario         varchar2(1):=null;
    lv_existe_usuario       varchar2(1):=null;   

    lv_canal_token          varchar2(1);    
    
  begin
   
    --nueva validacion 2/09/2020 para que se mantenga el token hasta que expire y genere uno nuevo
    begin
      select hora,trunc(fecha_caduca), numero_intentos
      into Lv_Horacaduca,Ld_fechacaduca , Ln_numero_intentos
      from socios_ingreso_web 
      where usuario = Pv_Usuario
      and valida_ingreso='P'
      and codigo_empresa=1;
    exception when others then 
      null;
    end;
    
    if Ln_numero_intentos<3 then   
        select trunc(sysdate),to_char(sysdate,'HH24:MI:SS') 
        into Ld_fechaActual, Lv_HoraActual 
        from dual;
        
        /* para que envie token cada vez q solicite
         if Ld_fechaActual=Ld_fechacaduca then
          if Lv_Horacaduca > Lv_HoraActual then
             return;
          end if;
        end if; */ 
    end if;
    --fin nuevo validacion 2/09/2020

    --validacion cuando envia el nombre del Usuario 09/08/2022
    IF Pv_Condicion = 'SI' then
      lv_txt_usuario:= ' Usuario: ' || pv_usuario;
    END IF;
    --fin nueva validacion
    
    --obtiene el tiempo de caducidad del pin
    begin
        SELECT to_number(contrato,'99')
        into ln_tiempo_espera 
        FROM WEB_CONFIGURACION 
        WHERE CODIGO=5
        AND ESTADO<>'I'; --I=INACTIVO
    exception when others then
        ln_tiempo_espera:=3; --3 minutos por omision
    end;
    
    select dbms_random.value(100000,999999) into Pn_Pin from dual;
    Pn_pin:=trunc(Pn_pin);

    select to_char(sysdate + ln_tiempo_espera / 1440,'dd/mm/yyyy HH24:MI:SS')  
    into Pv_fechaHora_Caduca 
    from dual;

    --inserto la tupla del pin generado
      delete from socios_ingreso_web
      where trim(usuario) = trim(Pv_Usuario)
      and valida_ingreso='P'
      and codigo_empresa=1;
      commit;      
      
      DELETE FROM SOCIOS_ING_WEB_INTEGRI
      where trim(usuario) = trim(Pv_Usuario);
      commit; 
      
      begin
        insert into socios_ingreso_web
        values
        (1, trim(Pv_Usuario), sysdate, to_char(sysdate + 3 / 1440,'HH24:MI:SS'), sysdate + 3 / 1440, Pn_pin, 'P',0);
      exception when others then 
         --raise_application_error(-20601, 'Ya existe generado un codigo PIN..');
         return;
      end;          

    --envia correo electronico.
    begin
         lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
         
         lv_mensaje_correo:= lv_txt_usuario || 'Su c&#243;digo de seguridad fue enviado a su n&#250;mero de celular registrado.'  || '<br>' ||
         'Fecha de Generaci&#243;n:' || lv_fecha_hora || '</b><br>' ||
         'Fecha/hora de Caducidad: ' || Pv_fechaHora_Caduca || '<br><br>' ||
         'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';
         
         --=====
         --verifica si existe una persona encargada del manejo de la cuenta en app y web
         
         lv_existe_usuario:=F_VERIFICA_USUARIO(Pv_Usuario);--Verificamos si es un usuario de consulta o administrador
         
         if lv_existe_usuario = 'N' then
           SELECT count(*)
           into ln_existe_persona 
           FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
           where codigo_socio_titular=Pn_CodigoSocio
           and TIPO_USUARIO='N'; --mod. 18/05/21 N=Usuario que se registra con nombre de usuario del socio
         else
           ln_existe_persona:=1;
         end if;
         --=====
         
         if ln_existe_persona>0 then
           --====
           if lv_existe_usuario = 'N' then--
            SELECT es_socio, codigo_socio, e_mail, firm_telefonos
            into lv_es_socio, ln_codigo_socio, lv_e_mail, lv_firm_telefonos
            FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
            where codigo_socio_titular=Pn_CodigoSocio
            and TIPO_USUARIO='N' --mod. 18/05/21 N=Usuario que se registra con nombre de usuario del socio
            and rownum=1;
           else
            SELECT tipo_usuario, e_mail, firm_telefonos
            into lv_tipo_usuario, lv_e_mail, lv_firm_telefonos
            FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
            where trim(f_encripta_usuario(2,usuario))=trim(Pv_Usuario)
            and codigo_socio_titular=Pn_CodigoSocio;
           end if;
           --=====
            --envia correo a la persona que maneja las cuentas via app o web
            if lv_e_mail is not null then

                 lv_mensaje_correo:= lv_txt_usuario || ' C&#243;digo de Seguridad: <b style="background: #00509d;color: #fff;">' || pn_pin || '</b><br>' ||
                    'Fecha de Generaci&#243;n:' || lv_fecha_hora || '</b><br>' ||
                    'Fecha/hora de Caducidad: ' || Pv_fechaHora_Caduca || '<br><br>' ||
                    'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';


                p_send_mail_nuevo(lv_e_mail,
                           'Nuevo token', --asunto
                           'Informaci&#243;n Token', --titulo
                           lv_mensaje_correo, --mensaje
                           0, --pn_codigo
                           ln_codigo_socio);
                commit;
            end if;
                        
         else

              -- Socios que realizan solicitud de token por EMAIL Solicitud de Magaly Marquez 20-01-2023
            select cts.CANAL_ENVIO INTO lv_canal_token
            from COOPCREA.CONF_TOKEN_SOCIO cts
            where cts.CODIGO_SOCIO = Pn_CodigoSocio
            and cts.ESTADO = 'A';
				
					    IF lv_canal_token in ('E') then
	         	     lv_mensaje_correo:= lv_txt_usuario || ' C&#243;digo de Seguridad: <b style="background: #00509d;color: #fff;">' || pn_pin || '</b><br>' ||
                    'Fecha de Generaci&#243;n:' || lv_fecha_hora || '</b><br>' ||
                    'Fecha/hora de Caducidad: ' || Pv_fechaHora_Caduca || '<br><br>' ||
                    'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';   
              END IF; 
            
             --verifica si es persona juridica o natural 
               p_envia_correo_socio(Pn_CodigoSocio,
                               'Nuevo token',
                               'Informaci&#243;n Token',
                               lv_mensaje_correo,
                               lv_error);
			        
         end if;
         
    exception when others then
         null;
    end;    


     -- obtener informacion de celular
    begin
      select trim(numero),
             'su codigo de seguridad es '||Pn_pin||
             ', gracias por usar CREAmovil. Fecha/hora de caducidad:'||Pv_fechaHora_Caduca||'.'
      into Lv_Numero_Celular, Lv_Mensaje_Celular
      from socios_numeros_cel
      where codigo_socio=Pn_codigoSocio
      and codigo_empresa=1
      and rownum=1;
    exception when no_data_found then
      Lv_Numero_Celular:=NULL; 
      Lv_Mensaje_Celular:=NULL;
    end;    


    --envia mensaje de texto
       
    
    if ln_existe_persona>0 then
        --cuando existe una persona diferente al socio para el manejo de cuenta app web.
        IF lv_firm_telefonos IS NOT NULL THEN
          Lv_Mensaje_Celular:= 'Cooperativa CREA:' || lv_txt_usuario || ' ' || Lv_Mensaje_Celular;
          Lv_RespuestaMensajeria:=f_soap_request(lv_firm_telefonos,Lv_Mensaje_Celular);
          insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,Pn_codigoSocio,lv_firm_telefonos,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
        END IF;
    else
        IF Lv_Numero_Celular IS NOT NULL THEN
          Lv_Mensaje_Celular:= 'Cooperativa CREA:' || lv_txt_usuario || ' ' || Lv_Mensaje_Celular;
          Lv_RespuestaMensajeria:=f_soap_request(Lv_Numero_Celular,Lv_Mensaje_Celular);
          insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,Pn_codigoSocio,Lv_Numero_Celular,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
        END IF;
    end if;
    commit;
  exception when others then 
    return;
  end P_PIN_RANDOMICO;
