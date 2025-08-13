using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosEquifax360.Models
{
    public static class Querys
    {
        public static string ESQUEMA = "DATACRED.";

        public static string SQL_CREDENCIALES_EQUIFAX360 = @"SELECT * FROM coopcrea.productos_credenciales WHERE descripcion = 'EQUIFAX360' AND ambiente = :AMBIENTE";

        public static string SQL_SEQ_CAB_CONSULTA = String.Format("SELECT {0}seq_cab_consulta.nextval SEQ_CABCONSULTA FROM dual", ESQUEMA);

        public static string SQL_SEQ_TRAMA_XML = String.Format("SELECT {0}seq_trama_xml.nextval SEQ_TRAMAXML FROM dual", ESQUEMA);

        public static string SQL_SEQ_TRAMA_XML_BACKUP = String.Format("SELECT nvl(max(txml_id_tramaxml),0) + 1 SEQ_TRAMAXML from {0}datamodel_cab_consulta_trama_xml", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DATAMODEL_CAB_CONSULTA = @"INSERT INTO " + ESQUEMA + "datamodel_cab_consulta ( ccon_id_consulta, ccon_codigo_equifax, ccon_tipodocumento, ccon_numero_identificacion, ccon_essocio, ccon_codigosocio, ccon_codigoempresa, ccon_codigoagencia, ccon_codigosucursal, ccon_codigousuario, ccon_nombremaquina, ccon_fechaconsulta, ccon_codigo_canal, ccon_codigo_producto ) VALUES ( :id_consulta, :codigo_equifax, :tipodocumento, :cedula, :essocio, :codigosocio, :codigoempresa, :codigoagencia, :codigosucursal, :codigousuario, :nombremaquina, sysdate, :codigo_canal, :codigo_producto )";

        public static string SQL_INSERT_EQUIFAX_DATAMODEL_TRAMAS_XML = @"INSERT INTO " + ESQUEMA + "datamodel_cab_consulta_trama_xml ( txml_id_consulta, txml_numero_identificacion, txml_metodo, txml_xmlrequest, txml_xmlresponse, txml_fecha_sistema, txml_numero_registro ) VALUES ( :id_consulta, :numero_id_consulta, :metodo, :xmlrequest, :xmlresponse, sysdate, :numero_registro )";

        public static string SQL_INSERT_EQUIFAX_HISTORICOSCORE = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_historicoscore (hist_id_tramaxml, hist_numero_identificacion, hist_retroactivo, hist_score, hist_gmin, hist_gmax, hist_ymin, hist_ymax, hist_rmin, hist_rmax, hist_numeroregistro) VALUES (:id_tramaxml, :numero_id_consulta, :retroactivo, :score, :gmin, :gmax, :ymin, :ymax, :rmin, :rmax, :numeroregistro)";

        public static string SQL_DELETE_EQUIFAX_HISTORICOSCORE = String.Format("DELETE FROM {0}datamodel_trama_xml_historicoscore a WHERE a.hist_id_tramaxml = :idtrama AND a.hist_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ANALISIS_SALDOS_POR_VENCER = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_analisis_saldos_por_vencer ( aspv_id_tramaxml, aspv_numero_identificacion, aspv_periodooperacion, aspv_cantidadoperaciones, aspv_saldosporvencer, aspv_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :periodooperacion, :cantidadoperaciones, :saldosporvencer, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ANALISIS_SALDOS_POR_VENCER = String.Format("DELETE FROM {0}datamodel_trama_xml_analisis_saldos_por_vencer a WHERE a.aspv_id_tramaxml = :idtrama AND a.aspv_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_RESUMEN_PRESTO_MOROSIDAD = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_resumen_presto_morosidad ( rpmo_id_tramaxml, rpmo_numero_identificacion, rpmo_morosidades, rpmo_prestos, rpmo_montototalmorosidades, rpmo_totalnumerooperaciones, rpmo_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :morosidades, :prestos, :montototalmorosidades, :totalnumerooperaciones, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_RESUMEN_PRESTO_MOROSIDAD = String.Format("DELETE FROM {0}datamodel_trama_xml_resumen_presto_morosidad a WHERE a.rpmo_id_tramaxml = :idtrama AND a.rpmo_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_HISTORICO_ACREEDOR = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_historico_acreedor ( hacr_id_tramaxml, hacr_numero_identificacion, hacr_retroactivo, hacr_acredores, hacr_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :retroactivo, :acredores, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_HISTORICO_ACREEDOR = String.Format("DELETE FROM {0}datamodel_trama_xml_historico_acreedor a WHERE a.hacr_id_tramaxml = :idtrama AND a.hacr_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_HISTORICO_CUOTA_ESTIMADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_historico_cuota_estimada ( hces_id_tramaxml, hces_numero_identificacion, hces_orden, hces_retroactivo, hces_cuotamensual, hces_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :orden, :retroactivo, :cuotamensual, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_HISTORICO_CUOTA_ESTIMADA = String.Format("DELETE FROM {0}datamodel_trama_xml_historico_cuota_estimada a WHERE a.hces_id_tramaxml = :idtrama AND a.hces_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ENDEUDAMIENTO_COMERCIAL = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_endeudamiento_comercial ( ecom_id_tramaxml, ecom_numero_identificacion, ecom_retroactivo, ecom_saldototal, ecom_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :retroactivo, :saldototal, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ENDEUDAMIENTO_COMERCIAL = String.Format("DELETE FROM {0}datamodel_trama_xml_endeudamiento_comercial a WHERE a.ecom_id_tramaxml = :idtrama AND a.ecom_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ENDEUDAMIENTO_FINANCIERO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_endeudamiento_financiero ( efin_id_tramaxml, efin_numero_identificacion, efin_retroactivo, efin_saldototal, efin_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :retroactivo, :saldototal, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ENDEUDAMIENTO_FINANCIERO = String.Format("DELETE FROM {0}datamodel_trama_xml_endeudamiento_financiero a WHERE a.efin_id_tramaxml = :idtrama AND a.efin_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_VENCIDO_COMERCIAL = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_vencido_comercial ( vcom_id_tramaxml, vcom_numero_identificacion, vcom_retroactivo, vcom_saldovencido, vcom_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :retroactivo, :saldovencido, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_VENCIDO_COMERCIAL = String.Format("DELETE FROM {0}datamodel_trama_xml_vencido_comercial a WHERE a.vcom_id_tramaxml = :idtrama AND a.vcom_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_VENCIDO_FINANCIERO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_vencido_financiero ( vfin_id_tramaxml, vfin_numero_identificacion, vfin_retroactivo, vfin_saldovencido, vfin_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :retroactivo, :saldovencido, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_VENCIDO_FINANCIERO = String.Format("DELETE FROM {0}datamodel_trama_xml_vencido_financiero a WHERE a.vfin_id_tramaxml = :idtrama AND a.vfin_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_INFORMACION_SRI = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_informacion_sri ( isri_id_tramaxml, isri_numero_identificacion, isri_nombre, isri_actividad, isri_ruc, isri_direccion, isri_estadocontribuyente, isri_clasecontribuyente, isri_codigociiu, isri_fechainicioactividades, isri_fechasuspensiondefinitiva, isri_numeroestablecimiento, isri_obligado, isri_nombrefantasiacomercial, isri_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :nombre, :actividad, :ruc, :direccion, :estadocontribuyente, :clasecontribuyente, :codigociiu, :fechainicioactividades, :fechasuspensiondefinitiva, :numeroestablecimiento, :obligado, :nombrefantasiacomercial, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_INFORMACION_SRI = String.Format("DELETE FROM {0}datamodel_trama_xml_informacion_sri a WHERE a.isri_id_tramaxml = :idtrama AND a.isri_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DATOS_RESUMEN_INFORME = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_datos_resumen_informe ( drin_id_tramaxml, drin_numero_identificacion, drin_montototalopeimpagos, drin_numtotalopeimpagos, drin_tipo, drin_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :montototalopeimpagos, :numtotalopeimpagos, :tipo, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DATOS_RESUMEN_INFORME = String.Format("DELETE FROM {0}datamodel_trama_xml_datos_resumen_informe a WHERE a.drin_id_tramaxml = :idtrama AND a.drin_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_INDENTIFICACION_CONSULTADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_identificacion_consultada ( icon_id_tramaxml, icon_numero_identificacion, icon_nombresujeto, icon_tipodocumentodobleinfo, icon_numero_identificaciondobleinfo, icon_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :nombresujeto, :tipodocumentodobleinfo, :numero_id_consultadobleinfo, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_INDENTIFICACION_CONSULTADA = String.Format("DELETE FROM {0}datamodel_trama_xml_identificacion_consultada a WHERE a.icon_id_tramaxml = :idtrama AND a.icon_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_PERSONA_INHABILITADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_persona_inhabilitada ( pinh_id_tramaxml, pinh_numero_identificacion, pinh_numerodocumentoinv, pinh_nombresujetoinv, pinh_fechainhabilitacion, pinh_tiempoinhabilitacion, pinh_accion, pinh_motivoinv, pinh_codigoinhabilitado, pinh_numeroprotestos, pinh_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :numerodocumentoinv, :nombresujetoinv, :fechainhabilitacion, :tiempoinhabilitacion, :accion, :motivoinv, :codigoinhabilitado, :numeroprotestos, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_PERSONA_INHABILITADA = String.Format("DELETE FROM {0}datamodel_trama_xml_persona_inhabilitada a WHERE a.pinh_id_tramaxml = :idtrama AND a.pinh_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DEUDA_REPORTADA_RFR = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_deuda_reportada_rfr ( drep_id_tramaxml, drep_numero_identificacion, drep_fechacorte, drep_institucion, drep_tipodeudor, drep_codtipocreditoinv, drep_tipocredito, drep_calificacion, drep_porvencer, drep_nodevengaint, drep_vencido, drep_demandajudicial, drep_carteracastigada, drep_total, drep_diasvencido, drep_mayorplazovencidoinv, drep_saldototalinv, drep_codtipodeudorinv, drep_numerodocumentoinv, drep_nombresujetoinv, drep_codigoinstitucioninv, drep_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :institucion, :tipodeudor, :codtipocreditoinv, :tipocredito, :calificacion, :porvencer, :nodevengaint, :vencido, :demandajudicial, :carteracastigada, :total, :diasvencido, :mayorplazovencidoinv, :saldototalinv, :codtipodeudorinv, :numerodocumentoinv, :nombresujetoinv, :codigoinstitucioninv, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DEUDA_REPORTADA_RFR = String.Format("DELETE FROM {0}datamodel_trama_xml_deuda_reportada_rfr a WHERE a.drep_id_tramaxml = :idtrama AND a.drep_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_HISTORIAL_CREDITICIO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_historial_crediticio ( hcre_id_tramaxml, hcre_numero_identificacion, hcre_titulo, hcre_primerafecha, hcre_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :titulo, :primerafecha, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_HISTORIAL_CREDITICIO = String.Format("DELETE FROM {0}datamodel_trama_xml_historial_crediticio a WHERE a.hcre_id_tramaxml = :idtrama AND a.hcre_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_PERFIL_RIESGO_20051 = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_perfil_riesgo_20051 ( prie_id_tramaxml, prie_numero_identificacion, prie_indicador, prie_valor, prie_fecha, prie_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :indicador, :valor, :fecha, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_PERFIL_RIESGO_20051 = String.Format("DELETE FROM {0}datamodel_trama_xml_perfil_riesgo_20051 a WHERE a.prie_id_tramaxml = :idtrama AND a.prie_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_PER_RIESGO_DIRECTO_6MESES = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_per_riesgo_directo_6meses ( prdi_id_tramaxml, prdi_numero_identificacion, prdi_indicador, prdi_valor, prdi_fecha, prdi_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :indicador, :valor, :fecha, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_PER_RIESGO_DIRECTO_6MESES = String.Format("DELETE FROM {0}datamodel_trama_xml_per_riesgo_directo_6meses a WHERE a.prdi_id_tramaxml = :idtrama AND a.prdi_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ENTIDAD_CONSULTA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_entidad_consulta ( econ_id_tramaxml, econ_numero_identificacion, econ_nombrecliente, econ_mes1, econ_mes2, econ_mes3, econ_mes4, econ_mes5, econ_mes6, econ_mes7, econ_mes8, econ_mes9, econ_mes10, econ_mes11, econ_mes12, econ_resultadainv, econ_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :nombrecliente, :mes1, :mes2, :mes3, :mes4, :mes5, :mes6, :mes7, :mes8, :mes9, :mes10, :mes11, :mes12, :resultadainv, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ENTIDAD_CONSULTA = String.Format("DELETE FROM {0}datamodel_trama_xml_entidad_consulta a WHERE a.econ_id_tramaxml = :idtrama AND a.econ_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ENDEUDAMIENTO_EDUCATIVO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_det_endeudamiento_educativo ( deed_id_tramaxml, deed_numero_identificacion, deed_fechacorte, deed_fechacorteparam, deed_codigoinstitucionparam, deed_institucion, deed_tipocreditoparam, deed_tipocredito, deed_saldodeuda, deed_demandajudicial, deed_carteracastigada, deed_titular, deed_garante, deed_codeudor, deed_tarjetacredito, deed_acuerdoconcordatorio, deed_detalle, deed_resaltadainv, deed_opcion, deed_opcionparam, deed_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :fechacorteparam, :codigoinstitucionparam, :institucion, :tipocreditoparam, :tipocredito, :saldodeuda, :demandajudicial, :carteracastigada, :titular, :garante, :codeudor, :tarjetacredito, :acuerdoconcordatorio, :detalle, :resaltadainv, :opcion, :opcionparam, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ENDEUDAMIENTO_EDUCATIVO = String.Format("DELETE FROM {0}datamodel_trama_xml_det_endeudamiento_educativo a WHERE a.deed_id_tramaxml = :idtrama AND a.deed_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_COMP_ESTRUCTURA_VENCIMIENTO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_comp_estructura_vencimiento ( ceve_id_tramaxml, ceve_numero_identificacion, ceve_fechacorte, ceve_institucion, ceve_porvencer, ceve_vencido, ceve_nodevengaint, ceve_saldodeuda, ceve_demandajudicial, ceve_carteracastigada, ceve_codigoinstitucionparam, ceve_acuerdoconcordatorio, ceve_institucionparam, ceve_opcion, ceve_opcionparam, ceve_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :institucion, :porvencer, :vencido, :nodevengaint, :saldodeuda, :demandajudicial, :carteracastigada, :codigoinstitucionparam, :acuerdoconcordatorio, :institucionparam, :opcion, :opcionparam, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_COMP_ESTRUCTURA_VENCIMIENTO = String.Format("DELETE FROM {0}datamodel_trama_xml_comp_estructura_vencimiento a WHERE a.ceve_id_tramaxml = :idtrama AND a.ceve_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_RECURSIVO_DEUDA_HISTORICA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_recursivo_deuda_historica ( rdhi_id_tramaxml, rdhi_numero_identificacion, rdhi_fechacorte, rdhi_fechacorteparam, rdhi_porvencer, rdhi_nodevengaint, rdhi_vencido0a1, rdhi_vencido1a2, rdhi_vencido2a3, rdhi_vencido3a6, rdhi_vencido6a9, rdhi_vencido9a12, rdhi_vencido12a24, rdhi_vencido24, rdhi_vencido36, rdhi_demandajudicial, rdhi_carteracastigada, rdhi_saldodeuda, rdhi_tipodeudaparam, rdhi_opcion, rdhi_opcionparam, rdhi_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :fechacorteparam, :porvencer, :nodevengaint, :vencido0a1, :vencido1a2, :vencido2a3, :vencido3a6, :vencido6a9, :vencido9a12, :vencido12a24, :vencido24, :vencido36, :demandajudicial, :carteracastigada, :saldodeuda, :tipodeudaparam, :opcion, :opcionparam, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_RECURSIVO_DEUDA_HISTORICA = String.Format("DELETE FROM {0}datamodel_trama_xml_recursivo_deuda_historica a WHERE a.rdhi_id_tramaxml = :idtrama AND a.rdhi_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_CREDITO_EDUCATIVO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_credito_educativo ( cedu_id_tramaxml, cedu_numero_identificacion, cedu_codigoinstitucioninv, cedu_institucion, cedu_estadooprecion, cedu_tipocredito, cedu_valoroperacion, cedu_titular, cedu_codeudor, cedu_garante, cedu_fechaconcesion, cedu_fechavencimiento, cedu_codestadoopinv, cedu_codtipocreditoinv, cedu_codtipodeudorinv, cedu_codcalificacioninv, cedu_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :codigoinstitucioninv, :institucion, :estadooprecion, :tipocredito, :valoroperacion, :titular, :codeudor, :garante, :fechaconcesion, :fechavencimiento, :codestadoopinv, :codtipocreditoinv, :codtipodeudorinv, :codcalificacioninv, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_CREDITO_EDUCATIVO = String.Format("DELETE FROM {0}datamodel_trama_xml_credito_educativo a WHERE a.cedu_id_tramaxml = :idtrama AND a.cedu_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_TARJETA_CREDITO_ANULADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_tarjeta_credito_anulada ( tcan_id_tramaxml, tcan_numero_identificacion, tcan_institucion, tcan_fechacorte, tcan_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fechacorte, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_TARJETA_CREDITO_ANULADA = String.Format("DELETE FROM {0}datamodel_trama_xml_tarjeta_credito_anulada a WHERE a.tcan_id_tramaxml = :idtrama AND a.tcan_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ULTIMA_OPERACION_CANCELADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_ultima_operacion_cancelada ( uoca_id_tramaxml, uoca_numero_identificacion, uoca_codigoinstitucioninv, uoca_institucion, uoca_numerooperaciones, uoca_valororiginal, uoca_codformacancelacioninv, uoca_formacancelacion, uoca_fechacancelacion, uoca_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :codigoinstitucioninv, :institucion, :numerooperaciones, :valororiginal, :codformacancelacioninv, :formacancelacion, :fechacancelacion, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ULTIMA_OPERACION_CANCELADA = String.Format("DELETE FROM {0}datamodel_trama_xml_ultima_operacion_cancelada a WHERE a.uoca_id_tramaxml = :idtrama AND a.uoca_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_GARANTIA_PERSONAL_CODEUDOR = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_garantia_personal_codeudor ( gpco_id_tramaxml, gpco_numero_identificacion, gpco_tipodeudor, gpco_nombretitular, gpco_identificaciontitular, gpco_numerooperacion, gpco_institucion, gpco_deudatotal, gpco_codigoinstitucionparam, gpco_operacionparam, gpco_codigotipodeudorparam, gpco_tipodocumentotitularparam, gpco_numerodocumentotitularparam, gpco_fechacorteparam, gpco_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :tipodeudor, :nombretitular, :identificaciontitular, :numerooperacion, :institucion, :deudatotal, :codigoinstitucionparam, :operacionparam, :codigotipodeudorparam, :tipodocumentotitularparam, :numerodocumentotitularparam, :fechacorteparam, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_GARANTIA_PERSONAL_CODEUDOR = String.Format("DELETE FROM {0}datamodel_trama_xml_garantia_personal_codeudor a WHERE a.gpco_id_tramaxml = :idtrama AND a.gpco_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_VINCULACION_INST_FINANCIERA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_vinculacion_inst_financiera ( vifi_id_tramaxml, vifi_numero_identificacion, vifi_codigoinstitucioninv, vifi_institucion, vifi_vinculacion, vifi_causal, vifi_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :codigoinstitucioninv, :institucion, :vinculacion, :causal, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_VINCULACION_INST_FINANCIERA = String.Format("DELETE FROM {0}datamodel_trama_xml_vinculacion_inst_financiera a WHERE a.vifi_id_tramaxml = :idtrama AND a.vifi_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ANALISIS_DETALLE_VENCIDO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_analisis_detalle_vencido ( adve_id_tramaxml, adve_numero_identificacion, adve_fechacorte, adve_codigoinstitucioninv, adve_institucion, adve_vencido0a1, adve_vencido1a2, adve_vencido2a3, adve_vencido3a6, adve_vencido6a9, adve_vencido9a12, adve_vencido12a24, adve_vencido24a36, adve_vencido36, adve_demandajudicial, adve_carteracastigada, adve_nodevengainteresesinv, adve_totalvencidoinv, adve_acuerdoconcordato, adve_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :codigoinstitucioninv, :institucion, :vencido0a1, :vencido1a2, :vencido2a3, :vencido3a6, :vencido6a9, :vencido9a12, :vencido12a24, :vencido24a36, :vencido36, :demandajudicial, :carteracastigada, :nodevengainteresesinv, :totalvencidoinv, :acuerdoconcordato, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ANALISIS_DETALLE_VENCIDO = String.Format("DELETE FROM {0}datamodel_trama_xml_analisis_detalle_vencido a WHERE a.adve_id_tramaxml = :idtrama AND a.adve_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_SALDOS_POR_VENCER_SIS_FIN = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_saldo_por_vencer_sis_fin ( svsf_id_tramaxml, svsf_numero_identificacion, svsf_fechacorte, svsf_institucion, svsf_codigoinstitucioninv, svsf_totalporvencer, svsf_porvencer0a1, svsf_porvencer1a3, svsf_porvencer3a6, svsf_porvencer6a12, svsf_porvencer12, svsf_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :institucion, :codigoinstitucioninv, :totalporvencer, :porvencer0a1, :porvencer1a3, :porvencer3a6, :porvencer6a12, :porvencer12, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_SALDOS_POR_VENCER_SIS_FIN = String.Format("DELETE FROM {0}datamodel_trama_xml_saldo_por_vencer_sis_fin a WHERE a.svsf_id_tramaxml = :idtrama AND a.svsf_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_CONTRIBUYENTE_ESPECIAL = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_contribuyente_especial ( cesp_id_tramaxml, cesp_numero_identificacion, cesp_nombresujeto, cesp_provincia, cesp_fechanotificacion, cesp_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :nombresujeto, :provincia, :fechanotificacion, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_CONTRIBUYENTE_ESPECIAL = String.Format("DELETE FROM {0}datamodel_trama_xml_contribuyente_especial a WHERE a.cesp_id_tramaxml = :idtrama AND a.cesp_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_GRAFICO_EVOLUCION_DEUDA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_grafico_evolucion_deuda ( gede_id_tramaxml, gede_numero_identificacion, gede_fechacorte, gede_total, gede_vencidos, gede_opcion, gede_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :total, :vencidos, :opcion, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_GRAFICO_EVOLUCION_DEUDA = String.Format("DELETE FROM {0}datamodel_trama_xml_grafico_evolucion_deuda a WHERE a.gede_id_tramaxml = :idtrama AND a.gede_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_INFO_OPERACION_CANCELADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_info_operacion_cancelada ( ioca_id_tramaxml, ioca_numero_identificacion, ioca_fechacorte, ioca_institucion, ioca_numerooperacion, ioca_fechacancelacion, ioca_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :institucion, :numerooperacion, :fechacancelacion, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_INFO_OPERACION_CANCELADA = String.Format("DELETE FROM {0}datamodel_trama_xml_info_operacion_cancelada a WHERE a.ioca_id_tramaxml = :idtrama AND a.ioca_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_INFO_TARJETA_CANCELADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_info_tarjeta_cancelada ( itca_id_tramaxml, itca_numero_identificacion, itca_fechacorte, itca_institucion, itca_numerotarjeta, itca_fechacancelacion, itca_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :institucion, :numerotarjeta, :fechacancelacion, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_INFO_TARJETA_CANCELADA = String.Format("DELETE FROM {0}datamodel_trama_xml_info_tarjeta_cancelada a WHERE a.itca_id_tramaxml = :idtrama AND a.itca_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_SUJETO_AL_DIA_INFOCOM = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_sujeto_al_dia_infocom ( sadi_id_tramaxml, sadi_numero_identificacion, sadi_institucion, sadi_fechacorte, sadi_mensaje, sadi_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fechacorte, :mensaje, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_SUJETO_AL_DIA_INFOCOM = String.Format("DELETE FROM {0}datamodel_trama_xml_sujeto_al_dia_infocom a WHERE a.sadi_id_tramaxml = :idtrama AND a.sadi_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_MSJTIENEOPENIFISLIQUIDADA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_msjtieneopenifisliquidada ( ifil_id_tramaxml, ifil_numero_identificacion, ifil_column1, ifil_numeroregistro ) VALUES ( codigoconsulta, numero_id_consulta, column1, numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_MSJTIENEOPENIFISLIQUIDADA = String.Format("DELETE FROM {0}datamodel_trama_xml_msjtieneopenifisliquidada a WHERE a.ifil_id_tramaxml = :idtrama AND a.ifil_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_SCORE_V4_V10 = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_score_v4_v10 ( s410_id_tramaxml, s410_numero_identificacion, s410_score, s410_totalacum, s410_tasademalosacum, s410_scoremin, s410_scoremax, s410_fechainicial, s410_fechafinal, s410_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :score, :totalacum, :tasademalosacum, :scoremin, :scoremax, :fechainicial, :fechafinal, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_SCORE_V4_V10 = String.Format("DELETE FROM {0}datamodel_trama_xml_score_v4_v10 a WHERE a.s410_id_tramaxml = :idtrama AND a.s410_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_RECLAMO_SUJETO = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_reclamo_sujeto ( rsuj_id_tramaxml, rsuj_numero_identificacion, rsuj_column1, rsuj_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :column1, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_RECLAMO_SUJETO = String.Format("DELETE FROM {0}datamodel_trama_xml_reclamo_sujeto a WHERE a.rsuj_id_tramaxml = :idtrama AND a.rsuj_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DEUDA_REPORTADA_INFOCOM = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_deuda_reportada_infocom ( drin_id_tramaxml, drin_numero_identificacion, drin_institucion, drin_fechacorte, drin_tipodeudor, drin_total, drin_porvencer, drin_nodevengaintinv, drin_vencido, drin_demandajudicial, drin_carteracastigada, drin_diasvencido, drin_codigoinstitucioninv, drin_codtipodeudorinv, drin_numero_identificacioninv, drin_nombresujetoinv, drin_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fechacorte, :tipodeudor, :total, :porvencer, :nodevengaintinv, :vencido, :demandajudicial, :carteracastigada, :diasvencido, :codigoinstitucioninv, :codtipodeudorinv, :numero_id_consultainv, :nombresujetoinv, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DEUDA_REPORTADA_INFOCOM = String.Format("DELETE FROM {0}datamodel_trama_xml_deuda_reportada_infocom a WHERE a.drin_id_tramaxml = :idtrama AND a.drin_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DEUDA_REFINANCIADA_INFOCOM = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_deuda_refinanciada_infocom ( refi_id_tramaxml, refi_numero_identificacion, refi_institucion, refi_fecha, refi_observacion, refi_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fecha, :observacion, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DEUDA_REFINANCIADA_INFOCOM = String.Format("DELETE FROM {0}datamodel_trama_xml_deuda_refinanciada_infocom a WHERE a.refi_id_tramaxml = :idtrama AND a.refi_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DEUDA_SEGURIDAD_SOCIAL = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_deuda_seguridad_social ( dsso_id_tramaxml, dsso_numero_identificacion, dsso_institucion, dsso_fechacorte, dsso_tipodeudor, dsso_tipocredito, dsso_cupomontooriginal, dsso_fechaapertura, dsso_fechavencimiento, dsso_causalvinculacion, dsso_calificacion, dsso_calificacionhomologada, dsso_totalvencer, dsso_nodevengaint, dsso_totalvencido, dsso_demandajudicial, dsso_carteracastigada, dsso_saldodeuda, dsso_acuerdoconcordato, dsso_cuotamensual, dsso_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fechacorte, :tipodeudor, :tipocredito, :cupomontooriginal, :fechaapertura, :fechavencimiento, :causalvinculacion, :calificacion, :calificacionhomologada, :totalvencer, :nodevengaint, :totalvencido, :demandajudicial, :carteracastigada, :saldodeuda, :acuerdoconcordato, :cuotamensual, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DEUDA_SEGURIDAD_SOCIAL = String.Format("DELETE FROM {0}datamodel_trama_xml_deuda_seguridad_social a WHERE a.dsso_id_tramaxml = :idtrama AND a.dsso_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_INFORMACION_SBS_BIESS = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_informacion_sbs_biess ( isbi_id_tramaxml, isbi_numero_identificacion, isbi_nrooperacion, isbi_acreedor, isbi_fechacorte, isbi_tipodeudor, isbi_tipocredito, isbi_saldodeuda, isbi_valorporvencer, isbi_valorvencido, isbi_cuotavigente, isbi_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :nrooperacion, :acreedor, :fechacorte, :tipodeudor, :tipocredito, :saldodeuda, :valorporvencer, :valorvencido, :cuotavigente, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_INFORMACION_SBS_BIESS = String.Format("DELETE FROM {0}datamodel_trama_xml_informacion_sbs_biess a WHERE a.isbi_id_tramaxml = :idtrama AND a.isbi_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_INFORMACION_BIESS_HISTORIA = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_informacion_biess_historia ( ibhi_id_tramaxml, ibhi_numero_identificacion, ibhi_tipodeudaparam, ibhi_mesesatrasparam, ibhi_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :tipodeudaparam, :mesesatrasparam, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_INFORMACION_BIESS_HISTORIA = String.Format("DELETE FROM {0}datamodel_trama_xml_informacion_biess_historia a WHERE a.ibhi_id_tramaxml = :idtrama AND a.ibhi_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DEUDA_TOTAL_TRES_SEGMENTOS = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_deuda_total_tres_segmentos ( dtse_id_tramaxml, dtse_numero_identificacion, dtse_titulo, dtse_titulowsinv, dtse_porvencer, dtse_nodevengaint, dtse_vencido, dtse_total, dtse_demandajudicial, dtse_carteracastigada, dtse_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :titulo, :titulowsinv, :porvencer, :nodevengaint, :vencido, :total, :demandajudicial, :carteracastigada, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DEUDA_TOTAL_TRES_SEGMENTOS = String.Format("DELETE FROM {0}datamodel_trama_xml_deuda_total_tres_segmentos a WHERE a.dtse_id_tramaxml = :idtrama AND a.dtse_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_CUOTA_ESTIMADA_MENSUAL_WEB = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_cuota_estimada_mensual_web ( cweb_id_tramaxml, cweb_numero_identificacion, cweb_pago, cweb_numerocreditoscomercial, cweb_totalvencido, cweb_totaldemanda, cweb_totalcartera, cweb_numerocreditosiece, cweb_numerooperacionesexcluidas, cweb_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :pago, :numerocreditoscomercial, :totalvencido, :totaldemanda, :totalcartera, :numerocreditosiece, :numerooperacionesexcluidas, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_CUOTA_ESTIMADA_MENSUAL_WEB = String.Format("DELETE FROM {0}datamodel_trama_xml_cuota_estimada_mensual_web a WHERE a.cweb_id_tramaxml = :idtrama AND a.cweb_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_GAR_PERSONALES_NO_VIGENTES = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_gar_personales_no_vigentes ( gpng_id_tramaxml, gpng_numero_identificacion, gpng_tipodeudor, gpng_fechaconcesion, gpng_fechaeliminacin, gpng_numerodocumento, gpng_nombresujeto, gpng_institucion, gpng_numerooperacion, gpng_valoroperacion, gpng_fechacancelacin, gpng_fechacorteinv, gpng_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :tipodeudor, :fechaconcesion, :fechaeliminacin, :numerodocumento, :nombresujeto, :institucion, :numerooperacion, :valoroperacion, :fechacancelacin, :fechacorteinv, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_GAR_PERSONALES_NO_VIGENTES = String.Format("DELETE FROM {0}datamodel_trama_xml_gar_personales_no_vigentes a WHERE a.gpng_id_tramaxml = :idtrama AND a.gpng_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_INDICADOR_COVID = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_indicador_covid ( icov_id_tramaxml, icov_numero_identificacion, icov_fecha, icov_escenario1, icov_incomepredictor, icov_cuotafinanciera, icov_indicadorcovid, icov_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fecha, :escenario1, :incomepredictor, :cuotafinanciera, :indicadorcovid, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_INDICADOR_COVID = String.Format("DELETE FROM {0}datamodel_trama_xml_indicador_covid a WHERE a.icov_id_tramaxml = :idtrama AND a.icov_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DETALLA_DEUDA_REPORTADA_RFR = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_detalle_deuda_reportada_rfr ( drfr_id_tramaxml, drfr_numero_identificacion, drfr_institucion, drfr_fechacorte, drfr_tiporiesgo, drfr_tipocredito, drfr_cupo_montooriginal, drfr_fechaapertura, drfr_fechavencimiento, drfr_calif_propia, drfr_totalvencer, drfr_ndi, drfr_totalvencido, drfr_demanda_judicial, drfr_cartera_castigada, drfr_saldodeuda, drfr_cuotamensual, drfr_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fechacorte, :tiporiesgo, :tipocredito, :cupo_montooriginal, :fechaapertura, :fechavencimiento, :calif_propia, :totalvencer, :ndi, :totalvencido, :demanda_judicial, :cartera_castigada, :saldodeuda, :cuotamensual, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DETALLA_DEUDA_REPORTADA_RFR = String.Format("DELETE FROM {0}datamodel_trama_xml_detalle_deuda_reportada_rfr a WHERE a.drfr_id_tramaxml = :idtrama AND a.drfr_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DETALLA_DEUDA_REPORTADA_SBS = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_detalle_deuda_reportada_sbs ( dsbs_id_tramaxml, dsbs_numero_identificacion, dsbs_institucion, dsbs_fechacorte, dsbs_tiporiesgo, dsbs_tipocredito, dsbs_cupo_montooriginal, dsbs_fechaapertura, dsbs_fechavencimiento, dsbs_calif_propia, dsbs_totalvencer, dsbs_ndi, dsbs_totalvencido, dsbs_demanda_judicial, dsbs_cartera_castigada, dsbs_saldodeuda, dsbs_cuotamensual, dsbs_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fechacorte, :tiporiesgo, :tipocredito, :cupo_montooriginal, :fechaapertura, :fechavencimiento, :calif_propia, :totalvencer, :ndi, :totalvencido, :demanda_judicial, :cartera_castigada, :saldodeuda, :cuotamensual, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DETALLA_DEUDA_REPORTADA_SBS = String.Format("DELETE FROM {0}datamodel_trama_xml_detalle_deuda_reportada_sbs a WHERE a.dsbs_id_tramaxml = :idtrama AND a.dsbs_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_DET_DEUDA_REPORTADA_SICOM = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_det_deuda_reportada_sicom ( ddrs_id_tramaxml, ddrs_numero_identificacion, ddrs_institucion, ddrs_fechacorte, ddrs_tiporiesgo, ddrs_tipocredito, ddrs_cupo_montooriginal, ddrs_fechaapertura, ddrs_fechavencimiento, ddrs_calif_propia, ddrs_totalvencer, ddrs_ndi, ddrs_totalvencido, ddrs_demanda_judicial, ddrs_cartera_castigada, ddrs_saldodeuda, ddrs_cuotamensual, ddrs_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :institucion, :fechacorte, :tiporiesgo, :tipocredito, :cupo_montooriginal, :fechaapertura, :fechavencimiento, :calif_propia, :totalvencer, :ndi, :totalvencido, :demanda_judicial, :cartera_castigada, :saldodeuda, :cuotamensual, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_DET_DEUDA_REPORTADA_SICOM = String.Format("DELETE FROM {0}datamodel_trama_xml_det_deuda_reportada_sicom a WHERE a.ddrs_id_tramaxml = :idtrama AND a.ddrs_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_RFR = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_evo_his_endeudamiento_rfr ( erfr_id_tramaxml, erfr_numero_identificacion, erfr_fechacorte, erfr_nom_institucion, erfr_nom_tipo_cred, erfr_tipo_deudor, erfr_cod_calificacion_origen, erfr_val_x_vencer, erfr_val_vencido, erfr_val_ndi, erfr_val_dem_judicial, erfr_val_cart_castigada, erfr_num_dias_vencido_actualizado, erfr_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :nom_institucion, :nom_tipo_cred, :tipo_deudor, :cod_calificacion_origen, :val_x_vencer, :val_vencido, :val_ndi, :val_dem_judicial, :val_cart_castigada, :num_dias_vencido_actualizado, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_RFR = String.Format("DELETE FROM {0}datamodel_trama_xml_evo_his_endeudamiento_rfr a WHERE a.erfr_id_tramaxml = :idtrama AND a.erfr_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_SICOM = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_evo_his_endeudamiento_sicom ( esic_id_tramaxml, esic_numero_identificacion, esic_fechacorte, esic_nom_institucion, esic_tipo_deudor, esic_val_x_vencer, esic_val_vencido, esic_val_ndi, esic_val_dem_judicial, esic_val_cart_castigada, esic_num_dias_vencido_actualizado, esic_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :nom_institucion, :tipo_deudor, :val_x_vencer, :val_vencido, :val_ndi, :val_dem_judicial, :val_cart_castigada, :num_dias_vencido_actualizado, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_EVO_HIS_ENDEUDAMIENTO_SICOM = String.Format("DELETE FROM {0}datamodel_trama_xml_evo_his_endeudamiento_sicom a WHERE a.esic_id_tramaxml = :idtrama AND a.esic_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_FACTORES_INFLUYEN_SCOREV4 = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_factores_influyen_scorev4 ( scv4_id_tramaxml, scv4_numero_identificacion, scv4_segmento, scv4_cupotarjetacredito, scv4_tiempodesdeprimercredito, scv4_utilizaciontc, scv4_deudatotal, scv4_maximomontootrogado, scv4_diadeatraso, scv4_ratiodeudareciente, scv4_ratiodeudavencida, scv4_tiemposinoperaciones, scv4_presenciaconsultas, scv4_presenciamora, scv4_cantidadoperacionessinmora, scv4_presenciacreditoshipotecarios, scv4_nivelriesgo, scv4_valordeudasvencidas, scv4_presenciadeudacastigadaodemanda, scv4_cantidadoperacionesconmora, scv4_valordeudascastigadasdemandajudicial, scv4_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :segmento, :cupotarjetacredito, :tiempodesdeprimercredito, :utilizaciontc, :deudatotal, :maximomontootrogado, :diadeatraso, :ratiodeudareciente, :ratiodeudavencida, :tiemposinoperaciones, :presenciaconsultas, :presenciamora, :cantidadoperacionessinmora, :presenciacreditoshipotecarios, :nivelriesgo, :valordeudasvencidas, :presenciadeudacastigadaodemanda, :cantidadoperacionesconmora, :valordeudascastigadasdemandajudicial, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_FACTORES_INFLUYEN_SCOREV4 = String.Format("DELETE FROM {0}datamodel_trama_xml_factores_influyen_scorev4 a WHERE a.scv4_id_tramaxml = :idtrama AND a.scv4_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_ANALISIS_OPE_DEUDA_HIST_EDU = @"INSERT INTO " + ESQUEMA + "datamodel_trama_xml_analisis_ope_deuda_hist_edu ( aedu_id_tramaxml, aedu_numero_identificacion, aedu_fechacorte, aedu_operacion, aedu_fechaoperacion, aedu_institucion, aedu_tipodeudor, aedu_tipocredito, aedu_calificacion, aedu_calificacionhomologada, aedu_valortotal, aedu_valortotalporvencer, aedu_valortotalndi, aedu_valorvencido0_1, aedu_valorvencido1_2, aedu_valorvencido2_3, aedu_valorvencido3_6, aedu_valorvencido6_9, aedu_valorvencido9_12, aedu_valorvencido12_24, aedu_valorvencido24_36, aedu_valorvencido36, aedu_valordemandajudicial, aedu_valorcarteracastigada, aedu_valorvencidoinv, aedu_operacionparam, aedu_codigoinstitucionparam, aedu_tipodocumentoparam, aedu_numerodocumentoparam, aedu_tiporegistroparam, aedu_codigotarjetaparam, aedu_codigotcparam, aedu_fechacorteparam, aedu_fechainv, aedu_codigotipodeudorparam, aedu_fechatablainv, aedu_acuerdoconcordatorio, aedu_opcionparam, aedu_numeroregistro ) VALUES ( :id_tramaxml, :numero_id_consulta, :fechacorte, :operacion, :fechaoperacion, :institucion, :tipodeudor, :tipocredito, :calificacion, :calificacionhomologada, :valortotal, :valortotalporvencer, :valortotalndi, :valorvencido0_1, :valorvencido1_2, :valorvencido2_3, :valorvencido3_6, :valorvencido6_9, :valorvencido9_12, :valorvencido12_24, :valorvencido24_36, :valorvencido36, :valordemandajudicial, :valorcarteracastigada, :valorvencidoinv, :operacionparam, :codigoinstitucionparam, :tipodocumentoparam, :numerodocumentoparam, :tiporegistroparam, :codigotarjetaparam, :codigotcparam, :fechacorteparam, :fechainv, :codigotipodeudorparam, :fechatablainv, :acuerdoconcordatorio, :opcionparam, :numeroregistro )";

        public static string SQL_DELETE_EQUIFAX_ANALISIS_OPE_DEUDA_HIST_EDU = String.Format("DELETE FROM {0}datamodel_trama_xml_analisis_ope_deuda_hist_edu t WHERE t.aedu_id_tramaxml = :idtrama AND t.aedu_numero_identificacion = :cedula", ESQUEMA);

        #region Proceso masivo de consultas
        public static string SQL_SEQ_EQUIFAX_BATCH_CONSULTA_MASIVO = String.Format(@"SELECT nvl(MAX(acma_numero_lote), 0) + 1 numero_lote FROM {0}datamodel_batch_consulta_masivo", ESQUEMA);

        public static string SQL_INSERT_EQUIFAX_BATCH_CONSULTA_MASIVO = @"INSERT INTO " + ESQUEMA + "datamodel_batch_consulta_masivo ( acma_numero_lote, acma_total_registros, acma_total_correctos, acma_total_incorrectos, acma_fecha_inicio, acma_fecha_final, acma_codigo_producto ) VALUES ( :numero_lote, :total_registros, 0, 0, sysdate, NULL, :codigo_producto )";

        public static string SQL_UPDATE_EQUIFAX_BATCH_CONSULTA_MASIVO = @"UPDATE " + ESQUEMA + "datamodel_batch_consulta_masivo SET acma_total_correctos = :total_correctos, acma_total_incorrectos = :total_incorrectos, acma_fecha_final = sysdate WHERE acma_numero_lote = :numero_lote AND acma_codigo_producto = :codigo_producto";

        public static string SQL_INSERT_EQUIFAX_BATCH_CONSULTA_MASIVO_AUDITORIA = String.Format(@"INSERT INTO {0}datamodel_batch_consulta_masivo_auditoria ( cmas_id, cmas_codigo_socio, cmas_numero_id_consulta, cmas_fecha_consulta, cmas_codigo_producto, cmas_codigo_error, cmas_descripcion_error, cmas_numero_lote ) VALUES ( ( SELECT nvl(MAX(cmas_id), 0) + 1 FROM {1}datamodel_batch_consulta_masivo_auditoria ), :codigo_socio, :numero_id_consulta, NULL, :codigo_producto, NULL, NULL, :numero_lote )", ESQUEMA, ESQUEMA);

        public static string SQL_UPDATE_EQUIFAX_BATCH_CONSULTA_MASIVO_AUDITORIA = @"UPDATE " + ESQUEMA + "datamodel_batch_consulta_masivo_auditoria SET cmas_codigoconsulta = :codigoconsulta, cmas_fecha_consulta = sysdate, cmas_codigo_error = :codigo_error, cmas_descripcion_error = :descripcion_error WHERE cmas_codigo_socio = :codigo_socio AND cmas_numero_id_consulta = :numero_id_consulta AND cmas_numero_lote = :numero_lote";

        public static string SQL_DATA_EQUIFAX_EQUIFAX_BATCH = String.Format(@"SELECT CASE WHEN cmas_codigo_error = 0 THEN nvl(COUNT(cmas_codigo_error), 0) ELSE 0 END total_correctos, CASE WHEN cmas_codigo_error <> 0 THEN nvl(COUNT(cmas_codigo_error), 0) ELSE 0 END total_incorrectos FROM {0}datamodel_batch_consulta_masivo_auditoria WHERE cmas_codigo_producto = :codigo_producto AND cmas_numero_lote = :numero_lote GROUP BY cmas_numero_lote, cmas_codigo_error", ESQUEMA);
        #endregion

        public static string SQL_GET_TRAMA_XML = String.Format(@"SELECT cab.ccon_fechaconsulta fecha_consulta, cab.ccon_codigo_equifax codigo_equifax, cab.ccon_id_consulta id_consulta, det.txml_id_tramaxml id_tramaxml, det.txml_metodo metodo, det.txml_xmlrequest request, det.txml_xmlresponse response FROM {0}datamodel_cab_consulta cab INNER JOIN {1}datamodel_cab_consulta_trama_xml det ON det.txml_id_consulta = cab.ccon_id_consulta WHERE cab.ccon_codigo_equifax = ( SELECT MAX(ccon_codigo_equifax) FROM {2}datamodel_cab_consulta WHERE ccon_numero_identificacion = cab.ccon_numero_identificacion AND ccon_codigosocio = cab.ccon_codigosocio ) AND cab.ccon_numero_identificacion = :cedula AND det.txml_metodo = :metodo", ESQUEMA, ESQUEMA, ESQUEMA);

        public static string SQL_VERIFICA_CONSULTA_EQUIFAX_DIARIO = String.Format(@"SELECT * FROM {0}datamodel_cab_consulta cab WHERE trunc(cab.ccon_fechaconsulta) = trunc(sysdate) AND cab.ccon_numero_identificacion = :cedula", ESQUEMA);

        public static string SQL_ULTIMA_CONSULTA_INFO_EQ360 = String.Format(@"SELECT cab.*, det.txml_id_tramaxml id_tramaxml, det.txml_metodo metodo, sc.s410_score score, det.txml_xmlrequest request, det.txml_xmlresponse response FROM {0}datamodel_cab_consulta cab INNER JOIN {1}datamodel_cab_consulta_trama_xml det ON det.txml_id_consulta = cab.ccon_id_consulta inner JOIN {2}datamodel_trama_xml_score_v4_v10 sc ON sc.s410_id_tramaxml = det.txml_id_tramaxml and sc.s410_numero_identificacion = cab.ccon_numero_identificacion WHERE cab.ccon_codigo_equifax = ( SELECT MAX(ccon_codigo_equifax) FROM {3}datamodel_cab_consulta WHERE ccon_numero_identificacion = cab.ccon_numero_identificacion AND ccon_codigosocio = cab.ccon_codigosocio ) AND cab.ccon_numero_identificacion = :cedula AND det.txml_metodo = 'ObtenerReporte360'", ESQUEMA, ESQUEMA, ESQUEMA, ESQUEMA);
    }
}