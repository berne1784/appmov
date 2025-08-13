  PROCEDURE P_VALIDA_TOKEN_APP(Pn_Pin           in number,
                               Pv_Usuario       in varchar2,
                               Pv_accion        in varchar2,
                               Pv_dispositivo   in varchar2,
                               Pv_validaAcceso  out varchar2)

  is

    Ld_fechacaduca date:=null;
    Ld_fechaActual date:=null;
    Lv_Horacaduca varchar2(30):=null;
    Lv_HoraActual varchar2(30):=null;
    Ln_Codigo_Socio number:=0;
    lv_numero_id            varchar2(13):=null;
    lv_fecha_hora           varchar2(30);
    lv_mensaje_correo            varchar2(1000);
    Lv_nombre_socio              varchar2(150);
    Lv_Numero_Celular            varchar2(20):=null;
    Lv_Mensaje_Celular           varchar2(500):=null;
    Lv_RespuestaMensajeria       varchar2(700):=null;
    ln_existe_persona            number:=0;
    lv_es_socio                  varchar2(1);
    lv_e_mail                    varchar2(50):=null;
    lv_firm_telefonos            varchar2(10):=null; 
    ln_firmas_conjuntas          number:=0;
    lv_error                     varchar2(500):=null;

  begin
    if length(Pn_Pin)< 6 then
       Pv_validaAcceso:='Pin no valido....';
       return;
    end if;
	
    -- Usuario para pruebas de APP tiendas play store apple store 08/05/2023
    if Pv_Usuario='DideLima7' and Pn_Pin = 534895 then
        Pv_validaAcceso:=null;--OK
        update socios_ingreso_web set VALIDA_INGRESO='V'
        where usuario = Pv_Usuario
        and valida_ingreso='P'
        and pin=Pn_Pin
        and codigo_empresa=1;
        return;
    end if;

    begin
      select hora,trunc(fecha_caduca)
      into Lv_Horacaduca,Ld_fechacaduca
      from socios_ingreso_web
      where trim(usuario) = trim(Pv_Usuario)
      and valida_ingreso='P'
      and pin=Pn_Pin
      and codigo_empresa=1;
    exception
      when no_data_found then
        Pv_validaAcceso:='Token ingresado es incorrecto.. Usuario: ' || Pv_Usuario || ' Token: ' || Pn_pin;
        return; 
      when others then
        Pv_validaacceso:='Error obtiene PIN.. ' || sqlerrm;
        return;    
    end;

    select trunc(sysdate),to_char(sysdate,'HH24:MI:SS')
    into Ld_fechaActual, Lv_HoraActual
    from dual;

   

    if Ld_fechaActual=Ld_fechacaduca then
      if Lv_HoraActual<=Lv_Horacaduca then
        Pv_validaAcceso:=null;--OK
        update socios_ingreso_web set VALIDA_INGRESO='V'
        where trim(usuario) = trim(Pv_Usuario)
        and valida_ingreso='P'
        and pin=Pn_Pin
        and codigo_empresa=1;

        --nuevo 3 de abriel del 2019
        IF Pv_accion='LOGIN' THEN --cuando se registra el socio.
            BEGIN
              select cw.mcli_numero_id, cw.codigo_socio,
              case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
              else mcli_razon_social end nombre_socio       
              into lv_numero_id, ln_codigo_socio, Lv_nombre_socio
              from socios_claves_web cw,socios s
              where trim(cw.usuario_web)=trim(Pv_Usuario)
              and cw.codigo_socio=s.codigo_socio;
            EXCEPTION WHEN OTHERS THEN
              --Pv_validaAcceso:='Error. Accion: ' || pv_accion || ' No existe usuario: ' || Pv_Usuario || ' Token: ' || Pn_Pin ;
              Pv_validaAcceso:='Estimado Socio, Ud. no se encuentra registrado..';
              lv_error:= sqlerrm;
              insert
              into WEB_MENSAJES_ERROR
              values(Ln_Codigo_Socio,--      NUMBER(13),
                     'APP',--             VARCHAR2(100),
                     'MENSAJE BD',-- VARCHAR2(100),
                     pv_usuario || '.' || lv_error,--     CLOB,
                     'APP',--       VARCHAR2(200),
                     'APP',--        VARCHAR2(20),
                     sysdate,--fecha             DATE,
                     null --id                NUMBER
                     ); 
              commit;
              return;
            END;

            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
            lv_mensaje_correo:='Reciba un cordial saludo de la Cooperativa de Ahorro y Cr&#233;dito CREA.
            Este e-mail es una notificaci&#243;n electronica informando que se ha registrado el ingreso a
            CREAmovil el: ' || lv_fecha_hora || '<br>
            desde Dispositivo: ' || Pv_dispositivo || '<br><br>
            Si Ud no realiz&#243; esta acci&#243;n comun&#237;quese inmediatamente con nuestro<br><br>' ||
            'Call Center: 075005500';

            --verifica si existe una persona encargada del manejo de la cuenta en app y web
            SELECT count(*)
            into ln_existe_persona
            FROM CAPTA_CUENTAS_TRANSA_APP_WEB
            where codigo_socio_titular=ln_Codigo_Socio
            and tipo_usuario='N'; --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta       ;

            if ln_existe_persona>0 then
                SELECT es_socio,  e_mail, firm_telefonos
                into lv_es_socio, lv_e_mail, lv_firm_telefonos
                FROM CAPTA_CUENTAS_TRANSA_APP_WEB
                where codigo_socio_titular=ln_Codigo_Socio
                and tipo_usuario='N' --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta      
                and rownum=1;

                --envia correo a la persona que maneja las cuentas via app o web

                if lv_e_mail is not null then
                    p_send_mail_nuevo(lv_e_mail,
                               'Bienvenido a APP CREAmovil', --asunto
                               'Mensaje de Ingreso', --titulo
                               lv_mensaje_correo, --mensaje
                               0, --pn_codigo
                               ln_codigo_socio
                               );
                end if;

            else
                 --verifica si es persona juridica o natural
                 p_envia_correo_socio(ln_Codigo_Socio,
                                     'Bienvenido a APP CREAmovil',
                                     'Mensaje de Ingreso',
                                     lv_mensaje_correo,
                                     lv_error);
            end if;

            --envia mensaje de texto
            begin
              select trim(numero),
                     'COOP CREA informa que se ha registrado el ingreso desde APP. CREAmovil '
                     ||lv_fecha_hora ||
                     ' dispositivo: ' || Pv_dispositivo
                     || ', gracias por usar CREAmovil. '
              into Lv_Numero_Celular, Lv_Mensaje_Celular
              from socios_numeros_cel
              where codigo_socio=ln_Codigo_Socio
              and codigo_empresa=1
              and rownum=1;
            exception when no_data_found then
              Lv_Numero_Celular:=NULL;
              Lv_Mensaje_Celular:=NULL;
            end;         

            if ln_existe_persona>0 then
                --cuando existe una persona diferente al socio para el manejo de cuenta app web.
                IF lv_firm_telefonos IS NOT NULL THEN
                  Lv_RespuestaMensajeria:=f_soap_request(lv_firm_telefonos,Lv_Mensaje_Celular);
                  insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,Ln_codigo_socio,lv_firm_telefonos,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
                END IF;
            else

                IF Lv_Numero_Celular IS NOT NULL THEN
                  Lv_RespuestaMensajeria:=f_soap_request(Lv_Numero_Celular,Lv_Mensaje_Celular);
                  insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,Ln_codigo_socio,Lv_Numero_Celular,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
                END IF;
            end if;
            commit;

            --fin nuevo 3 de abril del 2019

        END IF; --PV_ACCION LOGIN      

 

        IF Pv_accion='RECUPERA' THEN --RECUPERA clave
            select cw.mcli_numero_id, cw.codigo_socio,
            case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
            else mcli_razon_social end nombre_socio       
            into lv_numero_id, ln_codigo_socio, Lv_nombre_socio
            from socios_claves_web cw,socios s
            where trim(cw.usuario_web)=trim(Pv_Usuario)
            and cw.codigo_socio=s.codigo_socio;
            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
            lv_mensaje_correo:='Reciba un cordial saludo de la Cooperativa de Ahorro y Cr&#233;dito CREA.
            Este e-mail es una notificaci&#243;n electronica informando que se ha ejecutado
            el proceso de recuperar clave de acceso el: ' || lv_fecha_hora || '<br>
            desde Dispositivo: ' || Pv_dispositivo || '<br><br>
            Si Ud no realiz&#243; esta acci&#243;n comun&#237;quese inmediatamente con nuestro<br><br>' ||
            'Call Center: 075005500';

            --verifica si existe una persona encargada del manejo de la cuenta en app y web

            SELECT count(*)
            into ln_existe_persona
            FROM CAPTA_CUENTAS_TRANSA_APP_WEB
            where codigo_socio_titular=ln_Codigo_Socio
            and tipo_usuario='N'; --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta       ;

            if ln_existe_persona>0 then
                SELECT es_socio,  e_mail, firm_telefonos
                into lv_es_socio, lv_e_mail, lv_firm_telefonos
                FROM CAPTA_CUENTAS_TRANSA_APP_WEB
                where codigo_socio_titular=ln_Codigo_Socio
                and tipo_usuario='N' --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta      
                and rownum=1;
                --envia correo a la persona que maneja las cuentas via app o web

                if lv_e_mail is not null then
                    p_send_mail_nuevo(lv_e_mail,
                               'Recupera Clave APP-CREAmovil', --asunto
                               'Recupera Clave', --titulo
                               lv_mensaje_correo, --mensaje
                               0, --pn_codigo
                               ln_codigo_socio);
                end if;
            else
                 --verifica si es persona juridica o natural
                 p_envia_correo_socio(ln_Codigo_Socio,
                                     'Recupera Clave APP-CREAmovil', --asunto
                                     'Recupera Clave', --titulo
                                     lv_mensaje_correo,
                                     lv_error);
            end if;

            --fin nuevo 3 de abril del 2019
        END IF; ----RECUPERA clave

        IF Pv_accion='RECU_USU' THEN --RECUPERA USUARIO
            select cw.mcli_numero_id, cw.codigo_socio,
            case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
            else mcli_razon_social end nombre_socio       
            into lv_numero_id, ln_codigo_socio, Lv_nombre_socio
            from socios_claves_web cw,socios s
            where trim(cw.usuario_web)=trim(Pv_Usuario)
            and cw.codigo_socio=s.codigo_socio;

            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
            lv_mensaje_correo:='Reciba un cordial saludo de la Cooperativa de Ahorro y Cr&#233;dito CREA. ' || '<br><br>
            Su Usuario para acceder a CREAm&#243;vil es: <b style="background: #00509d;color: #fff;">' || Pv_Usuario || '</b><br><br>
            Fecha: ' || lv_fecha_hora || '<br>
            desde Dispositivo: ' || Pv_dispositivo || '<br><br>
            Si Ud no realiz&#243; esta acci&#243;n comun&#237;quese inmediatamente con nuestro<br><br>' ||
            'Call Center: 075005500';

            --verifica si existe una persona encargada del manejo de la cuenta en app y web

            SELECT count(*)
            into ln_existe_persona
            FROM CAPTA_CUENTAS_TRANSA_APP_WEB
            where codigo_socio_titular=ln_Codigo_Socio
            and tipo_usuario='N'; --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta       ;

            if ln_existe_persona>0 then
                SELECT es_socio,  e_mail, firm_telefonos
                into lv_es_socio, lv_e_mail, lv_firm_telefonos
                FROM CAPTA_CUENTAS_TRANSA_APP_WEB
                where codigo_socio_titular=ln_Codigo_Socio
                and tipo_usuario='N' --mod. 18/05/2021 N=Usuario que se registra con los datos del due?o de la cuenta      
                and rownum=1;

                --envia correo a la persona que maneja las cuentas via app o web

                if lv_e_mail is not null then
                    p_send_mail_nuevo(lv_e_mail,
                               'Recupera Usuario APP-CREAmovil', --asunto
                               'Recupera Usuario', --titulo
                               lv_mensaje_correo, --mensaje
                               0, --pn_codigo
                               ln_codigo_socio
                               );
                end if;
            else

                 --verifica si es persona juridica o natural
                 p_envia_correo_socio(ln_Codigo_Socio,
                                     'Recupera Usuario APP-CREAmovil', --asunto
                                     'Recupera Usuario', --titulo
                                     lv_mensaje_correo,
                                     lv_error);
            end if;
            --fin nuevo 3 de abril del 2019

        END IF; ----RECUPERA USUARIO

      else  
        Pv_validaAcceso:='Token CADUCADO';
        update socios_ingreso_web set VALIDA_INGRESO='C'
        where usuario = Pv_Usuario
        and valida_ingreso='P'
        and pin=Pn_Pin
        and codigo_empresa=1;
      end if;
    else

      Pv_validaAcceso:='Token CADUCADO';
      update socios_ingreso_web set VALIDA_INGRESO='C'
      where usuario = Pv_Usuario
      and valida_ingreso='P'
      and pin=Pn_Pin
      and codigo_empresa=1;
    end if;

  EXCEPTION WHEN OTHERS THEN
    Pv_validaAcceso:='Error general...';
  end P_VALIDA_TOKEN_APP;  