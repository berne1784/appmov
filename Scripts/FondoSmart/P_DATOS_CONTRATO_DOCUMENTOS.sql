  PROCEDURE P_DATOS_CONTRATO_DOCUMENTOS(Pn_Codigo_Empresa   in number,
                                        Pn_Codigo_Secuencia in number,
                                        C_DATOS_CONTRATO    out REF_CURSOR)
  IS
  BEGIN

      open C_DATOS_CONTRATO for 
        SELECT codigo_secuencia,tasa_interes,cuen_numero_cuenta_av,plazo_meses,fecha_captacion,fecha_vencimiento,
               (select case when sing_tipopersona=1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres 
                       else mcli_razon_social end from socios where codigo_socio=s.codigo_socio and codigo_empresa=s.codigo_empresa  ) nombres,
               (select mcli_numero_id from socios where codigo_socio=s.codigo_socio and codigo_empresa=s.codigo_empresa  ) identificacion,
               (select EMAIL from socios where codigo_socio=s.codigo_socio and codigo_empresa=s.codigo_empresa  ) email,
               (select CODIGO_SOCIO  from socios where codigo_socio=s.codigo_socio and codigo_empresa=s.codigo_empresa) codigosocio,
               (select usu_apellidos||usu_nombres from sifv_usuarios_sistema
                where usu_cargo='Jefe de Agencia' 
                and trunc(usu_fecha_expiracion)>= trunc(sysdate)
                and codigo_cargo=99
                and codigo_sucursal=s.codigo_sucursal) jefe_agencia,
               (select descripcion from sifv_sucursales where codigo_empresa=s.codigo_empresa and codigo_sucursal=s.codigo_sucursal) descripcion_sucursal,
               (SELECT NUMERO from COOPCREA.SOCIOS_NUMEROS_CEL WHERE CODIGO_SOCIO = s.codigo_socio AND num_reg = 1) numero_celular
        FROM   capta_fondo_smart s
        WHERE  codigo_secuencia = Pn_Codigo_Secuencia
        and    estado in ('N', 'P') -- Normal o pendiente
        AND    codigo_empresa = Pn_Codigo_Empresa;
      
  END P_DATOS_CONTRATO_DOCUMENTOS;  