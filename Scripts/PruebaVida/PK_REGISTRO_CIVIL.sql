--------------------------------------------------------------------------------
-- Autor: Ing. Andres Guachun
-- Fecha creacion: 30/08/2023
-- Descripcion: Validacion de prueba de vida y registro civil
--------------------------------------------------------------------------------
-- Declaracion

--------------------------------------------------------------------------------
--                   CARGA LOS DATOS DEL REGISTRO CIVIL
--------------------------------------------------------------------------------

  PROCEDURE P_CARGAR_DATOS_SOLI_RC(PV_NUMERO_CEDULA   IN  VARCHAR2,
                                C_DATOS            out ref_cursor,
                                Pv_error           out varchar2); 

 
--------------------------------------------------------------------------------
--                   ACTUALIZA LOS DATOS DEL REGISTRO CIVIL
--------------------------------------------------------------------------------
  PROCEDURE P_ACTUALIZA_CONSULTA(PN_USUARIO_CONSULTA       IN NUMBER,
                             PN_SUCURSAL_CONSULTA      IN NUMBER,
                             PV_NUMERO_CEDULA          IN VARCHAR2,
                             PV_CODIGO_DACTILAR        IN VARCHAR2,
                             PV_NOMBRE                 IN VARCHAR2,
                             PV_LUGAR_NACIMIENTO       IN VARCHAR2,
                             PD_FECHA_NACIMIENTO       IN DATE,
                             PD_FECHA_CEDULACION       IN DATE,
                             PV_FECHA_FALLECIMIENTO    IN VARCHAR2,
                             PV_FECHA_MATRIMONIO       IN VARCHAR2,
                             PV_INSTRUCCION            IN VARCHAR2,
                             PV_PROFESION              IN VARCHAR2,
                             PV_SEXO                   IN VARCHAR2,   
                             PV_ESTADO_CIVIL           IN VARCHAR2,
                             PV_NACIONALIDAD           IN VARCHAR2,
                             PV_DOMICILIO              IN VARCHAR2,
                             PV_CALLE                  IN VARCHAR2,
                             PV_NUMERO_CASA            IN VARCHAR2,
                             PV_CONDICION_CEDULADO     IN VARCHAR2,
                             PV_CONYUGE                IN VARCHAR2,
                             PV_NOMBRE_MADRE           IN VARCHAR2,
                             PV_NOMBRE_PADRE           IN VARCHAR2,
                             PB_FIRMA                  IN BLOB,
                             PB_FOTOGRAFIA             IN BLOB,  
                             Pv_error                  out varchar2);

-- Cuerpo

