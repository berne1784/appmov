--------------------------------------
-- Creado por: Ing. Diego Lima
-- Fecha creacion: 23-DICIEMBRE-2022
-- Descripcion: Ejecución de Procedimientos, VALORES A PAGAR DE CREDITO
---------------------------------------


    /* Declaracion */

  --===================================================================
  --===================================================================                                
  PROCEDURE P_VALORES_CREDITO ( Pn_Numero_credito   IN NUMBER,
                                PN_INTERES          OUT NUMBER,
                                PN_MORA             OUT NUMBER,
                                PN_GESTION          OUT NUMBER,
                                PN_RUBROS           OUT NUMBER,
                                PN_NOTIFICACIONES   OUT NUMBER,
                                PN_JUDICIAL         OUT NUMBER
                              );

    /*Cuerpo proceso*/

  --===================================================================
  --===================================================================   
  
  PROCEDURE P_VALORES_CREDITO ( Pn_Numero_credito   IN NUMBER,
                                 PN_INTERES          OUT NUMBER,
                                 PN_MORA             OUT NUMBER,
                                 PN_GESTION          OUT NUMBER,
                                 PN_RUBROS           OUT NUMBER,
                                 PN_NOTIFICACIONES   OUT NUMBER,
                                 PN_JUDICIAL         OUT NUMBER
                               )
   IS
        LN_INTERES      NUMBER(10,2):=0;
        LN_MORA         NUMBER(10,2):=0;
        LN_GESTION      NUMBER(10,2):=0;
        LN_RUBROS       NUMBER(10,2):=0;
        LN_NOTIFIC      NUMBER(10,2):=0;
        LN_JUDICIAL     NUMBER(10,2):=0;
   BEGIN
     
        select 
            SUM(ROUND(NVL(INTERESCAL,0),2)) as interes,
            SUM(ROUND(NVL(MORACAL,0),2)) as mora,        
            SUM(ROUND(NVL(GESTION_COBRO,0),2)) as gestion,        
            SUM(ROUND( ROUND(CASE WHEN trunc(fecinical)>trunc(sysdate)  THEN 0 ELSE NVL(rubroscal,0) END,2))) as rubros
            INTO
            LN_INTERES, LN_MORA, LN_GESTION, LN_RUBROS
        from (
            select 
                T.NUMERO_CREDITO, CODIGO_EMPRESA, ORDENCAL, FECINICAL, FECFINCAL, SALDOCAL, CAPITALCAL, INTERESCAL, 
                INTERES_1,  DIASINTCAL, FECHAINTCAL, MORACAL, DIASMORACAL, FECHAMORACAL, 
                F_VALOR_SEGURO_DESGRAVAMEN(t.numero_credito,t.ordencal,t.rubroscal) RUBROSCAL, TOTALCAL, 
                ESTADOCAL, ESTADO,GESTION_COBRO
            from CRED_TABLA_AMORTIZA_VARIABLE T
            where numero_credito=Pn_Numero_credito
            and estadocal='P'
        ) tab;
   
        SELECT 
            ROUND(NVL(cr.COSTO_JUDICIAL,0),2),
            ROUND(NVL(cr.NOTIFICACIONES,0),2)
        INTO
            LN_JUDICIAL, LN_NOTIFIC
            FROM COOPCREA.CRED_CREDITOS cr
        where cr.numero_credito=Pn_Numero_credito;

        PN_INTERES:=LN_INTERES;
        PN_MORA:=LN_MORA;
        PN_GESTION:=LN_GESTION;
        PN_RUBROS:=LN_RUBROS;
        PN_NOTIFICACIONES:=LN_JUDICIAL;
        PN_JUDICIAL:=LN_NOTIFIC;
    
    END P_VALORES_CREDITO;














