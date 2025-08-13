CREATE OR REPLACE package body COOPCREA.PK_EQUIFAX_CREDITO is

  -- Author  : RICARDO VELASTEGUI
  -- Created : 21/10/2022 16:28:54
  -- Purpose : MODULO DE CREDITOS EQUIFAX

  -- Public type declarations


  PROCEDURE  P_GRABAR_EQUI_CRED_CONSULTA(p_idConsulta in number,
                              p_xmlRequest in clob,
                              p_xmlResult in clob,
                              p_mensajeError in varchar2,
                              p_NumeroIdentificacion in varchar2,
                              p_codigoUsuario in number,
                              p_codigoCanal in varchar2,
                              p_Error OUT VARCHAR2)
  IS
     ln_MaxRegistro   number:=0;
  BEGIN

        select MAX(NumConsulta) INTO ln_MaxRegistro
        FROM COOPCREA.EQUI_CRED_CONSULTA;

        if (ln_MaxRegistro is null)then
            ln_MaxRegistro:= 0;
        end if;

        INSERT INTO COOPCREA.EQUI_CRED_CONSULTA(idConsulta,xmlRequest,xmlResult,mensajeError,NumeroIdentificacion,FechaConsulta,codigoUsuario,codigoCanal,NumConsulta,Estado)
        VALUES(p_idConsulta,p_xmlRequest,p_xmlResult,p_mensajeError,p_NumeroIdentificacion,SYSDATE,p_codigoUsuario,p_codigoCanal,ln_MaxRegistro + 1,'0');

  EXCEPTION WHEN OTHERS THEN

      p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_CONSULTA: ' || SQLERRM;

  END P_GRABAR_EQUI_CRED_CONSULTA;

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_IDENTIFICACION_CONSULTADA(p_idConsulta in number,
                              p_NombreSujeto in  varchar2,
                              p_TipoDocumentoDobleInfo in varchar2,
                              p_NumeroDocumentoDobleInfo in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_IDENTIFICACION_CONSULTADA(idConsulta,NombreSujeto,TipoDocumentoDobleInfo,NumeroDocumentoDobleInfo)
        VALUES(p_idConsulta,p_NombreSujeto,p_TipoDocumentoDobleInfo,p_NumeroDocumentoDobleInfo);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_IDENTIFICACION_CONSULTADA: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_IDENTIFICACION_CONSULTADA;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_IDENTIFICACION_CONSULTADA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_IDENTIFICACION_CONSULTADA(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_IDENTIFICACION_CONSULTADA: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_IDENTIFICACION_CONSULTADA;


  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_SEGMENTACION_CREA(p_idConsulta in number,
                              p_ResultadoEvaluacion in number,
                              p_SegmentacionCliente in varchar2,
                              p_ScoreDeudor in number,
                              p_RiesgoAcumulado in number,
                              p_ScoreSobreendeudamiento in number,
                              p_TipoConsulta in varchar2,
                              p_ScoreConyugue in number,
                              p_IngresoValidado in varchar2,
                              p_NivelIngresos in varchar2,
                              p_MontoAprobado in number,
                              p_Plazo in number,
                              p_TasaInteres in number,
                              p_CuotaMensual in number,
                              p_CapacidadPago in number,
                              p_TipoModelo in varchar2,
                              p_TipoClienteTitular in varchar2,
                              p_TipoClienteConyuge in varchar2,
                              p_Garantia in varchar2,
                              p_IngresaApp in varchar2,
                              p_ERROR OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_SEGMENTACION_CREA(idConsulta,
                                                         ResultadoEvaluacion,
                                                         SegmentacionCliente,
                                                         ScoreDeudor,
                                                         RiesgoAcumulado,
                                                         ScoreSobreendeudamiento,
                                                         TipoConsulta,
                                                         ScoreConyugue,
                                                         IngresoValidado,
                                                         NivelIngresos,
                                                         MontoAprobado,
                                                         Plazo,
                                                         TasaInteres,
                                                         CuotaMensual,
                                                         CapacidadPago,
                                                         TipoModelo,
                                                         TipoClienteTitular,
                                                         TipoClienteConyuge,
                                                         Garantia,
                                                         IngresaApp)
        VALUES(p_idConsulta,p_ResultadoEvaluacion,
                              p_SegmentacionCliente,
                              p_ScoreDeudor,
                              p_RiesgoAcumulado,
                              p_ScoreSobreendeudamiento,
                              p_TipoConsulta,
                              p_ScoreConyugue,
                              p_IngresoValidado,
                              p_NivelIngresos,
                              p_MontoAprobado,
                              p_Plazo,
                              p_TasaInteres,
                              p_CuotaMensual,
                              p_CapacidadPago,
                              p_TipoModelo,
                              p_TipoClienteTitular,
                              p_TipoClienteConyuge,
                              p_Garantia,
                              p_IngresaApp);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_SEGMENTACION_CREA: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_SEGMENTACION_CREA;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_SEGMENTACION_CREA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_SEGMENTACION_CREA(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_SEGMENTACION_CREA: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_SEGMENTACION_CREA;

  --================================================================
  --================================================================ 

    PROCEDURE P_GRABAR_EQUI_CRED_POLITICAS(p_idConsulta in number,
                              p_Politica in varchar2,
                              p_Valor in varchar2,
                              p_Decision in varchar2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_POLITICAS(idConsulta,
                                                         Politica,
                                                         Valor,
                                                         Decision)
        VALUES(p_idConsulta,p_Politica,
                              p_Valor,
                              p_Decision);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_POLITICAS: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_POLITICAS;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_POLITICAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_POLITICAS(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_POLITICAS: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_POLITICAS;

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_AHORRO_ENCAJE_CREA(p_idConsulta in number,
                              p_Descripcion in varchar2,
                              p_Valor in varchar2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_AHORRO_ENCAJE_CREA(idConsulta,
                                                         Descripcion,
                                                         Valor)
        VALUES(p_idConsulta,p_Descripcion,p_Valor);
    EXCEPTION WHEN OTHERS THEN
        --p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_AHORRO_ENCAJE_CREA: ' || SQLERRM;
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_AHORRO_ENCAJE_CREA: ';
    END P_GRABAR_EQUI_CRED_AHORRO_ENCAJE_CREA;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_AHORRO_ENCAJE_CREA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_AHORRO_ENCAJE_CREA(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_AHORRO_ENCAJE_CREA: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_AHORRO_ENCAJE_CREA;


  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_PERSONAS_INHABILITADAS(p_idConsulta in number,
                              p_NumeroDocumentoInv in varchar2,
                              p_NombreSujetoInv in varchar2,
                              p_FechaInhabilitacion in date,
                              p_TiempoInhabilitacion in number,
                              p_Accion in varchar2,
                              p_MotivoInv in varchar2,
                              p_CodigoInhabilitado in varchar2,
                              p_NumeroProtestos in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_PERSONAS_INHABILITADAS(idConsulta,
                              NumeroDocumentoInv,
                              NombreSujetoInv,
                              FechaInhabilitacion,
                              TiempoInhabilitacion,
                              Accion,
                              MotivoInv,
                              CodigoInhabilitado,
                              NumeroProtestos)
        VALUES(p_idConsulta,p_NumeroDocumentoInv,
                              p_NombreSujetoInv,
                              p_FechaInhabilitacion,
                              p_TiempoInhabilitacion,
                              p_Accion,
                              p_MotivoInv,
                              p_CodigoInhabilitado,
                              p_NumeroProtestos);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_PERSONAS_INHABILITADAS: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_PERSONAS_INHABILITADAS;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_PERSONAS_INHABILITADAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_PERSONAS_INHABILITADAS(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_PERSONAS_INHABILITADAS: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_PERSONAS_INHABILITADAS;

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_OFERTA_SUGERENCIA(p_idConsulta in number,
                              p_Detalle in varchar2,
                              p_Monto in number,
                              p_Plazo in number,
                              p_Cuota in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_OFERTA_SUGERENCIA(idConsulta,
                              Detalle,
                              Monto,
                              Plazo,
                              Cuota)
        VALUES(p_idConsulta,p_Detalle,
                              p_Monto,
                              p_Plazo,
                              p_Cuota);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_OFERTA_SUGERENCIA: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_OFERTA_SUGERENCIA;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_OFERTA_SUGERENCIA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_OFERTA_SUGERENCIA(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_OFERTA_SUGERENCIA: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_OFERTA_SUGERENCIA;

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_SUJETO_AL_DIA_INFOCOM(p_idConsulta in number,
                              p_Institucion in varchar2,
                              p_FechaCorte in varchar2,
                              p_Mensaje in varchar2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_SUJETO_AL_DIA_INFOCOM(idConsulta,
                                                         Institucion,
                                                         FechaCorte,
                                                         Mensaje)
        VALUES(p_idConsulta,p_Institucion,TO_DATE(p_FechaCorte,'DD/MM/YYYY'),p_Mensaje);
    --EXCEPTION WHEN OTHERS THEN
        --p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_SUJETO_AL_DIA_INFOCOM: ' || SQLERRM;
        --p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_SUJETO_AL_DIA_INFOCOM: ';
    END P_GRABAR_EQUI_CRED_SUJETO_AL_DIA_INFOCOM;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_SUJETO_AL_DIA_INFOCOM(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_SUJETO_AL_DIA_INFOCOM(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_SUJETO_AL_DIA_INFOCOM: ';
        --p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_SUJETO_AL_DIA_INFOCOM: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_SUJETO_AL_DIA_INFOCOM;

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS(p_idConsulta in number,
                              p_Titulo in varchar2,
                              p_TituloWSInv in varchar2,
                              p_PorVencer in number,
                              p_NoDevengaInt in number,
                              p_Vencido in number,
                              p_Total in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS(idConsulta,
                              Titulo,
                              TituloWSInv,
                              PorVencer,
                              NoDevengaInt,
                              Vencido,
                              Total,
                              DemandaJudicial,
                              CarteraCastigada)
        VALUES(p_idConsulta,p_Titulo,
                              p_TituloWSInv,
                              p_PorVencer,
                              p_NoDevengaInt,
                              p_Vencido,
                              p_Total,
                              p_DemandaJudicial,
                              p_CarteraCastigada);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS;


  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL(p_idConsulta in number,
                              p_Pago in number,
                              p_NumeroCreditosComercial in number,
                              p_TotalVencido in number,
                              p_TotalDemanda in number,
                              p_TotalCartera in number,
                              p_Total in number,
                              p_DemandaJudicial in number,
                              p_NumeroCreditosIece in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_CUOTA_ESTIMADA_MENSUAL(idConsulta,
                              Pago,
                              NumeroCreditosComercial,
                              TotalVencido,
                              TotalDemanda,
                              TotalCartera,
                              Total,
                              DemandaJudicial,
                              NumeroCreditosIece)
        VALUES(p_idConsulta,p_Pago,
                              p_NumeroCreditosComercial,
                              p_TotalVencido,
                              p_TotalDemanda,
                              p_TotalCartera,
                              p_Total,
                              p_DemandaJudicial,
                              p_NumeroCreditosIece);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL;


    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_CUOTA_ESTIMADA_MENSUAL(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_CUOTA_ESTIMADA_MENSUAL;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO(p_idConsulta in number,
                              p_Indicador in varchar2,
                              p_Valor in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INDICADOR_PERFIL_CREDITICIO(idConsulta,
                              Indicador,
                              Valor)
        VALUES(p_idConsulta,p_Indicador,
                              p_Valor);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INDICADOR_PERFIL_CREDITICIO(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_CREDITICIO;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR(p_idConsulta in number,
                              p_PrincipalAcreedor in varchar2,
                              p_Porcentaje in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR(idConsulta,
                              PrincipalAcreedor,
                              Porcentaje)
        VALUES(p_idConsulta,p_PrincipalAcreedor,
                              p_Porcentaje);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_PORCENTAJE_DEUDA_ACREEDOR;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_VENCIDO_MAS_RECIENTE(p_idConsulta in number,
                              p_FechaCorte in DATE,
                              p_Institucion in varchar2,
                              p_ValorTotalVencido in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_VENCIDO_MAS_RECIENTE(idConsulta,
                              FechaCorte,
                              Institucion,
                              ValorTotalVencido)
        VALUES(p_idConsulta,p_FechaCorte,
                              p_Institucion,
                              p_ValorTotalVencido);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_VENCIDO_MAS_RECIENTE: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_VENCIDO_MAS_RECIENTE;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_VENCIDO_MAS_RECIENTE(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_VENCIDO_MAS_RECIENTE(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_VENCIDO_MAS_RECIENTE: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_VENCIDO_MAS_RECIENTE;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_OPERACION_MAS_RECIENTE(p_idConsulta in number,
                              p_Institucion in varchar2,
                              p_ValorOperacion in number,
                              p_FechaConcesion in VARCHAR2,
                              p_FechaCancelacion in VARCHAR2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_OPERACION_MAS_RECIENTE(idConsulta,
                              Institucion,
                              ValorOperacion,
                              FechaConcesion,
                              FechaCancelacion)
        VALUES(p_idConsulta,p_Institucion,
                              p_ValorOperacion,
                              TO_DATE(p_FechaConcesion,'DD/MM/YYYY'),
                              TO_DATE(p_FechaCancelacion,'DD/MM/YYYY'));
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_OPERACION_MAS_RECIENTE: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_OPERACION_MAS_RECIENTE;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_OPERACION_MAS_RECIENTE(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_OPERACION_MAS_RECIENTE(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_OPERACION_MAS_RECIENTE: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_OPERACION_MAS_RECIENTE;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_TENDENCIA_DEUDA(p_idConsulta in number,
                              p_Deuda_3 in number,
                              p_Deuda_1 in number,
                              p_Disminucion in number,
                              p_Porcentaje in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_TENDENCIA_DEUDA(idConsulta,
                              Deuda_3,
                              Deuda_1,
                              Disminucion,
                              Porcentaje)
        VALUES(p_idConsulta,p_Deuda_3,
                              p_Deuda_1,
                              p_Disminucion,
                              p_Porcentaje);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_TENDENCIA_DEUDA: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_TENDENCIA_DEUDA;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_TENDENCIA_DEUDA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_TENDENCIA_DEUDA(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_TENDENCIA_DEUDA: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_TENDENCIA_DEUDA;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_Institucion in varchar2,
                              p_CodigoInstitucionInv in number,
                              p_TotalPorVencer in number,
                              p_PorVencer0a1 in number,
                              p_PorVencer1a3 in number,
                              p_PorVencer3a6 in number,
                              p_PorVencer6a12 in number,
                              p_PorVencer12 in number,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN(idConsulta,
                              FechaCorte,
                              Institucion,
                              CodigoInstitucionInv,
                              TotalPorVencer,
                              PorVencer0a1,
                              PorVencer1a3,
                              PorVencer3a6,
                              PorVencer6a12,
                              PorVencer12)
        VALUES(p_idConsulta,TO_DATE(p_FechaCorte,'DD/MM/YYYY HH24:MI:SS'),
                              p_Institucion,
                              p_CodigoInstitucionInv,
                              p_TotalPorVencer,
                              p_PorVencer0a1,
                              p_PorVencer1a3,
                              p_PorVencer3a6,
                              p_PorVencer6a12,
                              p_PorVencer12);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_ANALISIS_SALDOS_POR_VENCER_SIST_FIN;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2(p_idConsulta in number,
                              p_Indicador in varchar2,
                              p_Valor in varchar2,
                              p_Fecha in DATE,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2(idConsulta,
                              Indicador,
                              Valor,
                              Fecha)
        VALUES(p_idConsulta,p_Indicador,
                              TRIM(p_Valor),
                              p_Fecha);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_INDICADOR_PERFIL_RIESGO_DIRECTO_6_MESES2;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE(p_idConsulta in number,
                              p_Titulo in varchar2,
                              p_PrimeraFecha in varchar2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE(idConsulta,
                            Titulo,
                            PrimeraFecha)
        VALUES(p_idConsulta,p_Titulo,
                            to_date(p_PrimeraFecha,'DD/MM/YYYY HH24:MI:SS'));
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_MANTIENE_HISTORIAL_CREDITICIO_DESDE;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SICOM(p_idConsulta in number,
                              p_Institucion in varchar2,
                              p_FechaCorte in VARCHAR2,
                              p_TipoDeudor in varchar2,
                              p_Total in number,
                              p_PorVencer in number,
                              p_NoDevengaInt in number,
                              p_Vencido in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_DiasVencido in number,
                              p_CodigoInstitucionInv in number,
                              p_CodTipoDeudorInv in varchar2,
                              p_NumeroDocumentoInv in varchar2,
                              p_NombreSujetoInv in varchar2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INFORMACION_ACTUAL_SICOM(idConsulta,
                              Institucion,
                              FechaCorte,
                              TipoDeudor,
                              Total,
                              PorVencer,
                              NoDevengaInt,
                              Vencido,
                              DemandaJudicial,
                              CarteraCastigada,
                              DiasVencido,
                              CodigoInstitucionInv,
                              CodTipoDeudorInv,
                              NumeroDocumentoInv,
                              NombreSujetoInv)
        VALUES(p_idConsulta,p_Institucion,
                              TO_DATE(p_FechaCorte,'DD/MM/YYYY HH24:MI:SS'),
                              p_TipoDeudor,
                              p_Total,
                              p_PorVencer,
                              p_NoDevengaInt,
                              p_Vencido,
                              p_DemandaJudicial,
                              p_CarteraCastigada,
                              p_DiasVencido,
                              p_CodigoInstitucionInv,
                              p_CodTipoDeudorInv,
                              p_NumeroDocumentoInv,
                              p_NombreSujetoInv);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SICOM: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SICOM;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SICOM(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INFORMACION_ACTUAL_SICOM(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SICOM: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SICOM;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_Institucion in VARCHAR2,
                              p_TipoDeudor in VARCHAR2,
                              p_CodTipoCreditoInv in VARCHAR2,
                              p_TipoCredito in VARCHAR2,
                              p_Calificacion in VARCHAR2,
                              p_PorVencer IN NUMBER,
                              p_NoDevengaInt IN NUMBER,
                              p_Vencido IN NUMBER,
                              p_DemandaJudicial IN NUMBER,
                              p_CarteraCastigada IN NUMBER,
                              p_Total IN NUMBER,
                              p_DiasVencido IN NUMBER,
                              p_MayorPlazoVencidoInv in VARCHAR2,
                              p_SaldoTotalInv in NUMBER,
                              p_CodTipoDeudorInv in VARCHAR2,
                              p_NumeroDocumentoInv in VARCHAR2,
                              p_NombreSujetoInv in VARCHAR2,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES(idConsulta,
                              FechaCorte,
                              Institucion,
                              TipoDeudor,
                              CodTipoCreditoInv,
                              TipoCredito,
                              Calificacion,
                              PorVencer,
                              NoDevengaInt,
                              Vencido,
                              DemandaJudicial,
                              CarteraCastigada,
                              Total,
                              DiasVencido,
                              MayorPlazoVencidoInv,
                              SaldoTotalInv,
                              CodTipoDeudorInv,
                              NumeroDocumentoInv,
                              NombreSujetoInv,
                              CodigoInstitucionInv)
        VALUES(p_idConsulta,TO_DATE(p_FechaCorte,'DD/MM/YYYY HH24:MI:SS'),
                              p_Institucion,
                              p_TipoDeudor,
                              p_CodTipoCreditoInv,
                              p_TipoCredito,
                              p_Calificacion,
                              p_PorVencer,
                              p_NoDevengaInt,
                              p_Vencido,
                              p_DemandaJudicial,
                              p_CarteraCastigada,
                              p_Total,
                              p_DiasVencido,
                              p_MayorPlazoVencidoInv,
                              p_SaldoTotalInv,
                              p_CodTipoDeudorInv,
                              p_NumeroDocumentoInv,
                              p_NombreSujetoInv,
                              p_CodigoInstitucionInv);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_INFORMACION_ACTUAL_SEPS_MIES;


  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Institucion in VARCHAR2,
                              p_CodigoTipoDeudorInv in VARCHAR2,
                              p_TipoDeudor in VARCHAR2,
                              p_CodigoTipoCreditoInv in VARCHAR2,
                              p_TipoCredito in VARCHAR2,
                              p_CodigoCausalVinculacionInv in varchar2,
                              p_CausalVinculacion in varchar2,
                              p_Calificacion in VARCHAR2,
                              p_CalificacionHomologada in varchar2,
                              p_TotalVencer IN NUMBER,
                              p_NoDevengaInt IN NUMBER,
                              p_TotalVencido IN NUMBER,
                              p_DemandaJudicial IN NUMBER,
                              p_CarteraCastigada IN NUMBER,
                              p_SaldoDeuda IN NUMBER,
                              p_AcuerdoConcordato in VARCHAR2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS(idConsulta,
                              FechaCorte,
                              CodigoInstitucionInv,
                              Institucion,
                              CodigoTipoDeudorInv,
                              TipoDeudor,
                              CodigoTipoCreditoInv,
                              TipoCredito,
                              CodigoCausalVinculacionInv,
                              CausalVinculacion,
                              Calificacion,
                              CalificacionHomologada,
                              TotalVencer,
                              NoDevengaInt,
                              TotalVencido,
                              DemandaJudicial,
                              CarteraCastigada,
                              SaldoDeuda,
                              AcuerdoConcordato)
        VALUES(p_idConsulta,TO_DATE(p_FechaCorte,'DD/MM/YYYY'),
                              p_CodigoInstitucionInv,
                              p_Institucion,
                              p_CodigoTipoDeudorInv,
                              p_TipoDeudor,
                              p_CodigoTipoCreditoInv,
                              p_TipoCredito,
                              p_CodigoCausalVinculacionInv,
                              p_CausalVinculacion,
                              p_Calificacion,
                              p_CalificacionHomologada,
                              p_TotalVencer,
                              p_NoDevengaInt,
                              p_TotalVencido,
                              p_DemandaJudicial,
                              p_CarteraCastigada,
                              p_SaldoDeuda,
                              p_AcuerdoConcordato);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_WSO_DEUDA_REPORTADA_POR_SBS;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES(p_idConsulta in number,
                              p_TipoDeudor in VARCHAR2,
                              p_NombreTitular in VARCHAR2,
                              p_IdentificacionTitular in VARCHAR2,
                              p_NumeroOperacion in VARCHAR2,
                              p_Institucion in VARCHAR2,
                              p_DeudaTotal IN NUMBER,
                              p_CodigoInstitucionParam in NUMBER,
                              p_OperacionParam in VARCHAR2,
                              p_TipoDocumentoTitularParam in VARCHAR2,
                              p_NumeroDocumentoTitularParam in VARCHAR2,
                              p_FechaCorteParam in varchar2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES(idConsulta,
                              TipoDeudor,
                              NombreTitular,
                              IdentificacionTitular,
                              NumeroOperacion,
                              Institucion,
                              DeudaTotal,
                              CodigoInstitucionParam,
                              OperacionParam,
                              TipoDocumentoTitularParam,
                              NumeroDocumentoTitularParam,
                              FechaCorteParam)
        VALUES(p_idConsulta,p_TipoDeudor,
                              p_NombreTitular,
                              p_IdentificacionTitular,
                              p_NumeroOperacion,
                              p_Institucion,
                              p_DeudaTotal,
                              p_CodigoInstitucionParam,
                              p_OperacionParam,
                              p_TipoDocumentoTitularParam,
                              p_NumeroDocumentoTitularParam,
                              to_date(p_FechaCorteParam,'DD/MM/YYYY'));
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_VIGENTES;


  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES(p_idConsulta in number,
                              p_TipoDeudor in VARCHAR2,
                              p_FechaConcesion in VARCHAR2,
                              p_FechaEliminacion in VARCHAR2,
                              p_NumeroDocumento in VARCHAR2,
                              p_NombreSujeto in VARCHAR2,
                              p_Institucion in VARCHAR2,
                              p_NumeroOperacion in VARCHAR2,
                              p_ValorOperacion IN NUMBER,
                              p_FechaCancelacion in VARCHAR2,
                              p_FechaCorteInv in VARCHAR2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES(idConsulta,
                              TipoDeudor,
                              FechaConcesion,
                              FechaEliminacion,
                              NumeroDocumento,
                              NombreSujeto,
                              Institucion,
                              NumeroOperacion,
                              ValorOperacion,
                              FechaCancelacion,
                              FechaCorteInv)
        VALUES(p_idConsulta,p_TipoDeudor,
                              TO_DATE(p_FechaConcesion,'DD/MM/YYYY'),
                              TO_DATE(p_FechaEliminacion,'DD/MM/YYYY'),
                              p_NumeroDocumento,
                              p_NombreSujeto,
                              p_Institucion,
                              p_NumeroOperacion,
                              p_ValorOperacion,
                              TO_DATE(p_FechaCancelacion,'DD/MM/YYYY'),
                              TO_DATE(p_FechaCorteInv,'DD/MM/YYYY'));
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_GARANTIAS_PERSONALES_CODEUDORES_NO_VIGENTES;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS(p_idConsulta in number,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Institucion in VARCHAR2,
                              p_Vinculacion in VARCHAR2,
                              p_Causal in VARCHAR2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS(idConsulta,
                              CodigoInstitucionInv,
                              Institucion,
                              Vinculacion,
                              Causal)
        VALUES(p_idConsulta,p_CodigoInstitucionInv,
                              p_Institucion,
                              p_Vinculacion,
                              p_Causal);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_VINCULACIONES_A_INSTITUCIONES_FINANCIERAS;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO(p_idConsulta in number,
                              p_NombreCliente in VARCHAR2,
                              p_Mes1 in VARCHAR2,
                              p_Mes2 in VARCHAR2,
                              p_Mes3 in VARCHAR2,
                              p_Mes4 in VARCHAR2,
                              p_Mes5 in VARCHAR2,
                              p_Mes6 in VARCHAR2,
                              p_Mes7 in VARCHAR2,
                              p_Mes8 in VARCHAR2,
                              p_Mes9 in VARCHAR2,
                              p_Mes10 in VARCHAR2,
                              p_Mes11 in VARCHAR2,
                              p_Mes12 in VARCHAR2,
                              p_ResaltadaInv in VARCHAR2,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO(idConsulta,
                              NombreCliente,
                              Mes1,
                              Mes2,
                              Mes3,
                              Mes4,
                              Mes5,
                              Mes6,
                              Mes7,
                              Mes8,
                              Mes9,
                              Mes10,
                              Mes11,
                              Mes12,
                              ResaltadaInv)
        VALUES(p_idConsulta,p_NombreCliente,
                              p_Mes1,
                              p_Mes2,
                              p_Mes3,
                              p_Mes4,
                              p_Mes5,
                              p_Mes6,
                              p_Mes7,
                              p_Mes8,
                              p_Mes9,
                              p_Mes10,
                              p_Mes11,
                              p_Mes12,
                              p_ResaltadaInv);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_ENTIDADES_QUE_HAN_CONSULTADO;

 --================================================================
 --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_Total in NUMBER,
                              p_Vencidos in NUMBER,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA(idConsulta,
                              FechaCorte,
                              Total,
                              Vencidos)
        VALUES(p_idConsulta,TO_DATE(p_FechaCorte,'DD/MM/YYYY'),
                              p_Total,
                              p_Vencidos);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_WSO_GRAFICAR_EVOLUCION_DEUDA;

  --================================================================
  --================================================================

    PROCEDURE P_GRABAR_EQUI_CRED_SCORE_3_VG(p_idConsulta in number,
                              p_Score in NUMBER,
                              p_Porcentaje in NUMBER,
                              p_RiesgoInv in NUMBER,
                              p_Error OUT VARCHAR2) 
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_SCORE_3_VG(idConsulta,
                              Score,
                              Porcentaje,
                              RiesgoInv)
        VALUES(p_idConsulta,p_Score,
                              p_Porcentaje,
                              p_RiesgoInv);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_SCORE_3_VG: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_SCORE_3_VG;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_SCORE_3_VG(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_SCORE_3_VG(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_SCORE_3_VG: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_SCORE_3_VG;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_WSONUMEROTARJETASVIGENTES(p_idConsulta in number,
                              p_NumeroTarjetas IN NUMBER,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_WSONUMEROTARJETASVIGENTES(idConsulta,
                              NumeroTarjetas)
        VALUES(p_idConsulta,p_NumeroTarjetas);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_WSONUMEROTARJETASVIGENTES: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_WSONUMEROTARJETASVIGENTES;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_WSONUMEROTARJETASVIGENTES(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_WSONUMEROTARJETASVIGENTES(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_WSONUMEROTARJETASVIGENTES: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_WSONUMEROTARJETASVIGENTES;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_NOM_INSTITUCION in VARCHAR2,
                              p_TIPO_DEUDOR in VARCHAR2,
                              p_VAL_X_VENCER in NUMBER,
                              p_VAL_VENCIDO in NUMBER,
                              p_VAL_NDI in VARCHAR2,
                              p_VAL_DEM_JUDICIAL in NUMBER,
                              p_VAL_CART_CASTIGADA in NUMBER,
                              p_NUM_DIAS_VENCIDO_ACTUALIZADO in NUMBER,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM(idConsulta,
                              FechaCorte,
                              NOM_INSTITUCION,
                              TIPO_DEUDOR,
                              VAL_X_VENCER,
                              VAL_VENCIDO,
                              VAL_NDI,
                              VAL_DEM_JUDICIAL,
                              VAL_CART_CASTIGADA,
                              NUM_DIAS_VENCIDO_ACTUALIZADO)
        VALUES(p_idConsulta,p_FechaCorte,
                              p_NOM_INSTITUCION,
                              p_TIPO_DEUDOR,
                              p_VAL_X_VENCER,
                              p_VAL_VENCIDO,
                              p_VAL_NDI,
                              p_VAL_DEM_JUDICIAL,
                              p_VAL_CART_CASTIGADA,
                              p_NUM_DIAS_VENCIDO_ACTUALIZADO);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_SICOM;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_NOM_INSTITUCION in VARCHAR2,
                              p_NOM_TIPO_CRED in VARCHAR2,
                              p_TIPO_DEUDOR in VARCHAR2,
                              p_COD_CALIFICACION_ORIGEN in VARCHAR2,
                              p_VAL_X_VENCER in NUMBER,
                              p_VAL_VENCIDO in NUMBER,
                              p_VAL_NDI in VARCHAR2,
                              p_VAL_DEM_JUDICIAL in NUMBER,
                              p_VAL_CART_CASTIGADA in NUMBER,
                              p_NUM_DIAS_VENCIDO_ACTUALIZADO in NUMBER,
                              p_Error OUT VARCHAR2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR(idConsulta,
                              FechaCorte,
                              NOM_INSTITUCION,
                              NOM_TIPO_CRED,
                              TIPO_DEUDOR,
                              COD_CALIFICACION_ORIGEN,
                              VAL_X_VENCER,
                              VAL_VENCIDO,
                              VAL_NDI,
                              VAL_DEM_JUDICIAL,
                              VAL_CART_CASTIGADA,
                              NUM_DIAS_VENCIDO_ACTUALIZADO)
        VALUES(p_idConsulta,p_FechaCorte,
                              p_NOM_INSTITUCION,
                              p_NOM_TIPO_CRED,
                              p_TIPO_DEUDOR,
                              p_COD_CALIFICACION_ORIGEN,
                              p_VAL_X_VENCER,
                              p_VAL_VENCIDO,
                              p_VAL_NDI,
                              p_VAL_DEM_JUDICIAL,
                              p_VAL_CART_CASTIGADA,
                              p_NUM_DIAS_VENCIDO_ACTUALIZADO);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_EVO_HISTORICA_Y_DIST_ENDEUDAMIENTO_RFR;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_DEUDA_HISTORICA(p_idConsulta in number,
                              p_FechaCorte in VARCHAR2,
                              p_FechaCorteParam in VARCHAR2,
                              p_PorVencer in number,
                              p_NoDevengaInt IN NUMBER,
                              p_Vencido0a1 in number,
                              p_Vencido1a2 in number,
                              p_Vencido2a3 in number,
                              p_Vencido3a6 in number,
                              p_Vencido6a9 in number,
                              p_Vencido9a12 in number,
                              p_Vencido12a24 in number,
                              p_Vencido24 in number,
                              p_Vencido36 in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_SaldoDeuda in number,
                              p_tipoDeudaParam in VARCHAR2,
                              p_Error OUT VARCHAR2)
     IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_DEUDA_HISTORICA(idConsulta,
                              FechaCorte,
                              FechaCorteParam,
                              PorVencer,
                              NoDevengaInt,
                              Vencido0a1,
                              Vencido1a2,
                              Vencido2a3,
                              Vencido3a6,
                              Vencido6a9,
                              Vencido9a12,
                              Vencido12a24,
                              Vencido24,
                              Vencido36,
                              DemandaJudicial,
                              CarteraCastigada,
                              SaldoDeuda,
                              tipoDeudaParam)
        VALUES(p_idConsulta,TO_DATE(p_FechaCorte,'DD/MM/YYYY HH24:MI:SS'),
                              TO_DATE(p_FechaCorteParam,'DD/MM/YYYY HH24:MI:SS'),
                              p_PorVencer,
                              p_NoDevengaInt,
                              p_Vencido0a1,
                              p_Vencido1a2,
                              p_Vencido2a3,
                              p_Vencido3a6,
                              p_Vencido6a9,
                              p_Vencido9a12,
                              p_Vencido12a24,
                              p_Vencido24,
                              p_Vencido36,
                              p_DemandaJudicial,
                              p_CarteraCastigada,
                              p_SaldoDeuda,
                              p_tipoDeudaParam);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_DEUDA_HISTORICA: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_DEUDA_HISTORICA;  

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_DEUDA_HISTORICA(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_DEUDA_HISTORICA(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_DEUDA_HISTORICA: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_DEUDA_HISTORICA;

  --================================================================
  --================================================================                    

    PROCEDURE P_GRABAR_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS(p_idConsulta in number,
                              p_Titulo in varchar2,
                              p_CodigoInstitucionInv IN NUMBER,
                              p_Vencido0a1 in number,
                              p_Vencido1a2 in number,
                              p_Vencido2a3 in number,
                              p_Vencido3a6 in number,
                              p_Vencido6a9 in number,
                              p_Vencido9a12 in number,
                              p_Vencido12a24 in number,
                              p_Vencido24 in number,
                              p_Vencido36 in number,
                              p_DemandaJudicial in number,
                              p_CarteraCastigada in number,
                              p_Total in number,
                              p_Error OUT VARCHAR2)
     IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS(idConsulta,
                              Titulo,
                              CodigoInstitucionInv,
                              Vencido0a1,
                              Vencido1a2,
                              Vencido2a3,
                              Vencido3a6,
                              Vencido6a9,
                              Vencido9a12,
                              Vencido12a24,
                              Vencido24,
                              Vencido36,
                              DemandaJudicial,
                              CarteraCastigada,
                              Total)
        VALUES(p_idConsulta,p_Titulo,
                              p_CodigoInstitucionInv,
                              p_Vencido0a1,
                              p_Vencido1a2,
                              p_Vencido2a3,
                              p_Vencido3a6,
                              p_Vencido6a9,
                              p_Vencido9a12,
                              p_Vencido12a24,
                              p_Vencido24,
                              p_Vencido36,
                              p_DemandaJudicial,
                              p_CarteraCastigada,
                              p_Total);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS: ' || SQLERRM;
    END P_GRABAR_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS;

    PROCEDURE P_GRABAR_MENSAJE_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS(p_idConsulta in number,
                              p_mensajeError in varchar2,
                              p_Error out varchar2)
    IS
    BEGIN
        INSERT INTO COOPCREA.EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS(idConsulta,mensajeError)
        VALUES(p_idConsulta,p_mensajeError);
    EXCEPTION WHEN OTHERS THEN
        p_Error:='Error PK_EQUIFAX_CREDITO.P_GRABAR_MENSAJE_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS: ' || SQLERRM;
    END P_GRABAR_MENSAJE_EQUI_CRED_DETALLE_OPERACIONES_VENCIDAS;

  --================================================================
  --================================================================                    

    PROCEDURE P_PROCESAR_EQUI_CRED_RESUMEN_SOCIO(p_idConsulta in number,
                              p_Error OUT VARCHAR2
                              )
    AS
        identificacion          COOPCREA.EQUI_CRED_RESUMEN_SOCIO.IDENTIFICACION%TYPE;
        -- Cursor para resumir datos del cliente
        CURSOR cursor_info_data (codigo COOPCREA.EQUI_CRED_RESUMEN_SOCIO.IDENTIFICACION%TYPE)
        IS
        WITH PERSONAS AS (
                SELECT * FROM COOPCREA.SOCIOS T1 WHERE T1.MCLI_NUMERO_ID = codigo
            ), EQUIFAX AS (
                SELECT
                  ecic.idconsulta AS ID_CONSULTA
                , t2.FECHACONSULTA AS FECHA_CONSULTA
                , T3.CODIGO_SOCIO
                --, ecic.numerodocumentodobleinfo AS IDENTIFICACION
                , TO_NUMBER(REPLACE(ecsc.scoredeudor, 'SIN SCORE', NULL)) score_deudor
                , ecipc.valor AS no_operacion_vig
                , TO_NUMBER(REPLACE(ecipc1.valor,'%','')) AS porc_usa_tc
                , TO_NUMBER(ecipc2.valor) AS saldo_tc
                , ecw.numerotarjetas AS no_tc_activas
                , eccem.pago AS cuota_estimada
                , ecvdts1.total_sfn AS deuda_SFN
                FROM COOPCREA.equi_cred_identificacion_consultada ecic
                INNER JOIN (
                    SELECT ECIC.NUMERODOCUMENTODOBLEINFO, max(ECIC.IDCONSULTA) AS IDCONSULTA
                    FROM COOPCREA.equi_cred_identificacion_consultada ecic		
                    GROUP BY ECIC.NUMERODOCUMENTODOBLEINFO
                ) t4 ON ecic.NUMERODOCUMENTODOBLEINFO = t4.NUMERODOCUMENTODOBLEINFO AND t4.IDCONSULTA = ecic.IDCONSULTA
                INNER JOIN COOPCREA.EQUI_CRED_CONSULTA T2 ON ecic.IDCONSULTA = T2.IDCONSULTA
                INNER JOIN COOPCREA.SOCIOS T3 ON ecic.NUMERODOCUMENTODOBLEINFO  = T3.MCLI_NUMERO_ID 
                    AND T3.CODIGO_SOCIO IN ( SELECT CODIGO_SOCIO FROM PERSONAS )  
                LEFT JOIN COOPCREA.equi_cred_segmentacion_crea ecsc  ON ecic.idconsulta=ecsc.idconsulta
                LEFT JOIN (SELECT idconsulta, valor FROM COOPCREA.equi_cred_indicador_perfil_crediticio ecipc WHERE indicador = 'Número de instituciones acreedoras actuales') ecipc ON ecic.idconsulta=ecipc.idconsulta
                LEFT JOIN (SELECT idconsulta, valor FROM COOPCREA.equi_cred_indicador_perfil_crediticio ecipc WHERE indicador = 'Porcentaje utilización de las tarjetas de crédito') ecipc1 ON ecic.idconsulta=ecipc1.idconsulta
                LEFT JOIN (SELECT idconsulta, valor FROM COOPCREA.equi_cred_indicador_perfil_crediticio ecipc WHERE indicador = 'Valor por Vencer de 0 a 1 mes de tarjetas') ecipc2 ON ecic.idconsulta=ecipc2.idconsulta
                LEFT JOIN COOPCREA.equi_cred_wsonumerotarjetasvigentes ecw ON ecic.idconsulta=ecw.idconsulta
                LEFT JOIN COOPCREA.equi_cred_cuota_estimada_mensual eccem ON ecic.idconsulta=eccem.idconsulta
                LEFT JOIN (
                    SELECT idconsulta, SUM(total) AS total_sfn 
                    FROM COOPCREA.equi_cred_valor_deuda_total_4segmentos ecvdts
                    WHERE titulo IN ('Sistema Financiero Regulado SB','Entidades Reguladas SEPS') 
                    GROUP BY idconsulta
                ) ecvdts1 ON ecic.idconsulta=ecvdts1.idconsulta
            ), TRABAJO_PRINCIPAL AS (
                SELECT 
                    T1.CODIGO_SOCIO, 
                    MAX(( TIEMPO_ACT_PRINCIPAL * 
                        (CASE 
                            WHEN T1.TIPO_TIEMPO = 'D' THEN 1
                            WHEN T1.TIPO_TIEMPO = 'M' THEN 30
                            WHEN T1.TIPO_TIEMPO = 'A' THEN 365
                            WHEN T1.TIPO_TIEMPO = 'N' THEN 0			
                        END)
                    )/365) AS TIEMPO_ANIOS_TRABAJADO	
                FROM COOPCREA.SOCIOS_TRABAJO_PRINCIPAL T1
                INNER JOIN ( 
                    SELECT CODIGO_SOCIO, MAX(FECHA_INGRESO)  AS FECHA_INGRESO 
                    FROM SOCIOS_TRABAJO_PRINCIPAL	
                    WHERE CODIGO_SOCIO IN ( SELECT CODIGO_SOCIO FROM PERSONAS ) 
                    GROUP BY CODIGO_SOCIO
                )T2 ON T1.CODIGO_SOCIO  = T2.CODIGO_SOCIO AND T1.FECHA_INGRESO = T2.FECHA_INGRESO	
                WHERE T1.CODIGO_SOCIO  IN ( SELECT CODIGO_SOCIO FROM PERSONAS )  	
                GROUP BY T1.CODIGO_SOCIO
            ),  DATOS_RESIDENCIA AS (
                SELECT DIR.*, SFP.DESCRIPCION AS PARROQUIA FROM (
                    SELECT 		
                      T4.CODIGO_SOCIO
                    , CASE 
                        WHEN T4.MCLI_LUGAR_DIR IN ('4','5') THEN '0' || T4.MCLI_LUGAR_DIR
                        WHEN T4.MCLI_LUGAR_DIR = '.' THEN NULL				
                    ELSE MCLI_LUGAR_DIR END AS MCLI_LUGAR_DIR
                    , DECODE(T4.CODIGO_RESIDENCIA,
                                'F','VIVE CON FAMILIARES',
                                'N','PROPIA NO HIPOTECADO',
                                'P','PROPIA HIPOTECADA',
                                'S','PRESTADA',
                                'A','ARRENDADA',
                                NULL		
                    ) AS TIPO_VIVIENDA
                    , CASE WHEN TRIM(T4.MCLI_TELEFONOS) 
                            IN ('0720000','07070700000000','070700000','070700000',
                                '0700000000','0700000','020000000','000-000','000000000',
                                '00000000','...........','.......','.', '07', '0', '070000000',
                                '0000000', 'S/N', '072000000', '00000') THEN NULL
                            WHEN LENGTH(T4.MCLI_TELEFONOS) < 6 THEN NULL
                            ELSE T4.MCLI_TELEFONOS END  			  
                        AS TELEFONO_RESIDENCIA
                    , CASE WHEN SUBSTR(T4.MCLI_LUGAR_DIR, 1, 2) = '.' THEN '0' ELSE SUBSTR(T4.MCLI_LUGAR_DIR, 1, 2) END AS ID_PAIS
                    , CASE WHEN SUBSTR(T4.MCLI_LUGAR_DIR, 3, 2) IS NULL THEN '0' ELSE SUBSTR(T4.MCLI_LUGAR_DIR, 3, 2) END AS ID_PROVINCIA
                    , CASE WHEN SUBSTR(T4.MCLI_LUGAR_DIR, 5, 2) IS NULL THEN '0' ELSE SUBSTR(T4.MCLI_LUGAR_DIR, 5, 2) END AS ID_CIUDAD
                    , CASE WHEN SUBSTR(T4.MCLI_LUGAR_DIR, 7, 2) IS NULL THEN '0' ELSE SUBSTR(T4.MCLI_LUGAR_DIR, 7, 2) END AS ID_PARROQUIA	
                    FROM COOPCREA.SOCIOS_DIRECCIONES T4
                    INNER JOIN (
                        -- EXTRAER EL MENOR REGISTRO DE LA DIRECCION
                        -- CRITERIO, EL SOCIO REGISTRO LA DIRECCION MAS IMPORTE PRIMERO
                        SELECT T2.CODIGO_SOCIO, T2.FECHA_INGRESO, MIN(T2.NUM_REGISTRO) AS NUM_REGISTRO
                        FROM COOPCREA.SOCIOS_DIRECCIONES T2
                        INNER JOIN (
                            -- EXTRAER LA DIRECCION DE LA ULTIMA ACTUALIZACION
                            SELECT T1.CODIGO_SOCIO, MAX(T1.FECHA_INGRESO) AS FECHA_INGRESO 
                            FROM COOPCREA.SOCIOS_DIRECCIONES T1
                            WHERE T1.CODIGO_SOCIO IN ( SELECT CODIGO_SOCIO FROM PERSONAS )
                            GROUP BY T1.CODIGO_SOCIO
                        ) T3 ON T2.CODIGO_SOCIO = T3.CODIGO_SOCIO AND T2.FECHA_INGRESO = T3.FECHA_INGRESO
                        -- WHERE T2.CODIGO_SOCIO= 143102
                        GROUP BY T2.CODIGO_SOCIO,T2.FECHA_INGRESO
                    )T5 ON T4.CODIGO_SOCIO = T5.CODIGO_SOCIO 
                    AND T4.NUM_REGISTRO = T5.NUM_REGISTRO  
                    AND T4.FECHA_INGRESO = T5.FECHA_INGRESO	
                    
                    WHERE T4.CODIGO_SOCIO IN ( SELECT CODIGO_SOCIO FROM PERSONAS )
                ) DIR
                LEFT JOIN SIFV_PARROQUIAS SFP ON 
                    DIR.ID_PAIS = SFP.CODIGO_PAIS  AND 
                    DIR.ID_PROVINCIA = SFP.CODIGO_PROVINCIA AND 
                    DIR.ID_CIUDAD = SFP.CODIGO_CIUDAD AND 
                    DIR.ID_PARROQUIA = SFP.CODIGO_PARROQUIA	
            ), DATOS_SALDOS AS (
                SELECT CODIGO_SOCIO, COUNT(NUMERO_CREDITO)  AS NUMERO_CREDITOS_CONSALDOS, SUM(CC.SALDO_CAPITAL)  AS SALDO_CREDITOS
                FROM CRED_CREDITOS CC
                WHERE 
                    CC.ESTADO_CRED IN ('L','C') AND 
                    CC.SALDO_CAPITAL > 0 AND 
                    CODIGO_SOCIO IN ( SELECT CODIGO_SOCIO FROM PERSONAS )
                GROUP BY CODIGO_SOCIO
            ), VALIDAR_DATOS AS (
                SELECT
                      SYSDATE AS FECHA_GENERA
                    , SS.CODIGO_SOCIO
                    , SS.mcli_numero_id AS IDENTIFICACION
                    , SS.CODIGO_ESTADO_CIVIL
                    , DECODE(SS.CODIGO_ESTADO_CIVIL,
                                         '1', 'CASADO(A)',
                                         '2', 'SOLTERO(A)',
                                         '3', 'DIVORCIADO(A)',
                                         '4', 'VIUDO(A)',
                                         '5', 'UNION LIBRE',
                                         NULL
                      ) ESTADO_CIVIL    
                    , SS.MCLI_FECNACI AS FECHA_NACIMIENTO
                    , TRUNC((SYSDATE - (
                            CASE 
                                WHEN SS.SING_TIPOPERSONA = 1 THEN (SELECT SING_FECNACI FROM SOCIOS_SOLISOC_PERS_NATURAL PN WHERE PN.CODIGO_SOCIO=SS.CODIGO_SOCIO)
                                ELSE NULL END      
                        ))/365.25) AS SOCIO_EDAD   
                    , SS.CODIGO_INSTRUCCION
                    --, UPPER(SSI.DESCRIPCION) AS INSTRUCCION_ACADEMICA
                    , CASE 
                        WHEN UPPER(SSI.DESCRIPCION) IN ('NINGUNA', 'BÁSICO', 'PRIMARIA') THEN 'PRIMARIA'
                        WHEN UPPER(SSI.DESCRIPCION) IN ('SECUNDARIA') THEN 'SECUNDARIA'
                        WHEN UPPER(SSI.DESCRIPCION) IN ('POST BACHILLERATO', 'SUPERIOR') THEN 'SUPERIOR'
                        WHEN UPPER(SSI.DESCRIPCION) IN ('MAESTRIA', 'POST GRADO') THEN 'POSTGRADO'
                        ELSE 'PRIMARIA' END AS INSTRUCCION_ACADEMICA
                    , SS.CODIGO_SUCURSAL AS CODIGO_SUCURSAL_SOCIO
                    , SF.DESCRIPCION AS SUCURSAL	
                    , SIE.INGRESOS_TOTAL
                    , SIE.GASTOS_TOTAL    
                    , COALESCE(SACT.TOTAL_ACTIVOS,0) AS TOTAL_ACTIVOS
                    , COALESCE(SACT.TOTAL_PASIVOS,0) AS TOTAL_PASIVOS 
                    , (COALESCE(SACT.TOTAL_ACTIVOS,0) -  COALESCE(SACT.TOTAL_PASIVOS,0))AS PATRIMONIO
                    , T5.TIEMPO_ANIOS_TRABAJADO
                    --, T6.TIPO_VIVIENDA
                    , CASE 
                        WHEN T6.TIPO_VIVIENDA = 'ARRENDADA' THEN 'ARRENDADA'
                        WHEN T6.TIPO_VIVIENDA = 'PRESTADA' THEN 'PRESTADA'
                        WHEN T6.TIPO_VIVIENDA = 'PROPIA HIPOTECADA' THEN 'HIPOTECADA'
                        WHEN T6.TIPO_VIVIENDA = 'PROPIA NO HIPOTECADO' THEN 'PROPIA'
                        ELSE 'FAMILIARES' END AS TIPO_VIVIENDA
                    , T6.TELEFONO_RESIDENCIA
                    , T6.PARROQUIA
                    , T7.SALDO_CREDITOS
                    , T8.ID_CONSULTA
                    , T8.score_deudor
                    , T8.no_operacion_vig
                    , COALESCE(T8.porc_usa_tc,0) AS porc_usa_tc
                    , COALESCE(T8.saldo_tc,0) AS saldo_tc
                    , T8.no_tc_activas
                    , T8.cuota_estimada
                    , T8.deuda_SFN    
                FROM PERSONAS SS
                INNER JOIN SIFV_SUCURSALES SF ON SF.CODIGO_SUCURSAL = SS.CODIGO_SUCURSAL
                LEFT JOIN SOCIOS_INSTRUCCIONES SSI ON SS.CODIGO_INSTRUCCION = SSI.CODIGO_INSTRUCCION
                LEFT JOIN (
                    SELECT CODIGO_SOCIO, SUM(INGRESOS) AS INGRESOS_TOTAL, SUM(GASTOS) AS GASTOS_TOTAL 
                    FROM (
                        SELECT CODIGO_SOCIO, CASE WHEN TIPO = 'I' THEN SUM(VALOR) END AS INGRESOS, CASE WHEN TIPO = 'E' THEN SUM(VALOR) END AS GASTOS 
                        FROM COOPCREA.SOCIOS_INGRESOS_EGRESOS_CRED	
                        WHERE CODIGO_SOCIO IN ( SELECT CODIGO_SOCIO FROM PERSONAS )
                        GROUP BY CODIGO_SOCIO, TIPO
                    )DAT GROUP BY CODIGO_SOCIO
                    
                ) SIE ON SS.CODIGO_SOCIO = SIE.CODIGO_SOCIO
                LEFT JOIN (
                    SELECT CODIGO_SOCIO, SUM(TOTAL_ACTIVOS) AS TOTAL_ACTIVOS, SUM(TOTAL_PASIVOS) AS TOTAL_PASIVOS FROM(
                        SELECT 
                            CODIGO_SOCIO, 
                            CASE WHEN TIPO = 'A' THEN TOTAL END AS TOTAL_ACTIVOS,
                            CASE WHEN TIPO = 'P' THEN TOTAL END AS TOTAL_PASIVOS
                        FROM(
                            SELECT CODIGO_SOCIO, TIPO, SUM(VALOR) TOTAL
                            FROM COOPCREA.SOCIOS_ACTIVOS_PASIVOS_CREDITO 	
                            WHERE CODIGO_SOCIO IN ( SELECT CODIGO_SOCIO FROM PERSONAS )
                            GROUP BY CODIGO_SOCIO, TIPO
                        ) T3 
                    )T4 GROUP BY CODIGO_SOCIO
                    
                ) SACT ON SS.CODIGO_SOCIO = SACT.CODIGO_SOCIO
                LEFT JOIN TRABAJO_PRINCIPAL T5 ON SS.CODIGO_SOCIO = T5.CODIGO_SOCIO
                LEFT JOIN DATOS_RESIDENCIA T6 ON SS.CODIGO_SOCIO = T6.CODIGO_SOCIO
                LEFT JOIN DATOS_SALDOS T7 ON SS.CODIGO_SOCIO = T7.CODIGO_SOCIO
                LEFT JOIN EQUIFAX T8 ON SS.CODIGO_SOCIO = T8.CODIGO_SOCIO
            )
            SELECT 
              CODIGO_SOCIO
            , IDENTIFICACION
            , CODIGO_ESTADO_CIVIL
            , ESTADO_CIVIL
            , FECHA_NACIMIENTO
            , SOCIO_EDAD
            , CODIGO_INSTRUCCION
            , INSTRUCCION_ACADEMICA
            , CODIGO_SUCURSAL_SOCIO
            , SUCURSAL
            , INGRESOS_TOTAL
            , GASTOS_TOTAL
            , TOTAL_ACTIVOS
            , TOTAL_PASIVOS
            , PATRIMONIO
            , TIEMPO_ANIOS_TRABAJADO
            , TIPO_VIVIENDA
            , TELEFONO_RESIDENCIA
            , PARROQUIA
            , NVL(SALDO_CREDITOS, 0.0) AS SALDO_CREDITOS
            , ID_CONSULTA
            , case when SCORE_DEUDOR is null then 0 else SCORE_DEUDOR end as SCORE_DEUDOR
            , COALESCE(to_number(NO_OPERACION_VIG),0) as NO_OPERACION_VIG
            , PORC_USA_TC
            , SALDO_TC
            , NO_TC_ACTIVAS 
            , COALESCE(CUOTA_ESTIMADA, 0) AS CUOTA_ESTIMADA
            , COALESCE(DEUDA_SFN,0) AS DEUDA_SFN
            FROM VALIDAR_DATOS;

         TYPE SocioInfoRecord IS RECORD
        (
             codigo_socio               COOPCREA.EQUI_CRED_RESUMEN_SOCIO.CODIGO_SOCIO%TYPE,
             cedula                     COOPCREA.EQUI_CRED_RESUMEN_SOCIO.IDENTIFICACION%TYPE,
             codigo_estado_civil        COOPCREA.EQUI_CRED_RESUMEN_SOCIO.CODIGO_ESTADO_CIVIL%TYPE,
             estado_civil               COOPCREA.EQUI_CRED_RESUMEN_SOCIO.ESTADO_CIVIL%TYPE,
             fecha_nacimiento           COOPCREA.EQUI_CRED_RESUMEN_SOCIO.FECHA_NACIMIENTO%TYPE,
             socio_edad                 COOPCREA.EQUI_CRED_RESUMEN_SOCIO.SOCIO_EDAD%TYPE,
             codigo_instruccion         COOPCREA.EQUI_CRED_RESUMEN_SOCIO.CODIGO_INSTRUCCION%TYPE,
             instruccion_academica      COOPCREA.EQUI_CRED_RESUMEN_SOCIO.INSTRUCCION_ACADEMICA%TYPE,
             codigo_sucursal_socio      COOPCREA.EQUI_CRED_RESUMEN_SOCIO.CODIGO_SUCURSAL_SOCIO%TYPE,
             sucursal                   COOPCREA.EQUI_CRED_RESUMEN_SOCIO.SUCURSAL%TYPE,
             ingresos_total             COOPCREA.EQUI_CRED_RESUMEN_SOCIO.INGRESOS_TOTAL%TYPE,
             gastos_total               COOPCREA.EQUI_CRED_RESUMEN_SOCIO.GASTOS_TOTAL%TYPE,
             total_activos              COOPCREA.EQUI_CRED_RESUMEN_SOCIO.TOTAL_ACTIVOS%TYPE,
             total_pasivos              COOPCREA.EQUI_CRED_RESUMEN_SOCIO.TOTAL_PASIVOS%TYPE,
             patrimonio                 COOPCREA.EQUI_CRED_RESUMEN_SOCIO.PATRIMONIO%TYPE,
             tiempo_anios_trabajado     COOPCREA.EQUI_CRED_RESUMEN_SOCIO.TIEMPO_ANIOS_TRABAJADO%TYPE,
             tipo_vivienda              COOPCREA.EQUI_CRED_RESUMEN_SOCIO.TIPO_VIVIENDA%TYPE,
             telefono_residencia        COOPCREA.EQUI_CRED_RESUMEN_SOCIO.TELEFONO_RESIDENCIA%TYPE,
             parroquia                  COOPCREA.EQUI_CRED_RESUMEN_SOCIO.PARROQUIA%TYPE,
             saldo_creditos             COOPCREA.EQUI_CRED_RESUMEN_SOCIO.SALDO_CREDITOS%TYPE,
             id_consulta                COOPCREA.EQUI_CRED_RESUMEN_SOCIO.IDCONSULTA%TYPE,
             score_deudor               COOPCREA.EQUI_CRED_RESUMEN_SOCIO.SCORE_DEUDOR%TYPE,
             no_operacion_vig           COOPCREA.EQUI_CRED_RESUMEN_SOCIO.NO_OPERACION_VIG%TYPE,
             porc_usa_tc                COOPCREA.EQUI_CRED_RESUMEN_SOCIO.PORC_USA_TC%TYPE,
             saldo_tc                   COOPCREA.EQUI_CRED_RESUMEN_SOCIO.SALDO_TC%TYPE,
             no_tc_activas              COOPCREA.EQUI_CRED_RESUMEN_SOCIO.NO_TC_ACTIVAS%TYPE,
             cuota_estimada             COOPCREA.EQUI_CRED_RESUMEN_SOCIO.CUOTA_ESTIMADA%TYPE,
             deuda_SFN                  COOPCREA.EQUI_CRED_RESUMEN_SOCIO.DEUDA_SFN%TYPE   
        );
        socio_record_1 SocioInfoRecord;
    BEGIN
        --Obtiene el numero de identificacion del socio
        select cons.numerodocumentodobleinfo INTO identificacion
        FROM COOPCREA.EQUI_CRED_IDENTIFICACION_CONSULTADA cons
        WHERE cons.idconsulta = p_idConsulta;
        
        --Obtiene el dato del codigo del socio y datos relevantes del score
        OPEN cursor_info_data(identificacion);
        LOOP
                FETCH cursor_info_data INTO socio_record_1;
                EXIT WHEN cursor_info_data%NOTFOUND;
                --DBMS_OUTPUT.PUT_LINE (socio_record_1.CODIGO_SOCIO);
                    
                        INSERT INTO COOPCREA.EQUI_CRED_RESUMEN_SOCIO(
                               FECHA_GENERA,
                               CODIGO_SOCIO,
                               IDENTIFICACION,
                               CODIGO_ESTADO_CIVIL,
                               ESTADO_CIVIL,
                               FECHA_NACIMIENTO,
                               SOCIO_EDAD,
                               CODIGO_INSTRUCCION,
                               INSTRUCCION_ACADEMICA,
                               CODIGO_SUCURSAL_SOCIO,
                               SUCURSAL,
                               INGRESOS_TOTAL,
                               GASTOS_TOTAL,
                               TOTAL_ACTIVOS,
                               TOTAL_PASIVOS,
                               PATRIMONIO,
                               TIEMPO_ANIOS_TRABAJADO,
                               TIPO_VIVIENDA,
                               TELEFONO_RESIDENCIA,
                               PARROQUIA,
                               SALDO_CREDITOS,
                               IDCONSULTA,
                               SCORE_DEUDOR,
                               NO_OPERACION_VIG,
                               PORC_USA_TC,
                               SALDO_TC,
                               NO_TC_ACTIVAS,
                               CUOTA_ESTIMADA,
                               DEUDA_SFN
                        ) VALUES(
                               SYSDATE,
                               socio_record_1.codigo_socio,
                               socio_record_1.cedula,
                               socio_record_1.codigo_estado_civil,
                               socio_record_1.estado_civil,
                               socio_record_1.fecha_nacimiento,
                               socio_record_1.socio_edad,
                               socio_record_1.codigo_instruccion,
                               socio_record_1.instruccion_academica,
                               socio_record_1.codigo_sucursal_socio,
                               socio_record_1.sucursal,
                               socio_record_1.ingresos_total,
                               socio_record_1.gastos_total,
                               socio_record_1.total_activos,
                               socio_record_1.total_pasivos,
                               socio_record_1.patrimonio,
                               socio_record_1.tiempo_anios_trabajado,
                               socio_record_1.tipo_vivienda,
                               socio_record_1.telefono_residencia,
                               socio_record_1.parroquia,
                               socio_record_1.saldo_creditos,
                               p_idConsulta,
                               socio_record_1.score_deudor,
                               socio_record_1.no_operacion_vig,
                               socio_record_1.porc_usa_tc,
                               socio_record_1.saldo_tc,
                               socio_record_1.no_tc_activas,
                               socio_record_1.cuota_estimada,
                               socio_record_1.deuda_SFN
                        );
        END LOOP;
        --Actualiza el estado de la consulta
        UPDATE COOPCREA.EQUI_CRED_CONSULTA SET Estado = '1' WHERE idConsulta = p_idConsulta;
        
        CLOSE cursor_info_data;
        
        
    EXCEPTION WHEN OTHERS THEN
          p_Error:='Error PK_EQUIFAX_CREDITO.P_PROCESAR_EQUI_CRED_RESUMEN_SOCIO: ' || SQLERRM;
    END P_PROCESAR_EQUI_CRED_RESUMEN_SOCIO;
    
  --=========================================================
  --=========================================================

  PROCEDURE P_DATOS_PRODUCTO_V2(Pn_CodigoEmpresa  in number,
                                Pn_CodigoProducto in number,
                                Pn_CodigoSocio    in number,
                                Pn_TipoCredito    in number,--1=NORMAL, 2=NOVADO
                                C_DATOS_PRODUCTO  out ref_cursor,
                                Pv_Error          out varchar2)
  IS


    Ln_ValorTotalCuotas    number:=0;
    ln_monto_max_poliza    number:=0;
    ln_codigo_plazo        number:=0;
    ln_monto_maximo        number:=0;
    ln_plazo_maximo        number:=0;
    Lv_extranjero          varchar2(1):=null;
    ln_codigo_soc_conyuge  number:=0;
    ln_total_debe_socio    number:=0;
    ln_total_debe_conyuge  number:=0;
    ln_total_debe_soc_cony number:=0;
    ln_estado_civil        number:=0;
    ln_num_creditos        number:=0;
    Ln_dias_mora           number:=0;
    ln_saldo_certificados  number:=0;
    ln_edad_socio          number:=0;
    lv_cumple_num_pagos    varchar2(1):='N';
    ln_existen_pagos       number:=0;
    ln_saldo_cesantia      number:=0;
    ln_es_empleado         number:=0;
    ln_deuda_vencida       number:=0;
    ln_carteracastigada    number:=0;
    ln_demandajudicial     number:=0;
    ln_es_socio_guayas     number:=0;
  BEGIN
  
    select monto_sugerido
    into ln_monto_maximo
    from (
        select monto_sugerido
        FROM ANALISIS.ML_RIESGO_SOCIO a
        WHERE a.codigo_socio = Pn_CodigoSocio
        and trunc(fecha_genera)-trunc(sysdate)<=15
        order by fecha_genera desc
    ) where rownum = 1;
    
    
    select plazo
    into ln_plazo_maximo
    FROM ANALISIS.ML_MONTO_PLAZO a
    WHERE ln_monto_maximo 
            between a.monto_min and a.monto_max;
  
    --siempre manda el cursor con datos iniciales
    OPEN C_DATOS_PRODUCTO FOR
    select monto_maximo, 100 monto_minimo, plazo_maximo,tasa_interes,capacidad_pago,
    nvl(capacidad_pago,0)-nvl(Ln_ValorTotalCuotas,0) capacidad_endeudamiento 
    from 
      (SELECT ln_monto_maximo monto_maximo,ln_plazo_maximo plazo_maximo,
             (select tasa from Conf_Interes_Colocaciones 
              where codigo_producto=a.Codigo_Producto 
              and codigo_empresa=a.Codigo_Empresa
              and trunc(sysdate) between trunc(fecha_vigencia_desde) and trunc(fecha_vigencia_hasta)) tasa_interes,
             (select nvl(sum(VALOR)*(30/100),0) from Socios_Ingresos_Egresos_Cred
              where codigo_socio=Pn_CodigoSocio
              and tipo='I'
              and codigo_empresa=1) capacidad_pago
      FROM Cred_Web_Param_Productos a
      where codigo_producto=Pn_CodigoProducto
      and codigo_empresa=Pn_CodigoEmpresa);    
    --    
    
    if Pn_TipoCredito = 1 or Pn_TipoCredito=2 then  --1=nueva 2=renovado
      select nvl(sum(capitalcal),0) 
      into ln_total_debe_socio 
      from Cred_Tabla_Amortiza_Variable a,Cred_Creditos b
      where a.Numero_Credito=b.Numero_Credito
      and a.Codigo_Empresa=b.Codigo_Empresa
      and estado_cred='L'
      and codigo_socio=Pn_CodigoSocio
      and codigo_producto=Pn_CodigoProducto
      and estadocal='P'
      and a.codigo_empresa=Pn_CodigoEmpresa;
    else
        ln_total_debe_socio:=0;
    end if;

    --obtiene el monto maximo de parametros para tipo de credito.
    /*select monto_final
    into ln_monto_maximo
    FROM Cred_Web_Param_Productos a
    where codigo_producto=Pn_CodigoProducto
    and codigo_empresa=Pn_CodigoEmpresa;*/
    
    
    
    --  
    --valida el historial crediticio
    select count(numero_credito) 
    into ln_num_creditos --Lv_cumple 
    from Cred_Creditos
    where codigo_socio=Pn_CodigoSocio
    and estado_cred in ('L','C')
    and codigo_producto <> 15
    and codigo_empresa=Pn_CodigoEmpresa;
    
    if ln_num_creditos>0 then
       --valida que por lo menos tenga pagadas 12 cuotas
       lv_cumple_num_pagos:='N';
       
       for cr in (select *
                  from Cred_Creditos
                  where codigo_socio=Pn_CodigoSocio
                  and estado_cred in ('L','C')
                  and codigo_producto <> 15
                  and codigo_empresa=Pn_CodigoEmpresa
       ) loop
            select COUNT(*)
            into ln_existen_pagos
            from cred_tabla_amortiza_variable 
            where numero_credito=cr.numero_credito
            and estadocal='C';                
            
            if ln_existen_pagos>=12 then
               lv_cumple_num_pagos:='S';   
            end if; 
       end loop;
    end if;
    lv_cumple_num_pagos:='S';
                                         
    /*if ln_num_creditos<=0 or lv_cumple_num_pagos='N' then
       ln_monto_maximo:=3000; --ANTES 2000
    end if;*/
    

    -- Validacion para extranjeros --2/09/2021 por MV.
    SELECT upper(CODIGO_IDENTIFICACION) 
    INTO Lv_extranjero 
    FROM SOCIOS 
    WHERE CODIGO_SOCIO = Pn_CodigoSocio;
        
    if Lv_extranjero LIKE '%P%' THEN
        IF nvl(ln_monto_max_poliza,0) = 0 THEN
            ln_monto_maximo:=0;
            pv_error:='Para solicitar un Credito SMART, debe disponer y seleccionar una Poliza.';

            return;
        END IF;
    END IF; 
    -- fin 2/09/2021
        

    --2/09/2021 valida que el monto de la sociedad conyugal no sea  mayor a 4000
    select codigo_estado_civil  
    into ln_estado_civil
    from socios 
    where codigo_socio=Pn_CodigoSocio;
    
    if nvl(ln_estado_civil,0) in (1, 5) then --1=casado 5=union libre 
        --obtiene el codigo del socio del conyuge
        begin 
            select s.codigo_socio 
            into ln_codigo_soc_conyuge
            from socios_datos_conyuges c, socios s 
            where c.codigo_socio=Pn_CodigoSocio
            and s.mcli_numero_id=c.codigo_numero_id;
        exception when others then
            ln_codigo_soc_conyuge:=0;
        end;

        --obtiene creditos smart del conyuge
        select nvl(sum(total_debe),0)
        into ln_total_debe_conyuge
        from (
            select 
            nvl((select sum(capitalcal) from cred_tabla_amortiza_variable where numero_credito=cc.numero_credito and estadocal='P'),0) total_debe
            from cred_creditos cc
            where codigo_socio=ln_codigo_soc_conyuge --socio conyuge
            and codigo_producto=Pn_CodigoProducto
            and estado_cred='L'
        ) tab;
    end if; --estado civil
    
    --  
    if Pn_TipoCredito=1 then --mod. 13/07/2022 el monto máximo valida solo para los creditos nuevos, porque para novación el sistema toma el monto maximo y resta el valor del credito novado para el nuevo cupo
      ln_total_debe_soc_cony:=ln_total_debe_socio; --+ln_total_debe_conyuge;  se comenta el 18/10/2021 en vista que Magaly indica que esta condición no debe tomarse en cuenta sino por socio de forma individual
      --ln_monto_maximo:=ln_monto_maximo-ln_total_debe_soc_cony;
    end if; 
    --quitar miguel
    /*
    if Pn_CodigoSocio=2901 then
      ln_monto_maximo:=5000; 
    end if;    
    */
    
    if ln_monto_maximo<=0 then 
       ln_monto_maximo:=0;
       --Pv_Error:='No existe cupo suficiente para realizar el credito smart..';
       --return; 
    end if;       
    
    --6/09/2021 para controlar que no tenga d?as de mora mayor 15 en cr?ditos smart. segun conversaci?n con Henry Morocho.
    for cred in (
        select *
        from cred_creditos 
        where codigo_socio=Pn_CodigoSocio
        and estado_cred in ('C','L')
        and codigo_producto in (select codigo_producto from Cred_Web_Param_Productos where estado='A' and codigo_empresa=1)
        and codigo_empresa=Pn_CodigoEmpresa
    ) loop
        select max(diasmoracal)
        into Ln_dias_mora 
        from cred_tabla_amortiza_variable
        where numero_credito=cred.numero_credito;
                          
        if nvl(Ln_dias_mora,0)>15 then 
          pv_error:='Mantiene un credito smart con mora mayor a 15 dias. ';
          return;
        end if;       
    end loop; 
    --fin 6/09/2021                    

    
    --validaci?n de que tenga saldos en certificados de aportaci?n. solicitado por correo el 23/09/2021 
    begin 
        select nvl(max(cuen_saldo_total),0)
        into ln_saldo_certificados 

        from capta_cuentas_socios
        where codigo_socio=Pn_CodigoSocio
        and codigo_producto=2 --certificados de aportacion
        and codigo_estado NOT IN (2);
        
        if ln_saldo_certificados<10 then 
           pv_error:='Estimado Socio su saldo en certificados de aportacion es menor a $10.. no puede continuar...';
           return;
        end if; 
    exception when others then
      pv_error:='Error tomar certificados de aportacion..' || sqlerrm;
      return;  
    end;
    
    
    --validaci?n de la edad del socio 
    select (months_between(sysdate,Mcli_Fecnaci)/12)
    into ln_edad_socio
    from socios
    where codigo_socio=Pn_CodigoSocio;
    
    if ln_edad_socio<18 then 
       pv_error:='Estimado socio Ud. no cumple con la edad para realizar este tipo de transaccion.';
       return;
    end if; 
    
    /*if ln_edad_socio>85 then --19/10/2022 antes estaba con 75 años Magaly indica que la condición es ahora solo sobre los 85 anios
     if ln_num_creditos>0 then 
         if ln_saldo_certificados >=100 then -- req. CONDICI?N CR?DITO SMART 21/09/2021
            ln_monto_maximo:=round(ln_saldo_certificados*(90/100),2);
         else
            Pv_Error:='Estimado socio Ud. no cumple con el valor de certificados minimo de $100';
            return;  
         end if;  
      else
         null;
         --miguel Pv_Error:='Estimado socio Ud. no cumple con historial para acceder al credito.. Edad: mayor a 70 anios';
         --return; 
      end if;
    end if;*/

  
    --fin validaci?n. 1/10/2021

    ---validación con el saldo del fondo de cesantia. mod. el 30/06/2022 segun req. Nro: AGREGAR CONDICIONES CRÉDITO SMART
    begin 
      select count(*)
      into ln_es_empleado 
      from nom_empleados
      where codigo_socio = Pn_CodigoSocio 
      and fecha_salida is null;   
    exception when others then
      ln_es_empleado:=0;
    end;
    
    if ln_es_empleado>0 then 
         begin 
            select nvl(max(cuen_saldo_total),0)
            into ln_saldo_cesantia 
            from capta_cuentas_socios
            where codigo_socio=Pn_CodigoSocio
            and codigo_producto=7 --Fondo de Cesantia
            and codigo_estado NOT IN (2);
            
            /*if ln_saldo_cesantia<=0 then 
               pv_error:='Estimado Socio Ud. no dispone de fondo de Cesantia.. no puede continuar...';
               return;
            end if; */
            
            /*ln_monto_maximo:=round(ln_saldo_cesantia*(90/100),2);
            if ln_monto_maximo>15000 then
               ln_monto_maximo:=15000; 
            end if;   */
                     
        exception when others then
          pv_error:='Error tomar fondo de cesantia..' || sqlerrm;
          return;  
        end;   
    end if;
    --nuevas validaciones---14 Ene 2023 ---ini
    ---Validar que no tenga cartera castigada o vencida según reporte de Equifax
    BEGIN
	    select vencido,carteracastigada,demandajudicial
	    into ln_deuda_vencida,ln_carteracastigada,ln_demandajudicial
	    FROM (
	        select soc.CODIGO_SOCIO,deuda.vencido,deuda.carteracastigada,deuda.demandajudicial
	        FROM EQUI_CRED_CONSULTA  cons
	        INNER JOIN EQUI_CRED_IDENTIFICACION_CONSULTADA ident
	        ON cons.IDCONSULTA = ident.IDCONSULTA
	        INNER JOIN SOCIOS soc
	        ON soc.mcli_numero_id = trim(ident.numerodocumentodobleinfo)
	        INNER JOIN EQUI_CRED_VALOR_DEUDA_TOTAL_4SEGMENTOS deuda
	        ON deuda.idconsulta = cons.IDCONSULTA
	        WHERE soc.CODIGO_SOCIO = Pn_CodigoSocio
	        ORDER BY cons.FECHACONSULTA DESC
	    )
	    WHERE rownum = 1;
	EXCEPTION WHEN OTHERS THEN
		ln_deuda_vencida:=0;
		ln_carteracastigada:=0;
		ln_demandajudicial:=0;
	END;
    
    if((ln_deuda_vencida + ln_carteracastigada + ln_demandajudicial)>0) then
        pv_error:='Estimado Socio Ud.';
        if (ln_deuda_vencida>0)then
            pv_error:= pv_error ||  ' mantiene deudas vencidas..';
        end if;
        if (ln_carteracastigada>0)then
            pv_error:= pv_error ||  ' registra cartera castigada..';
        end if;
        if (ln_demandajudicial>0)then
            pv_error:= pv_error ||  ' ha sido demandado por valores no cancelados..';
        end if;
        pv_error:=pv_error || 'no puede continuar...';
        return;
    end if;
    --nuevas validaciones---14 Ene 2023 ---fin
    
    --nueva validacion temporal---14 Ene 2023 ---ini
    --Socios de Guayaquil solo se les otorga 5000 de crédito smart
    Begin
        SELECT count(*)
        into ln_es_socio_guayas
        from socios soc
        INNER JOIN sifv_sucursales suc ON soc.CODIGO_SUCURSAL = suc.CODIGO_SUCURSAL 
        WHERE suc.CODIGO_SUCURSAL IN (28,29) AND soc.codigo_socio = Pn_CodigoSocio;
    exception when others then
      ln_es_socio_guayas:=0;
    end;
    
    if ln_es_socio_guayas>0 then -- solo se le otorga 5000
       ln_monto_maximo:=5000; 
    end if;
    
    --nueva validacion temporal---14 Ene 2023 ---fin
    
    --------------------------------------------------------------------------
                                   
    if Pn_TipoCredito = 1 or Pn_TipoCredito=2 then  --1=nueva 2=renovado
            OPEN C_DATOS_PRODUCTO FOR
            select monto_maximo, 500 monto_minimo, plazo_maximo,tasa_interes,capacidad_pago,
            nvl(capacidad_pago,0)-nvl(Ln_ValorTotalCuotas,0) capacidad_endeudamiento 
            from 
              (SELECT ln_monto_maximo monto_maximo,ln_plazo_maximo plazo_maximo,
                     (select tasa from Conf_Interes_Colocaciones 
                      where codigo_producto=a.Codigo_Producto 
                      and codigo_empresa=a.Codigo_Empresa
                      and trunc(sysdate) between trunc(fecha_vigencia_desde) and trunc(fecha_vigencia_hasta)) tasa_interes,
                     (select nvl(sum(VALOR)*(30/100),0) from Socios_Ingresos_Egresos_Cred
                      where codigo_socio=Pn_CodigoSocio
                      and tipo='I'
                      and codigo_empresa=1) capacidad_pago
              FROM Cred_Web_Param_Productos a
              where codigo_producto=Pn_CodigoProducto
              and codigo_empresa=Pn_CodigoEmpresa);
              
    end if;
    
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error general... ' || sqlerrm;    
  END P_DATOS_PRODUCTO_V2;

  --=========================================================
  --=========================================================

  PROCEDURE P_CONSULTA_DATOS_PLAZO ( Pn_MontoSolicitado in number,
                                       C_DATOS_PLAZO    out ref_cursor,
                                       Pv_Error          out varchar2)
  IS
  BEGIN
    if Pn_MontoSolicitado<=15000 then 
        OPEN C_DATOS_PLAZO FOR 
        select PLAZO from (  
            select PLAZO
            FROM ANALISIS.ML_MONTO_PLAZO
            where Pn_MontoSolicitado BETWEEN MONTO_MIN AND MONTO_MAX
       ) where rownum=1; 
    else
        --para que obligue a que se haga el credito con poliza
        OPEN C_DATOS_PLAZO FOR
        SELECT 0
        FROM DUAL;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error general... ' || sqlerrm; 
  END P_CONSULTA_DATOS_PLAZO;

  --=========================================================
  --=========================================================

  PROCEDURE P_CONSULTA_RANGOS_DATOS_MAXIMOS_CREDITO ( Pn_MontoSolicitado in number,
                                       C_DATOS_PLAZO    out ref_cursor,
                                       Pv_Error          out varchar2)
  IS
    Lv_MontoMin decimal:=0;
    Lv_MontoMax decimal:=0;
  BEGIN
    select min(monto_min),max(monto_max) 
    into Lv_MontoMin, Lv_MontoMax
    FROM ANALISIS.ML_MONTO_PLAZO;
    if Pn_MontoSolicitado >= Lv_MontoMin and Pn_MontoSolicitado<=Lv_MontoMax then 
        OPEN C_DATOS_PLAZO FOR 
        select CODIGO_MONTO,DESCRIPCION,MONTO_MIN MONTO_MINIMO,MONTO_MAX MONTO_MAXIMO,PLAZO PLAZO_MAXIMO
        from (  
            select CODIGO_MONTO,DESCRIPCION,MONTO_MIN,MONTO_MAX,PLAZO
            FROM ANALISIS.ML_MONTO_PLAZO
            where Pn_MontoSolicitado BETWEEN MONTO_MIN AND MONTO_MAX
       ) where rownum=1; 
    else
        --para que obligue a que se haga el credito con poliza
        OPEN C_DATOS_PLAZO FOR
        SELECT CODIGO_MONTO,DESCRIPCION,MONTO_MIN MONTO_MINIMO,MONTO_MAX MONTO_MAXIMO,PLAZO PLAZO_MAXIMO
        FROM ANALISIS.ML_MONTO_PLAZO
        where CODIGO_MONTO=-1;
        --para que obligue a que se haga el credito con poliza
        pv_error:='Fuera del rango: Mínimo('||Lv_MontoMin||') - Máximo('||Lv_MontoMax||') permitidos del Credito SMART';
        --return;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error general... ' || sqlerrm; 
  END P_CONSULTA_RANGOS_DATOS_MAXIMOS_CREDITO;


end PK_EQUIFAX_CREDITO;