--------------------------------------------------------------------------------
--                   CARGA LOS DATOS DEL REGISTRO CIVIL
--------------------------------------------------------------------------------
PROCEDURE P_CARGAR_DATOS_SOLI_RC(PV_NUMERO_CEDULA   IN  VARCHAR2,
                                C_DATOS            out ref_cursor,
                                Pv_error           out varchar2)
  IS

  BEGIN    
      OPEN C_DATOS FOR 
      SELECT  FECHA_CONSULTA, CODIGO_DACTILAR, F_SEPARA_NOMBRES(NOMBRE,1) APELLIDO_PAT, F_SEPARA_NOMBRES(NOMBRE,2) APELLIDO_MAT,
      F_SEPARA_NOMBRES(NOMBRE,3) NOMBRE1, F_SEPARA_NOMBRES(NOMBRE,4) NOMBRE2, 
      (SELECT lpad(max(CODIGO_PAIS),2,'0')||lpad(max(CODIGO_PROVINCIA),2,'0')||lpad(max(CODIGO_CIUDAD),2,'0')||lpad(max(CODIGO_PARROQUIA),2,'0')
      FROM LUGARES WHERE TRIM(PROVINCIA)||'/'||TRIM(CANTON)||'/'||TRIM(PARROQUIA) LIKE TRIM(RC.LUGAR_NACIMIENTO)) CODIGO_LUGAR_NACI,
      RC.LUGAR_NACIMIENTO,
      FECHA_NACIMIENTO, 
      case when f_edad_anios(fecha_nacimiento,trunc(sysdate)) >= 18 then 1 else 2 end tipo_edad, 
      FECHA_CEDULACION, FECHA_FALLECIMIENTO, FECHA_MATRIMONIO, INSTRUCCION, 
      NVL((select CODIGO_INSTRUCCION
      from SOCIOS_INSTRUCCIONES
      where UPPER(substr(descripcion,1,3))=SUBSTR(RC.INSTRUCCION,1,3)),1) CODIGO_INSTRUCCION,
      PROFESION, 
      99 codigo_profesion, 
      case when substr(SEXO,1,1)='M' then 'F' else 'M' end as genero, SEXO,
      case when SUBSTR(ESTADO_CIVIL,1,1)='C' THEN 1 --CASADO
      when SUBSTR(ESTADO_CIVIL,1,1)='S' THEN 2 --SOLTERO
      when SUBSTR(ESTADO_CIVIL,1,1)='D' THEN 3 --DIVORCIADO
      when SUBSTR(ESTADO_CIVIL,1,1)='V' THEN 4 --VIUDO
      ELSE 5 END CODIGO_ESTADO_CIVIL, --UNION LIBRESOLTERO
      ESTADO_CIVIL,
      NACIONALIDAD, 
      (SELECT lpad(max(CODIGO_PAIS),2,'0')||lpad(max(CODIGO_PROVINCIA),2,'0')||lpad(max(CODIGO_CIUDAD),2,'0')||lpad(max(CODIGO_PARROQUIA),2,'0')
      FROM LUGARES WHERE TRIM(PROVINCIA)||'/'||TRIM(CANTON)||'/'||TRIM(PARROQUIA) LIKE TRIM(RC.DOMICILIO)) CODIGO_DOMICILIO,  
      RC.DOMICILIO,CALLE, NUMERO_CASA,  CONDICION_CEDULADO, 
      CASE WHEN LENGTH(TRIM(CONYUGE))>1 THEN 
           F_SEPARA_NOMBRES(CONYUGE,1)
      ELSE ' ' END APELLIDO_PAT_CONY,
      CASE WHEN LENGTH(TRIM(CONYUGE))>1 THEN 
           F_SEPARA_NOMBRES(CONYUGE,2)
      ELSE ' ' END APELLIDO_MAT_CONY ,
      CASE WHEN LENGTH(TRIM(CONYUGE))>1 THEN 
           F_SEPARA_NOMBRES(CONYUGE,3)
      ELSE ' ' END NOBRE1_CONY ,
      CASE WHEN LENGTH(TRIM(CONYUGE))>1 THEN 
           F_SEPARA_NOMBRES(CONYUGE,4)
      ELSE ' ' END NOBRE2_CONY,
      NOMBRE_MADRE, NOMBRE_PADRE, FIRMA, FOTOGRAFIA
      from SOCIOS_CONSULTA_REG_CIVIL RC
      where numero_cedula=PV_NUMERO_CEDULA
      and fecha_consulta=(select max(fecha_consulta) from socios_consulta_reg_civil where numero_cedula=PV_NUMERO_CEDULA);                    

  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_REGISTRO_CIVIL.P_CARGAR_DATOS_SOLI_RC - Error al revisar si hay consultas anteriores al Registro Civil : ' || sqlerrm;
      return;
  END P_CARGAR_DATOS_SOLI_RC; 

--------------------------------------------------------------------------------
--                   ACTUALIZA LOS DATOS DEL REGISTRO CIVIL
--------------------------------------------------------------------------------

