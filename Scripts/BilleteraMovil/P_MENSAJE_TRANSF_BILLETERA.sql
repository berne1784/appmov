CREATE OR REPLACE PROCEDURE COOPCREA.p_mensaje_transf_billetera(Pn_Numero_Transf   in number,
                                                     Pv_Tipo_Transf     in varchar2, --boton pagos. transf. normal, etc.
                                                     Pv_error           out varchar2)
  IS
      Lv_nombre_socio_destino     varchar2(200):=null;
      lv_num_cuenta_ori           varchar2(20):=null;
      lv_num_cuenta_des           varchar2(20):=null;   
      lv_fecha_hora               varchar2(30):=null;
      lv_mensaje                  varchar2(500):=null;
      lv_mensaje_empresa          varchar2(200):=null;

      Lv_RespuestaMensajeria  varchar2(700):=null;
      ln_existe_persona       number:=0;
      lv_es_socio             varchar2(1); 
      lv_e_mail               varchar2(50):=null;
      lv_e_mail_favoritos     varchar2(50):=null; 
      lv_firm_telefonos       varchar2(10):=null;  
      Lv_nombre_socio_origen  varchar2(200):=null;
      ln_codigo_socio_des     number:=0;
      ln_codigo_socio_origen  number:=0;
      lv_asunto               varchar2(50):=null;
      lv_titulo               varchar2(50):=null;
      lv_plataforma           varchar2(20):=null;
      ln_codigo_correo        number:=0;
      ln_espacio_nombre       number:=0;
  BEGIN
        lv_asunto:='Billetera Virual';
        lv_titulo:='Informaci&#243;n Billetera Virtual';
        
        --obtiene el la transferencia.
        for tran in (
            select * 
            from CAPTA_TRANSF_ENTRE_CUEN 
            where numero_transfer=Pn_Numero_Transf
        ) loop
            
            --obtiene el codigo del socio origen
            select (select case when sing_tipopersona=1 then 
            mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
            else mcli_razon_social end from socios where codigo_socio=cs.codigo_socio),
            cs.codigo_socio,s.email
            into Lv_nombre_socio_origen,ln_codigo_socio_origen,lv_e_mail
            from capta_cuentas_socios cs, socios s
            where cuen_numero_cuenta=tran.num_cuenta_ori
            and codigo_producto=tran.codigo_producto
            and cs.codigo_socio=s.codigo_socio;
            
            --obtiene nombre del socio destino
            select (select case when sing_tipopersona=1 then 
            mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
            else mcli_razon_social end from socios where codigo_socio=cs.codigo_socio),
            codigo_socio
            into Lv_nombre_socio_destino, ln_codigo_socio_des
            from capta_cuentas_socios cs
            where cuen_numero_cuenta=tran.num_cuenta_d 
            and codigo_producto=tran.codigo_producto_d;

            --obtiene la plataforma en que se realizo la transaccion.
            begin
                select plataforma
                into lv_plataforma
                from SIFV_AUDI_TRANSA_WEB_APP
                where CODIGO_REFERENCIA=Pn_Numero_Transf
                and codigo_socio=ln_codigo_socio_origen;
            exception when others then 
                /*
                Pv_error:='Error al tratar de obtener la plataforma origen de la transaccion.. ' || Pn_Numero_Transf
                || ' codigo socio: ' || ln_codigo_socio_origen || sqlerrm;
                return;
                */
                lv_plataforma:='WEB';
            end;
            
            if lv_plataforma='WEB' then 
               ln_codigo_correo:=1;
            else
               ln_codigo_correo:=0;
            end if;          
            
            --Enmascara la cuenta origen y destino
            lv_num_cuenta_ori:=LPAD(SUBSTR(LPAD(tran.num_cuenta_ori,7,'0'),5,10),7,'X');
            lv_num_cuenta_des:=LPAD(SUBSTR(LPAD(tran.num_cuenta_d ,7,'0'),5,10),7,'X');

            --envia correo electronico al due?o de la cuenta origen
            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
            
                lv_mensaje:='Cooperativa CREA informa pago BILLETERA VIRTUAL en '|| Pv_Tipo_Transf|| ', cuenta Nro: '
                || lv_num_cuenta_ori  || 
                '. Por el Valor de: $' ||  to_char(tran.VALOR_TRANSF,'99990.99')
                || ' Al Sr(a): '
                || Lv_nombre_socio_destino || '</b><br>.Si no realiz&#243; llame al 07-5005500'; 
            
            begin
                 --verifica si existe una persona encargada del manejo de la cuenta en app y web
                 SELECT count(*)
                 into ln_existe_persona 
                 FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
                 where codigo_socio_titular=ln_codigo_socio_origen
                 and tipo_usuario = 'N';
                               
                 if ln_existe_persona>0 then
                    SELECT es_socio, e_mail, firm_telefonos
                    into lv_es_socio,lv_e_mail, lv_firm_telefonos
                    FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
                    where codigo_socio_titular=ln_codigo_socio_origen
                    and tipo_usuario = 'N'
                    and rownum=1;
                 end if;
                 --envia correo a la persona que maneja las cuentas via app o web
                 if lv_e_mail is not null then
                      p_send_mail_nuevo(lv_e_mail,
                                 lv_asunto, --asunto
                                 lv_titulo, --titulo
                                 lv_mensaje, --mensaje
                                 ln_codigo_correo, --pn_codigo
                                 ln_codigo_socio_origen);
                      commit;
                 end if;
            exception when others then
                 Pv_error:='error correo' || sqlerrm;
            end;                           
                          
            --envia mensaje de texto.
           		lv_mensaje:='Cooperativa CREA informa pago de $'|| to_char(tran.VALOR_TRANSF,'99990.99') || ' con BILLETERA VIRTUAL en , cuenta Nro: '
                || lv_num_cuenta_ori || '.Si no realizo; llame al 07-5005500';
               	
               	SELECT (160 - LENGTH(lv_mensaje)) INTO ln_espacio_nombre FROM dual;
                
                SELECT SUBSTR(Pv_Tipo_Transf, 1, ln_espacio_nombre ) INTO lv_mensaje_empresa FROM dual;
				
                lv_mensaje:='Cooperativa CREA informa pago de $'|| to_char(tran.VALOR_TRANSF,'99990.99') || ' con BILLETERA VIRTUAL en '|| lv_mensaje_empresa ||', cuenta Nro: '
                || lv_num_cuenta_ori || '.Si no realizo; llame al 07-5005500';

                                                  
            if ln_existe_persona>0 then
                --cuando existe una persona diferente al socio para el manejo de cuenta app web.
                IF lv_firm_telefonos IS NOT NULL THEN
                  Lv_RespuestaMensajeria:=f_soap_request(lv_firm_telefonos,Lv_Mensaje);
                  insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,Ln_codigo_socio_origen,lv_firm_telefonos,Lv_Mensaje,Lv_RespuestaMensajeria,sysdate);
                END IF;
            else
                p_mensajeria_celular(Ln_codigo_socio_origen,lv_mensaje);
            end if;
                          
            --=====================ENVIA MAIL AL BENEFICIARIO DE LA TRANSF.================
                          
            --envia correo electronico al beneficiario
            lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');

                lv_mensaje:='Cooperativa CREA informa que se ha realizado un cobro con tu BILLETERA VIRTUAL '|| Pv_Tipo_Transf||' a su cuenta Nro: '
                || lv_num_cuenta_des || ' realizada por el Sr(a) : ' || Lv_nombre_socio_origen  
                || ' Por el Valor de: $' ||  to_char(tran.VALOR_TRANSF,'99990.99')
                || '</b><br>' 
                || 'Fecha de Generaci&#243;n:' || lv_fecha_hora || '</b><br>'; 
            
            begin
                 --obtiene el correo que tiene en favoritos.
                 begin
                    SELECT e_mail
                    into lv_e_mail_favoritos
                    FROM CAPTA_CUEN_SOCIOS_TRANSF_WEB 
                    WHERE CODIGO_SOCIO=ln_codigo_socio_origen
                    and cuen_numero_cuenta=tran.num_cuenta_d
                    and codigo_producto=tran.codigo_producto_d;

                    if lv_e_mail_favoritos is not null then
                        p_send_mail_nuevo(lv_e_mail_favoritos,
                                   lv_asunto, --asunto
                                   lv_titulo, --titulo
                                   lv_mensaje, --mensaje
                                   ln_codigo_correo, --pn_codigo
                                   ln_codigo_socio_des
                                   );
                        commit;
                    end if;

                 exception when others then
                    --Pv_error:='Error al tratar de obtener el email del beneficiario de cuenta..' || sqlerrm;
                    lv_e_mail_favoritos:=null;
                    --return;
                 end; 

                 
                 if lv_e_mail_favoritos is null then --si no existe correo en favoritos envia al correo que tiene el socio destino.
                     begin
                       select email 
                       into lv_e_mail
                       from socios where codigo_socio=ln_codigo_socio_des;
                     exception when others then 
                       Pv_error:='Error al tratar de obtener el email del socio destino..' || sqlerrm;
                       return;
                     end;                  

                     p_send_mail_nuevo(lv_e_mail,
                                lv_asunto, --asunto
                                lv_titulo, --titulo
                                lv_mensaje, --mensaje
                                ln_codigo_correo, --pn_codigo
                                ln_codigo_socio_des
                                );    
                     commit;                                      
                 end if;
            exception when others then
                 Pv_error:='error correo' || sqlerrm;
            end;                           
                          
            --envia mensaje de texto.
                lv_mensaje:='Cooperativa CREA informa que has recibido un cobro de: $'|| to_char(tran.VALOR_TRANSF,'99990.99') || ' con tu BILLETERA VIRTUAL a '|| Pv_Tipo_Transf||', cuenta Nro: '
                || lv_num_cuenta_ori || '. Si no es correcto llame al 07-5005500 ';
                                         
            p_mensajeria_celular(ln_codigo_socio_des,lv_mensaje);
            --=============================================================================
        end loop; 
  EXCEPTION WHEN OTHERS THEN
        Pv_error:='-P_MENSAJE_TRANSF_INTERNA_BILLETERA- Error general al enviar mensajes de transferencia..' || sqlerrm;
        RETURN;
  END p_mensaje_transf_billetera;