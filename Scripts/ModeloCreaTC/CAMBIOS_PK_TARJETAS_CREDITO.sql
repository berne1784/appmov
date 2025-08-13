/*--------------------------------------------------------------------------------------------------------------------------
                                    ACTUALIZACION DE PK_TARJETAS_CREDITO
*--------------------------------------------------------------------------------------------------------------------------*/
---1.--P_SOLICITUD_TC
---2.--P_SOLICITUD_TC_MASIVO
----Parametro: pv_tipo_solicitud            IN VARCHAR2 DEFAULT 'V',
----Parametro: pn_tiene_excepcion           IN NUMBER DEFAULT 0


----P_DATOS_APROB_CAPTEC
  PROCEDURE P_DATOS_APROB_CAPTEC (Pn_Codigo_Empresa    in number,
                                  Pn_codigo_socio      in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pv_Estado_cred       in varchar2,
                                  C_DAT_APROB_CAPTEC   out ref_cursor)
  IS
  BEGIN
    OPEN C_DAT_APROB_CAPTEC FOR
      select bin, cupo_solicitado, cupo_aprobado, tipo_cobro forma_pago,
                  tipo_pago modo_debito,2 VENDEDOR,'00' afinidad,
                  cuen_numero_cuenta,
                  (select codigo_cliente_captec 
                   from tc_solicitud
                   where codigo_socio = a.codigo_socio) codigo_cliente_captec,
                  (select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
                  nombre_plastico,
                  (select mcli_numero_id from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) identificacion,
                  a.codigo_usuario_ejecutivo,
                  (select trim(usu_telefono) from sifv_usuarios_sistema where codigo_usuario = a.codigo_usuario_ejecutivo) usu_celular,
                  a.tipo_solicitud
      from tc_solicitud_tc a
      where codigo_socio=Pn_codigo_socio
      and numero_solicitud=Pn_Numero_Solicitud
      and estado_cred=Pv_Estado_cred
      and codigo_empresa=Pn_Codigo_Empresa;
  END P_DATOS_APROB_CAPTEC;  

----P_LISTA_BUSQ_SOLICITUD_TC
    IF Pv_tipo_consulta='A' then --analista
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,
               
                (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred = 'R'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud)
                and rownum = 1) fecha_revision,
               
               a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion,
               CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc a
        where a.estado_cred='R'
        and cupo_solicitado between 500 and 10000
        and codigo_empresa=Pn_Codigo_Empresa
        order by a.fecha_solicitud;
    end if; 

----P_BUSCA_SOLICTUD_TC
PROCEDURE P_BUSCA_SOLICTUD_TC ( Pn_Codigo_Empresa    in number,
                                  Pd_fecIni            in date,
                                  Pd_fecFin            in date,
                                  Pn_codigo_socio      in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pv_Estado_cred       in varchar2,
                                  Pv_tipo_consulta     in varchar2, --F=fechas, C=Codigo_socio, E=Estado, N=Numero Solcitud
                                  pn_codigo_usuario    in number,
                                  pn_codigo_sucursal   in number,
                                  pn_codigo_canal      in number,
                                  C_LISTA_SOL_TC       out ref_cursor)
  IS
    lv_codigo_rol          varchar2(40):=null;
  BEGIN
    select codigo_rol
    into lv_codigo_rol
    from sifv_usuarios_roles
    where codigo_usuario = pn_codigo_usuario
    and codigo_sucursal = pn_codigo_sucursal;
   
    IF Pv_tipo_consulta='F' then --rango de fechas  
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc,
                    a.tipo_solicitud,
                    a.excepcion
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
        and codigo_empresa=Pn_Codigo_Empresa
        order by  a.fecha_solicitud desc, a.excepcion desc;
    end if; 
       
    IF Pv_tipo_consulta='C' then --codigo_socio
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc,
                    a.tipo_solicitud,
                    a.excepcion
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where codigo_socio = pn_codigo_socio
        and codigo_empresa=Pn_Codigo_Empresa
        order by  a.fecha_solicitud desc, a.excepcion desc;
    end if; 

    IF Pv_tipo_consulta='N' then  --numero_solicitud
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc,
                a.tipo_solicitud,
                a.excepcion
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where numero_solicitud=pn_numero_solicitud
        and codigo_empresa=Pn_Codigo_Empresa
        order by  a.fecha_solicitud desc, a.excepcion desc;
    end if; 

    IF Pv_tipo_consulta='E' then  --Estados de la TC
     IF  pv_estado_cred = 'ALL' THEN
        IF lv_codigo_rol in('JEF_AGEN') THEN --JEFE DE AGENCIA
            OPEN C_LISTA_SOL_TC FOR
            select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTIÓN'
                        else ''
                        end
                    ) seguimiento_tcm,
                    a.tipo_solicitud,
                    a.excepcion
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred IN ('P','D','R','N','A','E')
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal--4--Solo ventanilla
            and codigo_empresa=Pn_Codigo_Empresa
            order by  a.fecha_solicitud desc, a.excepcion desc;
        ELSE 
            OPEN C_LISTA_SOL_TC FOR
            select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTIÓN'
                        else ''
                        end
                        ) seguimiento_tc,
                    a.tipo_solicitud,
                    a.excepcion
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred IN ('P','D','R','N','A','E') 
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and a.codigo_canal = pn_codigo_canal
            and codigo_empresa=Pn_Codigo_Empresa
            order by  a.fecha_solicitud desc, a.excepcion desc;
        END IF;
     ELSE
          IF lv_codigo_rol in('JEF_AGEN') THEN --JEFE DE AGENCIA
            OPEN C_LISTA_SOL_TC FOR
            select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTIÓN'
                        else ''
                        end
                    ) seguimiento_tc,
                    a.tipo_solicitud,
                    a.excepcion
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred = pv_estado_cred
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal--4--Solo ventanilla
            and codigo_empresa=Pn_Codigo_Empresa
            order by  a.fecha_solicitud desc, a.excepcion desc;
        ELSE 
            OPEN C_LISTA_SOL_TC FOR
            select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTIÓN'
                        else ''
                        end
                        ) seguimiento_tc,
                    a.tipo_solicitud,
                    a.excepcion
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred = pv_estado_cred 
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and a.codigo_canal = pn_codigo_canal
            and codigo_empresa=Pn_Codigo_Empresa
            order by  a.fecha_solicitud desc, a.excepcion desc;
        END IF;
     END IF;
    END IF; --Fin Busqueda por Estado

    --sirve solo para la entrega de la tarjeta
    IF Pv_tipo_consulta='ETC' then  --entrega de la TC
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc,
                a.tipo_solicitud,
                a.excepcion
        from tc_solicitud_tc a
        where estado_cred='A'
        and codigo_empresa=Pn_Codigo_Empresa
        order by  a.fecha_solicitud desc, a.excepcion desc;
    end if; 

  END P_BUSCA_SOLICTUD_TC;