PROCEDURE P_ACTUALIZA_CONSULTA(PN_USUARIO_CONSULTA       IN NUMBER,
                             PN_SUCURSAL_CONSULTA      IN NUMBER,
                             PV_NUMERO_CEDULA          IN VARCHAR2,
                             PV_CODIGO_DACTILAR        IN VARCHAR2,
                             PV_NOMBRE                 IN VARCHAR2,
                             PV_LUGAR_NACIMIENTO       IN VARCHAR2,
                             PD_FECHA_NACIMIENTO       IN DATE,
                             PD_FECHA_CEDULACION       IN DATE,
                             PV_FECHA_FALLECIMIENTO    IN VARCHAR2,
                             PV_FECHA_MATRIMONIO       IN VARCHAR2,
                             PV_INSTRUCCION            IN VARCHAR2,
                             PV_PROFESION              IN VARCHAR2,
                             PV_SEXO                   IN VARCHAR2,   
                             PV_ESTADO_CIVIL           IN VARCHAR2,
                             PV_NACIONALIDAD           IN VARCHAR2,
                             PV_DOMICILIO              IN VARCHAR2,
                             PV_CALLE                  IN VARCHAR2,
                             PV_NUMERO_CASA            IN VARCHAR2,
                             PV_CONDICION_CEDULADO     IN VARCHAR2,
                             PV_CONYUGE                IN VARCHAR2,
                             PV_NOMBRE_MADRE           IN VARCHAR2,
                             PV_NOMBRE_PADRE           IN VARCHAR2,
                             PB_FIRMA                  IN BLOB,
                             PB_FOTOGRAFIA             IN BLOB,  
                             Pv_error                  out varchar2)
  
  IS
    historial SOCIOS_CONSULTA_REG_CIVIL%ROWTYPE;
  BEGIN
  
      select * into historial from SOCIOS_CONSULTA_REG_CIVIL where NUMERO_CEDULA=PV_NUMERO_CEDULA and FECHA_CONSULTA = (
      select MAX(FECHA_CONSULTA) from SOCIOS_CONSULTA_REG_CIVIL where NUMERO_CEDULA=PV_NUMERO_CEDULA
      );
  
      update SOCIOS_CONSULTA_REG_CIVIL set 
      FECHA_CONSULTA=sysdate, USUARIO_CONSULTA=PN_USUARIO_CONSULTA, SUCURSAL_CONSULTA=PN_SUCURSAL_CONSULTA,  CODIGO_DACTILAR=PV_CODIGO_DACTILAR, 
      NOMBRE=PV_NOMBRE, FECHA_CEDULACION=PD_FECHA_CEDULACION, 
      FECHA_FALLECIMIENTO=CASE WHEN LENGTH(PV_FECHA_FALLECIMIENTO)>1 THEN TO_DATE(PV_FECHA_FALLECIMIENTO,'DD/MM/YYYY') ELSE NULL END, 
      FECHA_MATRIMONIO=CASE WHEN LENGTH(PV_FECHA_MATRIMONIO)>1 THEN TO_DATE(PV_FECHA_MATRIMONIO,'DD/MM/YYYY') ELSE NULL END, 
      INSTRUCCION=PV_INSTRUCCION, 
      PROFESION=PV_PROFESION, SEXO=PV_SEXO, ESTADO_CIVIL=PV_ESTADO_CIVIL, DOMICILIO=PV_DOMICILIO, 
      CALLE=PV_CALLE, NUMERO_CASA=PV_NUMERO_CASA, CONDICION_CEDULADO=PV_CONDICION_CEDULADO, CONYUGE=PV_CONYUGE,  
      FIRMA=PB_FIRMA, FOTOGRAFIA=PB_FOTOGRAFIA
      where NUMERO_CEDULA=PV_NUMERO_CEDULA and FECHA_CONSULTA = (
      select MAX(FECHA_CONSULTA) from SOCIOS_CONSULTA_REG_CIVIL where NUMERO_CEDULA=PV_NUMERO_CEDULA
      );
      
      insert into SOCIOS_CONSULTA_REG_CIVIL_HISTORIAL
      values (
      sysdate, 
      historial.FECHA_CONSULTA, 
      historial.USUARIO_CONSULTA, 
      historial.SUCURSAL_CONSULTA, 
      historial.NUMERO_CEDULA, 
      historial.CODIGO_DACTILAR, 
      historial.NOMBRE, 
      historial.LUGAR_NACIMIENTO, 
      historial.FECHA_NACIMIENTO, 
      historial.FECHA_CEDULACION, 
      historial.FECHA_FALLECIMIENTO, 
      historial.FECHA_MATRIMONIO, 
      historial.INSTRUCCION, 
      historial.PROFESION, 
      historial.SEXO, 
      historial.ESTADO_CIVIL, 
      historial.NACIONALIDAD, 
      historial.DOMICILIO, 
      historial.CALLE, 
      historial.NUMERO_CASA, 
      historial.CONDICION_CEDULADO, 
      historial.CONYUGE, 
      historial.NOMBRE_MADRE, 
      historial.NOMBRE_PADRE, 
      historial.FIRMA, 
      historial.FOTOGRAFIA 
      );  
      
  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_REGISTRO_CIVIL.P_ACTUALIZA_CONSULTA- Error General: ' || sqlerrm;
      return;
  END P_ACTUALIZA_CONSULTA;
  