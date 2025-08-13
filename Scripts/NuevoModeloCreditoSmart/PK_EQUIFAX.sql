CREATE OR REPLACE package COOPCREA.PK_EQUIFAX is

  -- Author  : PATRICIO VILLALTA
  -- Created : 11/1/2018 12:05:54
  -- Purpose : MODULO DE RIESGOS EQUIFAX

  -- Public type declarations
  TYPE ref_cursor IS REF CURSOR;

  PROCEDURE P_DATOS_PRODUCTO(Pn_CodigoEmpresa  in number,
                                Pn_CodigoProducto in number,
                                --Pn_CodigoSocio    in number,
                                C_DATOS_PRODUCTO  out ref_cursor,
                                Pv_Error          out varchar2);

  --================================================================
  --================================================================

  PROCEDURE P_CONSULTA_SOCIO (Pn_CodigoEmpresa    number,
                              Pv_identificacion   varchar2,
                              C_DATOS_PRINCIPAL   out ref_cursor,
                              C_DATOS_DIRECCION   out ref_cursor);

  --================================================================
  --================================================================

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
                                    Pn_idconsultaequifax               in number);

  --=====================================================================
  --=====================================================================

  --PROCEDURE P_DATOS_EQUIFAX_COOP (C_DATOS   out ref_cursor);
  PROCEDURE P_DATOS_EQUIFAX_COOP (C_DATOS           out ref_cursor,
                                  pn_codigo_clave   in number default 1);

  --=====================================================================
  --=====================================================================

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
                                  pv_error                       out varchar2);
  --=====================================================================
  --=====================================================================
    PROCEDURE P_EQUIFAX_DATOS_CREDITO (pn_codigo_producto   in number,
                                      pn_codigo_grupo       in number,
                                      pn_codigo_socio       in number,
                                      pn_numero_credito     in number,
                                      C_DATOS_TIP_CRED      out ref_cursor,
                                      C_DATOS_SOCIO         OUT ref_cursor,
                                      C_DATOS_GARANTE       OUT ref_cursor);

  --=====================================================================
  --=====================================================================
  PROCEDURE P_EQUIFAX_CONSULTA_SCORE(pn_codigo_socio      in number,
                                     pv_consulta_equi     out varchar2,
                                     pn_score_socio       out number,
                                     pn_score_conyuge     out number,                                    
                                     pv_error             out varchar2
                                    );            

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
                                      pv_resultado                   in varchar2 default 'OK'
                                      );  

  --=========================================================
  --=========================================================
  PROCEDURE P_CONSULTA_EQUIFAX_SCORE_NEW (Pn_CodigoEmpresa   in number,
                                          Pn_CodigoSocio     in number,
                                          C_DATOS_EQUIFAX    out ref_cursor,
                                          pv_error           out varchar2);            


end PK_EQUIFAX;