CREATE OR REPLACE package body COOPCREA.PK_EQUIFAX is

  -- Author  : PATRICIO VILLALTA
  -- Created : 11/1/2018 12:05:54
  -- Purpose : MODULO DE RIESGOS EQUIFAX

  PROCEDURE P_DATOS_PRODUCTO(Pn_CodigoEmpresa  in number, --cccc
                                Pn_CodigoProducto in number,
                                --Pn_CodigoSocio    in number,
                                C_DATOS_PRODUCTO  out ref_cursor,
                                Pv_Error          out varchar2)
  IS
  BEGIN
        OPEN C_DATOS_PRODUCTO FOR
        select monto_maximo, 100 monto_minimo, plazo_maximo,tasa_interes--,capacidad_pago
        from 
          (SELECT a.monto_final monto_maximo,a.Plazo_Meses plazo_maximo,
                 (select tasa from Conf_Interes_Colocaciones 
                  where codigo_producto=a.Codigo_Producto 
                  and codigo_empresa=a.Codigo_Empresa
                  and trunc(sysdate) between trunc(fecha_vigencia_desde) and trunc(fecha_vigencia_hasta)) tasa_interes/*,
                 (select nvl(sum(VALOR)*(30/100),0) from Socios_Ingresos_Egresos_Cred
                  where codigo_socio=Pn_CodigoSocio
                  and tipo='I'
                  and codigo_empresa=1) capacidad_pago*/
          FROM Cred_Web_Param_Productos a
          where codigo_producto=Pn_CodigoProducto
          and codigo_empresa=Pn_CodigoEmpresa);
      EXCEPTION WHEN OTHERS THEN
        Pv_Error:='Error general... ' || sqlerrm;   
  END;

  --=================================================
  --=================================================

  PROCEDURE P_CONSULTA_SOCIO (Pn_CodigoEmpresa    number,
                              Pv_identificacion   varchar2,
                              C_DATOS_PRINCIPAL   out ref_cursor,
                              C_DATOS_DIRECCION   out ref_cursor)
  IS
    Ln_CodigoSocio  number:=0;
  BEGIN      
      --DATOS PRINCIPALES
      OPEN C_DATOS_PRINCIPAL FOR 
        select  
        codigo_socio PersonaId, 
        codigo_identificacion TipoDocumento, 
        mcli_numero_id NumeroDocumento, 
        nvl((select sum(valor) from Socios_Ingresos_Egresos_Cred where codigo_socio=a.Codigo_Socio and codigo in ('4.01','4.02','4.05','4.06')),0)IngresosUnidadFamiliar, 
        nvl((select sum(valor) from Socios_Ingresos_Egresos_Cred where codigo_socio=a.Codigo_Socio and codigo in ('5.01','5.02','5.03','5.04','5.05')),0)GastosHogarUnidadFamiliar, 
        nvl((select sum(valor) from Socios_Ingresos_Egresos_Cred where codigo_socio=a.Codigo_Socio and codigo in ('5.08')),0)GastosFinancierosInternos, 
        nvl((select decode(codigo_residencia,'A','A','P','H','N','N','F','F','S','P','P') from Socios_Direcciones where codigo_socio=a.Codigo_Socio and codigo_empresa=a.codigo_empresa ),'P') TipoViviendaTitular, 
        nvl((select codigo_identificacion from Socios_Datos_Conyuges where codigo_socio=a.Codigo_Socio and codigo_empresa=a.codigo_empresa ),null) TipoDocumentoConyuge, 
        nvl((select codigo_numero_id from Socios_Datos_Conyuges where codigo_socio=a.Codigo_Socio and codigo_empresa=a.codigo_empresa ),null) NumeroDocumentoConyuge, 
        nvl((select decode(codigo_residencia,'A','A','P','H','N','N','F','F','S','P','O','P','P') from Socios_Direcciones_Conyuges where codigo_socio=a.Codigo_Socio and codigo_empresa=a.codigo_empresa ),'P') TipoViviendaConyuge 
        from socios a
        where mcli_numero_id=Pv_identificacion
        and codigo_empresa=Pn_CodigoEmpresa;

        select codigo_socio into Ln_CodigoSocio
        from socios a
        where mcli_numero_id=Pv_identificacion
        and codigo_empresa=Pn_CodigoEmpresa;

      --DATOS DIRRECCIONES
      OPEN C_DATOS_DIRECCION FOR 
        select 
        nvl(mcli_calle_prin,'SININFO')||' '||NVL(mcli_numerocasa,'SININFO')||' '||NVL(mcli_calle_secu,'SININFO') Direccion,
        decode(tipo_sector,'U','URBANO','R','RURAL','URBANO') TipoDir,
        nvl((SELECT DESCRIPCION FROM SOCIOS_LUGARES WHERE codigo=b.Mcli_Lugar_Dir),'SININFO') Parroquia,
        nvl((SELECT DESCRIPCION FROM SOCIOS_LUGARES WHERE codigo=substr(b.Mcli_Lugar_Dir,1,6 )),'SININFO') ciudad,
        fecha_ingreso Fecha_Modificacion,
        'TRUE' Verificado,
        nvl(mcli_telefono_celular,mcli_telefonos) Telefono,
        'CONV-CEL' TipoTlf
        --select *
        from Socios_Direcciones b
        where codigo_socio=Ln_codigoSocio
        and codigo_empresa=Pn_CodigoEmpresa;

  END P_CONSULTA_SOCIO;

  --=================================================
  --=================================================


  PROCEDURE P_GRABA_CONSULTA_SOCIO (Pv_numerodocumento                 in varchar2,
                                    Pv_tipoconsulta                    in varchar2,
                                    Pv_tipocreditosolicitado           in varchar2, 
                                    Pn_montosolicitado                 in number, 
                                    Pn_plazosolicitado                 in number, 
                                    Pn_gastosfinancieros               in number, 
                                    Pv_tipoclientetitular              in varchar2,
                                    Pn_capacidadpago                   in number,
                                    Pn_scoretitular                    in number,
                                    Pn_scoretitsobreendeuda            in number, 
                                    Pv_numerodocumentoconyuge          in varchar2, 
                                    Pn_scoreconyuge                    in number,
                                    Pv_tipoclienteconyuge              in varchar2,
                                    Pv_decision                        in varchar2,
                                    Pv_segmento                        in varchar2,
                                    Pv_modelo                          in varchar2, 
                                    Pn_montosugerido                   in number,
                                    Pn_plazosugerido                   in number,
                                    Pd_fechaconsulta                   in date, 
                                    Pv_usuarioconsulta                 in varchar2,
                                    Pn_idconsultaequifax               in number)

  IS
    Pn_codigo_Socio number:=0;
  BEGIN

    select codigo_socio into Pn_codigo_Socio from socios
    where mcli_numero_id=trim(Pv_numerodocumento)
    and codigo_empresa = 1;

    insert into cred_equifax_consultas 
           values (Pv_numerodocumento, Pv_tipoconsulta, Pv_tipocreditosolicitado, Pn_montosolicitado, 
                   Pn_plazosolicitado, Pn_gastosfinancieros, Pv_tipoclientetitular, Pn_capacidadpago, 
                   Pn_scoretitular, Pn_scoretitsobreendeuda, Pv_numerodocumentoconyuge, Pn_scoreconyuge, 
                   Pv_tipoclienteconyuge, Pv_decision, Pv_segmento, Pv_modelo, 
                   Pn_montosugerido, Pn_plazosugerido, Pd_fechaconsulta, Pv_usuarioconsulta, 
                   Pn_idconsultaequifax, Pn_codigo_Socio);

  END P_GRABA_CONSULTA_SOCIO;

  --=====================================================================
  --=====================================================================

  /*PROCEDURE P_DATOS_EQUIFAX_COOP (C_DATOS   out ref_cursor)
  IS
  BEGIN      
      OPEN C_DATOS FOR
        select * from CRED_EQUIFAX_DATOS_COOP;
  END P_DATOS_EQUIFAX_COOP;
  */

  PROCEDURE P_DATOS_EQUIFAX_COOP (C_DATOS           out ref_cursor,
                                  pn_codigo_clave   in number default 1)
  IS
  BEGIN      
      OPEN C_DATOS FOR
        select * 
        from CRED_EQUIFAX_DATOS_COOP
        where codigo_clave = pn_codigo_clave;

  END P_DATOS_EQUIFAX_COOP;

  --=================================================================
  --=================================================================

  PROCEDURE P_GUARDA_CALI_EQUIFAX(pn_numero_credito              in number,
                                  pn_cali_riesgo_titular         in number,
                                  pn_cali_riesgo_cony_titular    in number,      
                                  pn_comp_central_titular        in number,  
                                  pn_cali_riesgo_gara            in number,
                                  pn_cali_riesgo_cony_gara       in number,
                                  pn_comp_central_garante        in number,
                                  pn_codigo_usuario              in number,
                                  pn_codigo_empresa              in number,
                                  pn_codigo_sucursal             in number,
                                  pn_codigo_agencia              in number,
                                  pv_codigo_terminal             in varchar2,
                                  pv_error                       out varchar2)

  IS
  BEGIN

     begin--insertamos en la tabla de auditoria
         INSERT INTO CRED_EQUIFAX_CALI_RIESGO_AUDI
         SELECT ce.*, 
                 pn_codigo_usuario codigo_usuario_mod,
                 pn_codigo_sucursal codigo_sucursal_mod,
                 pn_codigo_agencia codigo_agencia_mod,
                 pv_codigo_terminal codigo_terminal_mod,
                 SYSDATE fecha_sistema_act
          FROM CRED_EQUIFAX_CALI_RIESGO CE
          where ce.numero_credito=pn_numero_credito
          and ce.codigo_empresa=pn_codigo_empresa;
      exception when others then
        Pv_error:='PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX <br> Error al momento de ingresar la informacion en auditoria. ' || sqlerrm;
        return;
      end;

      begin--eliminamos la calificacion
        delete from cred_equifax_cali_riesgo
        where numero_credito=pn_numero_credito
        and codigo_empresa=pn_codigo_empresa;
      exception when others then
        Pv_error:='PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX <br> Error al momento de eliminar la informaci?n de la Calificaci?n Central de Riesgos. ' || sqlerrm;
        return;
      end;

      begin--ingresamos la nueva calificacion
          insert into CRED_EQUIFAX_CALI_RIESGO
          values(
              pn_numero_credito,--           NUMBER(10),
              pn_cali_riesgo_titular,--      NUMBER(10,2),
              pn_cali_riesgo_cony_titular,-- NUMBER(10,2),
              pn_comp_central_titular,--     NUMBER(10,2),
              pn_cali_riesgo_gara,--         NUMBER(10,2),
              pn_cali_riesgo_cony_gara,--    NUMBER(10,2),
              pn_comp_central_garante,--     NUMBER(10,2),
              pn_codigo_usuario,--           NUMBER(5),
              pn_codigo_empresa,--           NUMBER(5),
              pn_codigo_sucursal,--          NUMBER(5),
              pn_codigo_agencia,--           NUMBER(5),
              pv_codigo_terminal,--          VARCHAR2(100),
              sysdate --fecha_sistema            DATE
            );
      exception when others then
        Pv_error:='PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX <br> Error al momento de guardar la informaci?n de la Calificaci?n Central de Riesgos. ' || sqlerrm;
        return;
      end;

  EXCEPTION WHEN OTHERS THEN 
      Pv_error:='-PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX- Error general: ' || sqlerrm;
      return;
  END P_GUARDA_CALI_EQUIFAX; 

  --=====================================================================
  --=====================================================================

  PROCEDURE P_EQUIFAX_DATOS_CREDITO (pn_codigo_producto   in number,
                                    pn_codigo_grupo       in number,
                                    pn_codigo_socio       in number,
                                    pn_numero_credito     in number,
                                    C_DATOS_TIP_CRED      out ref_cursor,
                                    C_DATOS_SOCIO         OUT ref_cursor,
                                    C_DATOS_GARANTE       OUT ref_cursor)
  IS
      lv_consulta     varchar2(1):='S';
  BEGIN      
      OPEN C_DATOS_TIP_CRED FOR
        select * from conf_productos
        where codigo_producto=pn_codigo_producto
        and codigo_act_financiera=2
        and codigo_grupo=pn_codigo_grupo
        and estado='A';

      OPEN C_DATOS_SOCIO FOR
        /*select codigo_socio,sing_cedula_conyuge,
               sing_nombres_conyuge,sing_apellido_paterno_conyuge,
               sing_apellido_materno_conyuge,
               (select sing_tipo_resid 
                from socios_solisoc_datos_generales
                where codigo_socio=spn.codigo_socio) sing_tipo_resid, sing_estado_civil,
                (select codigo_identificacion from socios_datos_conyuges
                where codigo_socio=spn.codigo_socio) codigo_identificacion_cony,
                (select codigo_identificacion from socios
                where codigo_socio=spn.codigo_socio)codigo_identificacion_socio,
                900 SCORE_COMPARA,'Socio no cumple con calificacion de Score Crediticio...' MENSAJE_SCORE_COMPARA,
                lv_consulta consulta_equifax
         from socios_solisoc_pers_natural spn
         where codigo_socio=pn_codigo_socio;*/

         --- Nueva consulta
         select s.codigo_socio,
                sspn.sing_cedula_conyuge,
                sspn.sing_nombres_conyuge,
                sspn.sing_apellido_paterno_conyuge,
                sspn.sing_apellido_materno_conyuge,
                ssdg.sing_tipo_resid,
                s.codigo_estado_civil sing_estado_civil,
                sdc.codigo_identificacion codigo_identificacion_cony,
                s.codigo_identificacion codigo_identificacion_socio,
                900 SCORE_COMPARA,'Socio no cumple con calificacion de Score Crediticio...' MENSAJE_SCORE_COMPARA,
                lv_consulta consulta_equifax
         from socios s
         left join socios_solisoc_pers_natural sspn
               on s.codigo_socio=sspn.codigo_socio
         left join socios_datos_conyuges sdc
               on s.codigo_socio=sdc.codigo_socio
         inner join socios_solisoc_datos_generales ssdg
               on s.codigo_socio=ssdg.codigo_socio
         where s.codigo_socio=pn_codigo_socio;

      OPEN C_DATOS_GARANTE FOR
        select codigo_socio_garante,num_formaliza,
               numero_credito, numero_id,
               apellidos_cony_garante,nombres_cony_garante,
               cedula_cony_garante, estado_civil_garante,

              /* (select codigo_residencia from socios_garantes_direcciones
                 where codigo_socio=pn_codigo_socio
                 and numero_id_garante=gf.numero_id) codigo_residencia */

                  (select codigo_residencia from socios_garantes_direcciones sd
                 where trunc(sd.fecha_ingreso) = (select max(fecha_ingreso) 
                                            from socios_garantes_direcciones  d
                                            where d.codigo_socio = pn_codigo_socio and d.numero_id_garante=gf.numero_id)
                 and sd.codigo_socio=pn_codigo_socio
                 and numero_id_garante=gf.numero_id and rownum=1 ) codigo_residencia 


        from cred_garantias_fiduciarias gf
        where numero_credito=pn_numero_credito;  


  END P_EQUIFAX_DATOS_CREDITO;

  --=====================================================================

  PROCEDURE P_EQUIFAX_CONSULTA_SCORE(pn_codigo_socio      in number,
                                     pv_consulta_equi     out varchar2,
                                     pn_score_socio       out number,
                                     pn_score_conyuge     out number,                                    
                                     pv_error             out varchar2
                                    )
  IS

      ld_fecha_consulta     date:=null;
      ln_score_socio        number:=0;
      ln_score_conyuge      number:=0;
      ln_dias_ult_consulta  number:=0;
      lv_consulta           varchar2(1):='S';

  BEGIN 
      --consulta el score grabado desde el sistema financiero.

      select nvl(max(fecha_consulta),to_date('01/01/1900','dd/mm/yyyy')),nvl(max(score_socio),0),nvl(max(score_conyuge),0)
      into ld_fecha_consulta,ln_score_socio, ln_score_conyuge
      FROM cred_equifax_financiero e
      where codigo_socio=pn_codigo_socio --tab.codigo_socio      
      and fecha_consulta=
      (select max(fecha_consulta)
      FROM cred_equifax_financiero 
      where codigo_socio=pn_codigo_socio);

      ln_dias_ult_consulta:=trunc(sysdate)-trunc(ld_fecha_consulta);

      if ln_dias_ult_consulta>15 then
          lv_consulta:='S';--Consulta equifax
      else
          lv_consulta:='N';--toma los datos de la base
      end if; 

      pv_consulta_equi:=lv_consulta;
      pn_score_socio:=nvl(ln_score_socio,0);
      pn_score_conyuge:=nvl(ln_score_conyuge,0);

  EXCEPTION WHEN OTHERS THEN
      pv_error:='Error al tratar de consultar historial de equifax..';
  END P_EQUIFAX_CONSULTA_SCORE; 

  --=================================================================
  --=================================================================
  PROCEDURE P_GUARDA_CONSULTA_EQUIFAX(pn_numero_credito              in number,
                                      pn_codigo_socio                in number,      
                                      pn_score_socio                 in number,  
                                      pn_score_conyuge               in number,
                                      pn_codigo_usuario              in number,
                                      pn_codigo_empresa              in number,
                                      pn_codigo_sucursal             in number,
                                      pn_codigo_agencia              in number,
                                      pv_codigo_terminal             in varchar2,
                                      pv_error                       out varchar2,
                                      pv_plataforma                  in varchar2 default 'VENTANILLA',
                                      pv_resultado                   in varchar2 default 'OK')                                      

  IS
  BEGIN
      insert into CRED_EQUIFAX_FINANCIERO VALUES
      (
      sysdate, --fecha_consulta  DATE,
      pn_numero_credito,
      pn_codigo_socio,
      pn_score_socio,
      pn_score_conyuge,
      pn_codigo_usuario,
      pn_codigo_empresa,
      pn_codigo_sucursal,
      pn_codigo_agencia,
      pv_codigo_terminal,
      sysdate --fecha_sistema
      );

      ---guarda auditoria 
      PK_SERVICIOS_WEB.P_GUARDA_EQUIFAX_LINCRE(Pn_codigo_Empresa,
                                               Pn_codigo_Socio,
                                               0, --Pn_MontoCredito  in number,
                                               0, --Pn_Plazo         in number,
                                               pn_score_socio, 
                                               Pv_plataforma,
                                               pv_resultado);          
  EXCEPTION WHEN OTHERS THEN 
      Pv_error:='-PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX- Error general: ' || sqlerrm;
      return;
  END P_GUARDA_CONSULTA_EQUIFAX; 


  --=========================================================
  --=========================================================

  PROCEDURE P_CONSULTA_EQUIFAX_SCORE_NEW (Pn_CodigoEmpresa   in number,
                                          Pn_CodigoSocio     in number,
                                          C_DATOS_EQUIFAX    out ref_cursor,
                                          pv_error           out varchar2)
  IS
  BEGIN    
        OPEN C_DATOS_EQUIFAX FOR 
        select * from (  
            SELECT FECHA_CORTE,FECHA_GENERA,CODIGO_SOCIO,INGRESOS_TOTAL,MONTO_SUGERIDO MONTO_MAX_CREDITO,SOBREENDEUDADO_RCI,SOBREENDEUDADO_RDI,SOBREENDEUDADO, PI_INTERNO,SCORE_INTERNO,CALIFICACION_INTERNA
            FROM ANALISIS.ML_RIESGO_SOCIO 
            WHERE codigo_socio=Pn_CodigoSocio
            --and monto_credito=4000--Pn_MontoSolicitado
            and trunc(fecha_genera)>=trunc(sysdate-15) --seg?n correo del 17/09/2021 enviado con el nombre de Cambio parametrizaci?n consulta Equifax
            and score_interno>0
            --and codigo_empresa=Pn_CodigoEmpresa
            order by fecha_genera desc 
       ) where rownum=1;   
 EXCEPTION WHEN OTHERS THEN 
      Pv_error:='-PK_EQUIFAX.P_CONSULTA_EQUIFAX_SCORE_NEW - Error general: ' || sqlerrm;
      return;
  END P_CONSULTA_EQUIFAX_SCORE_NEW;

end PK_EQUIFAX;