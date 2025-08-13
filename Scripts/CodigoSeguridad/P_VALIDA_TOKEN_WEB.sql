
  PROCEDURE P_VALIDA_TOKEN_WEB(Pn_Pin           in number,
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
    ln_numero_intentos           number:=0;
    lv_existe_usuario            varchar2(1):='N';

  begin

    if length(Pn_Pin)< 6 then
       Pv_validaAcceso:='Pin no valido.'  || Pn_Pin;
       return;
    end if;
    /*
    if Pv_Usuario='0102145729' or Pv_Usuario='Miguelv010'and Pn_Pin=283492 then
        Pv_validaAcceso:=null;--OK
        update socios_ingreso_web set VALIDA_INGRESO='V'
        where usuario = Pv_Usuario
        and valida_ingreso='P'
        and pin=Pn_Pin
        and codigo_empresa=1;
        return;
    end if;

    if Pv_Usuario='0106741242' or Pv_usuario='Paul1997' then
        Pv_validaAcceso:=null;--OK
        update socios_ingreso_web set VALIDA_INGRESO='V'
        where usuario = Pv_Usuario
        and valida_ingreso='P'
        and pin=Pn_Pin
        and codigo_empresa=1;
        return;
    end if;
    */
    begin
      select hora,trunc(fecha_caduca), numero_intentos
      into Lv_Horacaduca,Ld_fechacaduca, ln_numero_intentos
      from socios_ingreso_web
      where usuario = Pv_Usuario
      and valida_ingreso='P'
      and pin=Pn_Pin
      and codigo_empresa=1;
    exception when no_data_found then

      Pv_validaAcceso:='Token ingresado es incorrecto.. Usuario: ' || Pv_Usuario || ' Token: ' || Pn_pin;

      --creado el 31/03/2021
      update socios_ingreso_web set numero_intentos=nvl(numero_intentos,0)+1
      where usuario = Pv_Usuario
      and valida_ingreso='P'
      and codigo_empresa=1;
      commit;

      begin
          select numero_intentos
          into ln_numero_intentos
          from socios_ingreso_web
          where usuario = Pv_Usuario
          and valida_ingreso='P'
          and codigo_empresa=1;
      exception when others then
          ln_numero_intentos:=4;
      end;

      if ln_numero_intentos>2 then
         Pv_validaAcceso:='El n?mero de intentos a superado el m?ximo permitido.. Usuario: ' || Pv_Usuario;
         return;
      end if;  
      --fin 31/03/2021
      return;
    end;
    --creado el 31/03/2021

    if ln_numero_intentos>2 then
       Pv_validaAcceso:='El n?mero de intentos a superado el m?ximo permitido.. Usuario: ' || Pv_Usuario;
       return;
    end if;

    --fin 31/03/2021

    select trunc(sysdate),to_char(sysdate,'HH24:MI:SS') into Ld_fechaActual, Lv_HoraActual
    from dual;

    if Ld_fechaActual=Ld_fechacaduca then
      if Lv_HoraActual<=Lv_Horacaduca then
        Pv_validaAcceso:=null;--OK
        update socios_ingreso_web set VALIDA_INGRESO='V'
        where usuario = Pv_Usuario
        and valida_ingreso='P'
        and pin=Pn_Pin
        and codigo_empresa=1;

        --nuevo 3 de abriel del 2019

        IF Pv_accion='LOGIN' THEN --cuando se registra el socio.

            --mod 19/05/2021 USUARIOS DE CONSULTA O ADMINISTRADORES
            lv_existe_usuario:=F_VERIFICA_USUARIO(Pv_Usuario);--Verificamos si es un usuario de consulta o administrador
            --N=Usuario normal
            --S=Usuario de consulta o administrador
            if lv_existe_usuario = 'N' then
              select cw.mcli_numero_id, cw.codigo_socio,
              case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
              else mcli_razon_social end nombre_socio       
              into lv_numero_id, ln_codigo_socio, Lv_nombre_socio
              from socios_claves_web cw,socios s
              where cw.usuario_web=Pv_Usuario
              and cw.codigo_socio=s.codigo_socio;
            else
              SELECT firm_apellido_pat ||' '|| firm_apellido_mat ||' '|| firm_nombres
              into Lv_nombre_socio
              FROM CAPTA_CUENTAS_TRANSA_APP_WEB
              where trim(f_encripta_usuario(2,usuario))=trim(Pv_Usuario);
              --and codigo_socio_titular=Pn_CodigoSocio;
              ln_existe_persona:=1;   
            end if;

            ---fin mod

            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');

            lv_mensaje_correo:='Reciba un cordial saludo de la Cooperativa de Ahorro y Cr&#233;dito CREA.
            Este e-mail es una notificaci&#243;n electronica informando que se ha registrado el ingreso a
            CREAenLinea el: ' || lv_fecha_hora || '<br>
            desde: WEB-' || Pv_dispositivo || '<br><br>
            Si Ud no realiz&#243; esta acci&#243;n comun&#237;quese inmediatamente con nuestro<br><br>' ||
            'Call Center: 075005500';

            --verifica si existe una persona encargada del manejo de la cuenta en app y web

            --===mod 19/05/2021
            if lv_existe_usuario = 'N' then
              SELECT count(*)
              into ln_existe_persona
              FROM CAPTA_CUENTAS_TRANSA_APP_WEB
              where codigo_socio_titular=ln_Codigo_Socio
              and tipo_usuario = 'N';
            end if;

            --===fin mod

            if ln_existe_persona>0 then
                --==mod 19/05/2021
                if lv_existe_usuario = 'N' then
                  SELECT es_socio,  e_mail, firm_telefonos
                  into lv_es_socio, lv_e_mail, lv_firm_telefonos
                  FROM CAPTA_CUENTAS_TRANSA_APP_WEB
                  where codigo_socio_titular=ln_Codigo_Socio
                  and tipo_usuario = 'N'
                  and rownum=1;
                else

                  SELECT e_mail, firm_telefonos
                  into  lv_e_mail, lv_firm_telefonos
                  FROM CAPTA_CUENTAS_TRANSA_APP_WEB
                  where trim(f_encripta_usuario(2,usuario))=trim(Pv_Usuario);
                  --and codigo_socio_titular=ln_Codigo_Socio;
                end if;
                --==fin mod
                --envia correo a la persona que maneja las cuentas via app o web

                if lv_e_mail is not null then
                    p_send_mail_nuevo(lv_e_mail,
                               'Bienvenido a CREAenLinea', --asunto
                               'Mensaje de Ingreso', --titulo
                               lv_mensaje_correo, --mensaje
                               1, --pn_codigo 1=web
                               ln_Codigo_Socio);
                    commit;
                end if;
            else
                 --verifica si es persona juridica o natural
                 p_envia_correo_socio_web(ln_Codigo_Socio,
                                     'Bienvenido a CREAenLinea',
                                     'Mensaje de Ingreso',
                                     lv_mensaje_correo,
                                     lv_error);
            end if;

            --envia mensaje de texto
            begin
              select trim(numero),
                     'Cooperativa CREA informa que se ha registrado el ingreso desde WEB. CREAenLinea el: '
                     ||lv_fecha_hora ||
                     ', gracias por usar CREAenLinea '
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

        IF Pv_accion='RECUPERA' THEN --RECUPERA CONTRASe?a
            select cw.mcli_numero_id, cw.codigo_socio,
            case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
            else mcli_razon_social end nombre_socio       
            into lv_numero_id, ln_codigo_socio, Lv_nombre_socio
            from socios_claves_web cw,socios s
            where cw.usuario_web=Pv_Usuario
            and cw.codigo_socio=s.codigo_socio;

            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');

            lv_mensaje_correo:='Reciba un cordial saludo de la Cooperativa de Ahorro y Cr&#233;dito CREA.
            Este e-mail es una notificaci&#243;n electronica informando que se ha ejecutado
            el proceso de recuperar clave de acceso el: ' || lv_fecha_hora || '<br>
            desde: WEB-' || Pv_dispositivo || '<br><br>
            Si Ud no realiz&#243; esta acci&#243;n comun&#237;quese inmediatamente con nuestro<br><br>' ||
            'Call Center: 075005500';

            --verifica si existe una persona encargada del manejo de la cuenta en app y web

            SELECT count(*)
            into ln_existe_persona
            FROM CAPTA_CUENTAS_TRANSA_APP_WEB
            where codigo_socio_titular=ln_Codigo_Socio
            and tipo_usuario = 'N';

            if ln_existe_persona>0 then
                SELECT es_socio,  e_mail, firm_telefonos
                into lv_es_socio, lv_e_mail, lv_firm_telefonos
                FROM CAPTA_CUENTAS_TRANSA_APP_WEB
                where codigo_socio_titular=ln_Codigo_Socio
                and tipo_usuario = 'N'
                and rownum=1;

                --envia correo a la persona que maneja las cuentas via app o web

                if lv_e_mail is not null then
                    p_send_mail_nuevo(lv_e_mail,
                               'Recupera Clave CREAenLinea', --asunto
                               'Recupera Clave', --titulo
                               lv_mensaje_correo, --mensaje
                               1, --pn_codigo 1=web
                               ln_Codigo_Socio);
                    commit;
                end if;

            else
                 --verifica si es persona juridica o natural
                 p_envia_correo_socio_web(ln_Codigo_Socio,
                                     'Recupera Clave CREAenLinea', --asunto
                                     'Recupera Clave', --titulo
                                     lv_mensaje_correo,
                                     lv_error);
            end if;
            --fin nuevo 3 de abril del 2019
        END IF; ----RECUPERA CONTRASe?a

        IF Pv_accion='RECU_USU' THEN --RECUPERA USUARIO
            select cw.mcli_numero_id, cw.codigo_socio,
            case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
            else mcli_razon_social end nombre_socio       
            into lv_numero_id, ln_codigo_socio, Lv_nombre_socio
            from socios_claves_web cw,socios s
            where cw.usuario_web=Pv_Usuario
            and cw.codigo_socio=s.codigo_socio;
                       
            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');

            lv_mensaje_correo:='Reciba un cordial saludo de la Cooperativa de Ahorro y Cr&#233;dito CREA. ' || '<br><br>
            Su Usuario para acceder a CREAenLinea es: <b style="background: #00509d;color: #fff;">' || Pv_Usuario || '</b><br><br>
            Fecha: ' || lv_fecha_hora || '<br>
            desde: WEB-' || Pv_dispositivo || '<br><br>
            Si Ud no realiz&#243; esta acci&#243;n comun&#237;quese inmediatamente con nuestro<br><br>' ||
            'Call Center: 075005500';

            --verifica si existe una persona encargada del manejo de la cuenta en app y web

            SELECT count(*)
            into ln_existe_persona
            FROM CAPTA_CUENTAS_TRANSA_APP_WEB
            where codigo_socio_titular=ln_Codigo_Socio
            and tipo_usuario = 'N';

            if ln_existe_persona>0 then
                SELECT es_socio,  e_mail, firm_telefonos
                into lv_es_socio, lv_e_mail, lv_firm_telefonos
                FROM CAPTA_CUENTAS_TRANSA_APP_WEB
                where codigo_socio_titular=ln_Codigo_Socio
                and tipo_usuario = 'N'
                and rownum=1;

                --envia correo a la persona que maneja las cuentas via app o web

                if lv_e_mail is not null then
                    p_send_mail_nuevo(lv_e_mail,
                               'Recupera Usuario CREAenLinea', --asunto
                               'Recupera Usuario', --titulo
                               lv_mensaje_correo, --mensaje
                               1, --pn_codigo 1=web
                               ln_Codigo_Socio);
                    commit;
                end if;
            else

                 --verifica si es persona juridica o natural
                 p_envia_correo_socio_web(ln_Codigo_Socio,
                                     'Recupera Usuario CREAenLinea', --asunto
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


  end P_VALIDA_TOKEN_WEB;