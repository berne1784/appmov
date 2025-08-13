using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito.Modelos
{
    public static class QUERYS
    {
        public static string SQL_REQUISITOS_MODELO_TC = @"SELECT
                                                            rrp.orden,
                                                            rrp.codigo_requisito,
                                                            req.descripcion nombre_requisito,
                                                            pr.descripcion,
                                                            rrp.es_socio,
                                                            rrp.no_socio
                                                        FROM
                                                                 coopcrea.analisis_reglas_requisitos_productos rrp
                                                            INNER JOIN coopcrea.analisis_reglas_requisitos req ON req.codigo_requisito = rrp.codigo_requisito
                                                                                                                  AND req.fhasta = to_date(:fhasta, 'dd/mm/yyyy')
                                                            INNER JOIN coopcrea.analisis_reglas_productos  arp ON arp.codigo_producto = :codigo_producto
                                                                                                                 AND arp.codigo_empresa = :codigo_empresa
                                                            INNER JOIN coopcrea.conf_productos             pr ON pr.codigo_producto = arp.codigo_producto
                                                                                                     AND pr.codigo_empresa = arp.codigo_empresa
                                                                                                     AND pr.codigo_moneda = arp.codigo_moneda
                                                                                                     AND pr.codigo_act_financiera = arp.codigo_act_financiera
                                                        WHERE
                                                                rrp.paso = :paso
                                                            AND rrp.codigo_producto = :codigo_producto
                                                            AND rrp.estado = 'A'
                                                            AND rrp.es_socio = 'S'
                                                            AND rrp.no_socio = 'N'
                                                        ORDER BY
                                                            rrp.orden";

        public static string SQL_CONDICIONES_REQUISITOS = @"SELECT
                                                            *
                                                        FROM
                                                            coopcrea.analisis_reglas_requisitos_condiciones
                                                        WHERE
                                                                codigo_requisito = :codigo_requisito
                                                            AND fhasta = to_date(:fhasta, 'dd/mm/yyyy')
                                                            AND codigo_producto = :codigo_producto
                                                        ORDER BY
                                                            codigo_requisito,
                                                            numero_registro";

        public static string SQL_SCORE = @"SELECT
                                                cab.*,
                                                seg.resultadoevaluacion,
                                                seg.modelo,
                                                seg.scoredeudor,
                                                seg.cupoaprobado
                                            FROM
                                                     coopcrea.eq360_cabecera_consultas cab
                                                INNER JOIN coopcrea.eq360_resultado_segmentacion seg ON seg.id_codigo_consulta = cab.id_codigo_consulta
                                                                                                        AND seg.numero_id_consultada = cab.numero_id_consultada
                                            WHERE
                                                    cab.codigo_socio = :codigo_socio
                                                AND cab.id_codigo_consulta = (
                                                    SELECT
                                                        MAX(id_codigo_consulta)
                                                    FROM
                                                        coopcrea.eq360_cabecera_consultas
                                                    WHERE
                                                            codigo_socio = cab.codigo_socio
                                                        AND numero_id_consultada = cab.numero_id_consultada
                                                )
                                                AND cab.numero_id_consultada = :cedula";

        public static string SQL_CARTERA_CASTIGADA_EQ360TC = @"SELECT
                                                        cab.id_codigo_consulta,
                                                        SUM(nvl(cc.vencido, 0))          vencido,
                                                        SUM(nvl(cc.carteracastigada, 0)) carteracastigada,
                                                        SUM(nvl(cc.demandajudicial, 0))  demandajudicial
                                                    FROM
                                                             coopcrea.eq360_cabecera_consultas cab
                                                        INNER JOIN coopcrea.eq360_resultado_segmentacion seg ON seg.id_codigo_consulta = cab.id_codigo_consulta
                                                                                                                AND seg.numero_id_consultada = cab.numero_id_consultada
                                                        LEFT OUTER JOIN coopcrea.eq360_val_deuda_tot_3_seg    cc ON cc.id_codigo_consulta = cab.id_codigo_consulta
                                                                                                                 AND cc.numero_id_consultada = cab.numero_id_consultada
                                                    WHERE
                                                            cab.codigo_socio = :codigo_socio
                                                        AND cab.id_codigo_consulta = (
                                                            SELECT
                                                                MAX(id_codigo_consulta)
                                                            FROM
                                                                coopcrea.eq360_cabecera_consultas
                                                            WHERE
                                                                    codigo_socio = cab.codigo_socio
                                                                AND numero_id_consultada = cab.numero_id_consultada
                                                        )
                                                        AND cab.numero_id_consultada = :cedula
                                                    GROUP BY
                                                        cab.id_codigo_consulta";

        public static string SQL_CARTERA_CASTIGADA_EQ360 = @"SELECT
																a.anio,
																a.fechacorte,
																MAX(a.mes)                   mes,
																a.rdhi_opcion                segmento,
																SUM(a.rdhi_porvencer)        por_vencer,
																SUM(a.rdhi_nodevengaint)     no_deven,
																SUM(a.rdhi_vencido0a1)       mes1,
																SUM(a.rdhi_vencido1a2)       mes2,
																SUM(a.rdhi_vencido2a3)       mes3,
																SUM(a.rdhi_vencido3a6)       mes6,
																SUM(a.rdhi_vencido6a9)       mes9,
																SUM(a.rdhi_vencido9a12)      mes12,
																SUM(a.rdhi_vencido12a24)     mes24,
																SUM(a.rdhi_vencido24)        mes36,
																SUM(a.rdhi_vencido36)        mas36meses,
																SUM(a.rdhi_demandajudicial)  dem_jud,
																SUM(a.rdhi_carteracastigada) cart_cast,
																SUM(a.rdhi_saldodeuda)       saldo_deuda
															FROM
																(
																	SELECT
																		cab.ccon_codigo_equifax,
																		cab.ccon_numero_identificacion,
																		cab.ccon_codigo_producto,
																		to_char(rdhi_fechacorte, 'MON-yyyy')        fechacorte,
																		to_char(rdhi_fechacorte, 'MM')              mes,
																		to_number(to_char(rdhi_fechacorte, 'YYYY')) anio,
																		rdhi_porvencer,
																		rdhi_nodevengaint,
																		rdhi_vencido0a1,
																		rdhi_vencido1a2,
																		rdhi_vencido2a3,
																		rdhi_vencido3a6,
																		rdhi_vencido6a9,
																		rdhi_vencido9a12,
																		rdhi_vencido12a24,
																		rdhi_vencido24,
																		rdhi_vencido36,
																		rdhi_demandajudicial,
																		rdhi_carteracastigada,
																		rdhi_saldodeuda,
																		rdhi_tipodeudaparam,
																		TRIM(rdhi_opcion)                           rdhi_opcion,
																		TRIM(rdhi_opcionparam)                      rdhi_opcionparam
																	FROM
																			 datacred.datamodel_cab_consulta cab
																		INNER JOIN datacred.datamodel_cab_consulta_trama_xml              xml ON xml.txml_id_consulta = cab.ccon_id_consulta
																		INNER JOIN datacred.datamodel_trama_xml_recursivo_deuda_historica b ON b.rdhi_id_tramaxml = xml.txml_id_tramaxml
																																			   AND b.rdhi_numero_identificacion = cab.ccon_numero_identificacion
																	WHERE
																			cab.ccon_numero_identificacion = :CEDULA ---CARTERA CASTIGADA: 0106866098
																		AND cab.ccon_codigo_equifax = (
																			SELECT
																				MAX(ccon_codigo_equifax)
																			FROM
																				datacred.datamodel_cab_consulta
																			WHERE
																				ccon_numero_identificacion = cab.ccon_numero_identificacion
																		)
																		AND upper(TRIM(b.rdhi_opcionparam)) = 'CONS'
																		AND xml.txml_metodo = 'ObtenerReporte360'
																) a
															--WHERE a.mes = 12 --Se toma registros de Diciembre
															GROUP BY
																a.anio,
																a.fechacorte,
																a.mes,
																a.rdhi_opcion
															ORDER BY
																a.anio,
																a.mes";


        public static string SQL_MODELOTC_SOCIOS = @"
													WITH TEMP_PERSONAS AS 
													(
														SELECT 
														T1.CODIGO_PERSONA AS COD_SOCIO,
														CASE WHEN T3.DESCRIPCION = 'Femenino' THEN 'F' ELSE 'M' END AS GENERO,  
														ROUND((SYSDATE - T2.FECHA_NACIMIENTO) / 365) AS EDAD,
														T1.CODIGO_AGENCIA AS COD_AGENCIA
														FROM VIMACOOP.PERS_PERSONAS T1 
														INNER JOIN VIMACOOP.PERS_PERSONAS_NATURALES T2 ON T1.CODIGO_PERSONA = T2.CODIGO_PERSONA
														LEFT JOIN VIMACOOP.SIFV_GENEROS T3 ON T2.CODIGO_GENERO = T3.CODIGO_GENERO
													  WHERE NUMERO_IDENTIFICACION = :CEDULA
													--  WHERE CODIGO_PERSONA = 29
													), TEMP_CUENTA AS
													(
														SELECT 
														CODIGO_SOCIO, 
														MAX(CUEN_SALDO_DISP) AS SDO_DISP
														FROM COOPCREA.CAPTA_CUENTAS_SOCIOS
														WHERE CODIGO_PRODUCTO = 2
														GROUP BY CODIGO_SOCIO
													), TEMP_RESIDENCIA AS 
													(
														SELECT T1.*, 
														T2.PARROQUIA AS RES_PQA, 
														T2.PROVINCIA AS RES_PROV, 
														T2.CIUDAD AS RES_CIUDAD
														FROM 
														(
															SELECT
															T1.CODIGO_PERSONA,
															T1.NUMERO_REGISTRO AS NUM_REGISTRO,
															T1.FECHA_USUARIO_ACTUALIZA,
															CASE WHEN T2.DESCRIPCION = 'PROPIA' THEN 'PROPIA NO HIPOTECADO' ELSE T2.DESCRIPCION END AS TIPO_VDA,
															NVL(T1.CODIGO_PAIS,0) AS COD_PAIS, 
															NVL(T1.CODIGO_PROVINCIA,0) AS COD_PROVINCIA, 
															NVL(T1.CODIGO_CIUDAD, 0) AS COD_CIUDAD, 
															NVL(T1.CODIGO_PARROQUIA, 0) AS COD_PARROQUIA,
															T1.LATITUD AS RES_LATITUD,
															T1.LONGITUD AS RES_LONGITUD
															FROM VIMACOOP.PERS_DIRECCIONES T1
															INNER JOIN VIMACOOP.SIFV_TIPOS_RESIDENCIAS T2 ON T1.CODIGO_TIPO_RESIDENCIA = T2.CODIGO
															INNER JOIN 
															(
																-- EXTRAER EL MENOR REGISTRO DE LA DIRECCION
																-- CRITERIO, EL SOCIO REGISTRO LA DIRECCION MAS IMPORTE PRIMERO
																SELECT 
																T4.CODIGO_PERSONA, T4.FECHA_USUARIO_ACTUALIZA, MIN(T4.NUMERO_REGISTRO) AS NUM_REGISTRO
																FROM VIMACOOP.PERS_DIRECCIONES T4
																INNER JOIN
																(
																	SELECT 
																	CODIGO_PERSONA, MAX(FECHA_USUARIO_ACTUALIZA) AS FECHA_USUARIO_ACTUALIZA
																	FROM VIMACOOP.PERS_DIRECCIONES
																	GROUP BY CODIGO_PERSONA
																) T3 ON T4.CODIGO_PERSONA = T3.CODIGO_PERSONA AND T4.FECHA_USUARIO_ACTUALIZA = T3.FECHA_USUARIO_ACTUALIZA
																GROUP BY T4.CODIGO_PERSONA, T4.FECHA_USUARIO_ACTUALIZA          
															) T3 ON T1.CODIGO_PERSONA = T3.CODIGO_PERSONA AND T1.FECHA_USUARIO_ACTUALIZA = T3.FECHA_USUARIO_ACTUALIZA AND T1.NUMERO_REGISTRO = T3.NUM_REGISTRO  
														) T1
														LEFT JOIN VIMACOOP.VISTA_LUGARES T2 ON T1.COD_PAIS = T2.CODIGO_PAIS AND 
																							   T1.COD_PROVINCIA = T2.CODIGO_PROVINCIA AND 
																							   T1.COD_CIUDAD = T2.CODIGO_CIUDAD AND 
																							   T1.COD_PARROQUIA = T2.CODIGO_PARROQUIA   
													), TEMP_NACIMIENTO AS 
													(
														SELECT
														T1.CODIGO_PERSONA,
														T2.PARROQUIA AS NAC_PQA, 
														T2.PROVINCIA AS NAC_PROV, 
														T2.CIUDAD AS NAC_CIUDAD
														FROM VIMACOOP.PERS_PERSONAS_NATURALES T1
														LEFT JOIN VIMACOOP.VISTA_LUGARES T2 ON T1.CODIGO_PAIS_NACIMIENTO = T2.CODIGO_PAIS AND 
																							   T1.CODIGO_PROVINCIA_NACIMIENTO = T2.CODIGO_PROVINCIA AND 
																							   T1.CODIGO_CIUDAD_NACIMIENTO = T2.CODIGO_CIUDAD AND 
																							   T1.CODIGO_PARROQUIA_NACIMIENTO = T2.CODIGO_PARROQUIA
													), TEMP_AGENCIA AS 
													(
														SELECT 
														T1.CODIGO_SUCURSAL, 
														T2.PROVINCIA AS AGE_PROV,
														T2.CIUDAD AS AGE_CIUDAD,
														UPPER(T1.DESCRIPCION) AS AGENCIA,
														T1.LATITUD AS AGE_LATITUD,
														T1.LONGITUD AS AGE_LONGITUD
														FROM COOPCREA.SIFV_SUCURSALES T1
														LEFT JOIN VIMACOOP.VISTA_LUGARES T2 ON T1.CODIGO_PAIS = T2.CODIGO_PAIS AND 
																							   T1.CODIGO_PROVINCIA = T2.CODIGO_PROVINCIA AND 
																							   T1.CODIGO_CIUDAD = T2.CODIGO_CIUDAD AND 
																							   T1.CODIGO_PARROQUIA = T2.CODIGO_PARROQUIA
													), TEMP_INGRESOS AS 
													(
														SELECT CODIGO_PERSONA, SUM(INGRESOS_MENSUALES) AS ING_TOT 
														FROM VIMACOOP.PERS_FUENTES_INGRESO T1
														GROUP BY CODIGO_PERSONA 
													), TEMP_GASTOS AS 
													(
														SELECT T1.CODIGO_PERSONA, SUM(T1.VALOR) AS GASTOS_TOT
														FROM VIMACOOP.PERS_ESTADOS_FINANCIEROS T1
														INNER JOIN VIMACOOP.SIFV_CUENTAS_ESTADO_FINANCIERO T2 ON T1.CUENTA_CONTABLE = T2.CUENTA_CONTABLE
														WHERE T2.TIPO_CUENTA = 'G'
														GROUP BY T1.CODIGO_PERSONA
													)


													SELECT
													T1.COD_SOCIO, T1.GENERO, T1.EDAD, 
													T2.SDO_DISP, 
													T3.TIPO_VDA, T3.RES_LATITUD, T3.RES_LONGITUD, T3.RES_PQA, T3.RES_PROV, T3.RES_CIUDAD,
													T4.NAC_PQA, T4.NAC_PROV, T4.NAC_CIUDAD, 
													T5.AGE_PROV, T5.AGE_CIUDAD, T5.AGENCIA, T5.AGE_LATITUD, T5.AGE_LONGITUD,
													NVL(T6.ING_TOT, 0) AS ING_TOT,
													NVL(T7.GASTOS_TOT, 0) AS GASTOS_TOT
													FROM TEMP_PERSONAS T1
													LEFT JOIN TEMP_CUENTA T2 ON T1.COD_SOCIO = T2.CODIGO_SOCIO
													LEFT JOIN TEMP_RESIDENCIA T3 ON T1.COD_SOCIO = T3.CODIGO_PERSONA
													LEFT JOIN TEMP_NACIMIENTO T4 ON T1.COD_SOCIO = T4.CODIGO_PERSONA
													LEFT JOIN TEMP_AGENCIA T5 ON T1.COD_AGENCIA = T5.CODIGO_SUCURSAL
													LEFT JOIN TEMP_INGRESOS T6 ON T1.COD_SOCIO = T6.CODIGO_PERSONA
													LEFT JOIN TEMP_GASTOS T7 ON T1.COD_SOCIO = T7.CODIGO_PERSONA";

        public static string SQL_MODELOTC_EQUIFAX360 = @"WITH TEMP_CONSULTA AS 
															(
																SELECT MAX(CCON_ID_CONSULTA) AS ID_CONSULTA, MAX(CCON_CODIGOSOCIO) AS COD_SOCIO, MAX(CCON_CODIGO_EQUIFAX) AS CODIGO_EQUIFAX
																FROM DATACRED.DATAMODEL_CAB_CONSULTA
																GROUP BY CCON_NUMERO_IDENTIFICACION 
																HAVING CCON_NUMERO_IDENTIFICACION = :CEDULA
															--	HAVING MAX(CCON_CODIGOSOCIO) = 33966	
															), TEMP_XML_REPORTE_360 AS 
															(
																SELECT MAX(TXML_ID_TRAMAXML) AS ID_TRAMA_XML, MAX(TXML_ID_CONSULTA) AS ID_CONSULTA
																FROM DATACRED.DATAMODEL_CAB_CONSULTA_TRAMA_XML
																WHERE TXML_METODO = 'ObtenerReporte360'
																GROUP BY TXML_NUMERO_IDENTIFICACION 
															), TEMP_SALDOS_POR_VENCER AS
															(
																SELECT * FROM 
																(	
																	SELECT ASPV_ID_TRAMAXML, ASPV_PERIODOOPERACION, ASPV_CANTIDADOPERACIONES, ASPV_SALDOSPORVENCER
																	FROM DATACRED.DATAMODEL_TRAMA_XML_ANALISIS_SALDOS_POR_VENCER
																) PIVOT(MAX(ASPV_CANTIDADOPERACIONES) AS OPS_POR_VENC, 
																		MAX(ASPV_SALDOSPORVENCER) AS SDOS_POR_VENC FOR ASPV_PERIODOOPERACION IN ('Actual' AS ACTUAL, 
														 																						 '1 a 3 meses' AS M1_M3, 
																																				 '3 a 6 meses' AS M3_M6,
																																				 '6 a 12 meses' AS M6_M12,
																																				 '+12 meses' AS MAS_M12))
															), TEMP_ACREDOR AS 
															(
																SELECT * FROM 
																(	
																	SELECT HACR_ID_TRAMAXML, HACR_RETROACTIVO, HACR_ACREDORES 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_HISTORICO_ACREEDOR 
																) PIVOT(MAX(HACR_ACREDORES) AS ACRS FOR HACR_RETROACTIVO IN ('Actual' AS ACTUAL, 
									   																						 '-6 Meses' AS M6, 
																															 '-12 Meses' AS M12))
															), TEMP_CUOTA_ESTIMADA AS 
															(
																SELECT * FROM 
																(	
																	SELECT HCES_ID_TRAMAXML, HCES_RETROACTIVO, HCES_CUOTAMENSUAL 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_HISTORICO_CUOTA_ESTIMADA 
																) PIVOT(MAX(HCES_CUOTAMENSUAL) AS CUOTA_EST_MENS FOR HCES_RETROACTIVO IN ('Actual' AS ACTUAL, 
																																		  '-6 Meses' AS M6, 
																																		  '-12 Meses' AS M12,
																																		  '+6 Meses' AS M6F, 
																																		  '+12 Meses' AS M12F))
															), TEMP_ENDEUDAMIENTO_COMERCIAL AS 
															(
																SELECT * FROM 
																(	
																	SELECT ECOM_ID_TRAMAXML, ECOM_RETROACTIVO, ECOM_SALDOTOTAL 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_ENDEUDAMIENTO_COMERCIAL 
																) PIVOT(MAX(ECOM_SALDOTOTAL) AS ENDTO_COM FOR ECOM_RETROACTIVO IN ('Actual' AS ACTUAL, 
																																   '-6 meses' AS M6, 
																																   '-12 meses' AS M12))	
															), TEMP_ENDEUDAMIENTO_FINANCIERO AS 
															(
																SELECT * FROM 
																(	
																	SELECT EFIN_ID_TRAMAXML, EFIN_RETROACTIVO, EFIN_SALDOTOTAL 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_ENDEUDAMIENTO_FINANCIERO 
																) PIVOT(MAX(EFIN_SALDOTOTAL) AS ENDTO_FIN FOR EFIN_RETROACTIVO IN ('Actual' AS ACTUAL, 
																																   '-6 meses' AS M6, 
																																   '-12 meses' AS M12))
															), TEMP_VENCIDO_COMERCIAL AS 
															(
																SELECT * FROM 
																(	
																	SELECT VCOM_ID_TRAMAXML, VCOM_RETROACTIVO, VCOM_SALDOVENCIDO 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_VENCIDO_COMERCIAL 
																) PIVOT(MAX(VCOM_SALDOVENCIDO) AS SDO_VCDO_COM FOR VCOM_RETROACTIVO IN ('Actual' AS ACTUAL, 
														   																				'-6 meses' AS M6, 
																																		'-12 meses' AS M12))
															), TEMP_VENCIDO_FINANCIERO AS 
															(
																SELECT * FROM 
																(	
																	SELECT VFIN_ID_TRAMAXML, VFIN_RETROACTIVO, VFIN_SALDOVENCIDO 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_VENCIDO_FINANCIERO 
																) PIVOT(MAX(VFIN_SALDOVENCIDO) AS SDO_VCDO_FIN FOR VFIN_RETROACTIVO IN ('Actual' AS ACTUAL, 
																																		'-6 meses' AS M6, 
																																		'-12 meses' AS M12))
															), TEMP_INFORMACION_SRI AS
															(
																SELECT ISRI_ID_TRAMAXML, 
																ISRI_ESTADOCONTRIBUYENTE AS SRI_ESTADO_C, 
																ISRI_CLASECONTRIBUYENTE AS SRI_CLASE_C, 
																ISRI_FECHAINICIOACTIVIDADES AS SRI_FECHA_INICIO_ACTS, 
																ISRI_FECHASUSPENSIONDEFINITIVA AS SRI_FECHA_SUSP_DEF, 
																ISRI_NUMEROESTABLECIMIENTO AS SRI_ESTABLECIMIENTOS,
																ISRI_OBLIGADO AS SRI_OBLG	 
																FROM DATACRED.DATAMODEL_TRAMA_XML_INFORMACION_SRI T1
																INNER JOIN
																(
																	SELECT MAX(ISRI_ID) AS ISRI_ID
																	FROM DATACRED.DATAMODEL_TRAMA_XML_INFORMACION_SRI
																	GROUP BY ISRI_ID_TRAMAXML
																) T2 ON T1.ISRI_ID = T2.ISRI_ID	
															), TEMP_RESUMEN_INFORME AS
															(	
																SELECT * FROM 
																(	
																	SELECT DRIN_ID_TRAMAXML, DRIN_TIPO, DRIN_MONTOTOTALOPEIMPAGOS, DRIN_NUMTOTALOPEIMPAGOS  
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DATOS_RESUMEN_INFORME 
																) PIVOT(MAX(DRIN_MONTOTOTALOPEIMPAGOS) AS MONTO, 
																		MAX(DRIN_NUMTOTALOPEIMPAGOS) AS NRO FOR DRIN_TIPO IN ('DemandaJudicial' AS DEM_JUD, 
																															  'CarteraCastigada' AS CARTERA_CSTGDA, 
																															  'OpeImpagos' AS VCDO))
															), TEMP_IDENTIFICACION AS
															(
																SELECT ICON_ID_TRAMAXML, ICON_TIPODOCUMENTODOBLEINFO AS TIPO_DOC
																FROM DATACRED.DATAMODEL_TRAMA_XML_IDENTIFICACION_CONSULTADA	
															), TEMP_DETALLE_DEUDA_REPORTADA_RFR AS 
															(
																SELECT T3.*, NVL(T4.TC_ACTIVAS, 0) AS RPTDO_RFR_TC_ACTIVAS FROM
																(
																	SELECT T1.DRFR_ID_TRAMAXML,			
																	MAX(T2.DRFR_FECHACORTE) AS DRFR_FECHACORTE,
																	SUM(T1.DRFR_TOTALVENCER) AS RPTDO_RFR_SDO_SIN_VCTO,
																	SUM(T1.DRFR_NDI) AS RPTDO_RFR_NO_DEVENGA_INT,
																	SUM(T1.DRFR_TOTALVENCIDO) AS RPTDO_RFR_VCDO,
																	SUM(T1.DRFR_DEMANDA_JUDICIAL) AS RPTDO_RFR_DEM_JUD,
																	SUM(T1.DRFR_CARTERA_CASTIGADA) AS RPTDO_RFR_CARTERA_CSTGDA,
																	SUM(T1.DRFR_SALDODEUDA) AS RPTDO_RFR_SDO_DEUD,
																	SUM(T1.DRFR_CUOTAMENSUAL) AS RPTDO_RFR_CUOTA_MENSUAL
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_RFR T1
																	INNER JOIN 
																	(
																		SELECT MAX(DRFR_FECHACORTE) AS DRFR_FECHACORTE, DRFR_ID_TRAMAXML, DRFR_TIPOCREDITO
																		FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_RFR
																		GROUP BY DRFR_ID_TRAMAXML, DRFR_TIPOCREDITO
																		HAVING DRFR_TIPOCREDITO IN ('Tarjeta', 'Consumo') -- Tarjeta, Consumo, Vivienda, Microcredito, Comercial
																	) T2 ON T1.DRFR_ID_TRAMAXML = T2.DRFR_ID_TRAMAXML AND T1.DRFR_FECHACORTE = T2.DRFR_FECHACORTE AND T1.DRFR_TIPOCREDITO = T2.DRFR_TIPOCREDITO
																	GROUP BY T1.DRFR_ID_TRAMAXML
																) T3 LEFT JOIN
																(
																	SELECT DRFR_ID_TRAMAXML, COUNT(DRFR_TIPOCREDITO) AS TC_ACTIVAS, DRFR_FECHACORTE
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_RFR 
																	WHERE DRFR_TIPOCREDITO = 'Tarjeta'
																	GROUP BY DRFR_ID_TRAMAXML, DRFR_FECHACORTE
																	ORDER BY DRFR_FECHACORTE DESC  
																) T4 ON T3.DRFR_ID_TRAMAXML = T4.DRFR_ID_TRAMAXML AND T3.DRFR_FECHACORTE = T4.DRFR_FECHACORTE	
															), TEMP_HISTORIAL_CREDITICIO AS 
															(
																SELECT HCRE_ID_TRAMAXML, HCRE_PRIMERAFECHA AS FECHA_INICIO_HIST_CRED
																FROM DATACRED.DATAMODEL_TRAMA_XML_HISTORIAL_CREDITICIO	
															), TEMP_PERFIL_RIESGO_M36 AS 
															(
																SELECT * FROM 
																(	
																	SELECT PRIE_ID_TRAMAXML, PRIE_INDICADOR, PRIE_VALOR 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_PERFIL_RIESGO_20051 
																) PIVOT(MAX(REPLACE(PRIE_VALOR, ',', '.')) AS M36 FOR PRIE_INDICADOR IN ('Mayor plazo vencido' AS MAYOR_PLAZO_VCDO,
																																		 'Mayor valor vencido' AS MAYOR_VAL_VCDO,
																																		 'Endeudamiento promedio' AS ENDTO_PROM))
															), TEMP_PERFIL_RIESGO_M6 AS 
															(
																SELECT * FROM 
																(	
																	SELECT PRDI_ID_TRAMAXML, PRDI_INDICADOR, PRDI_VALOR 
																	FROM DATACRED.DATAMODEL_TRAMA_XML_PER_RIESGO_DIRECTO_6MESES 
																) PIVOT(MAX(REPLACE(PRDI_VALOR, ',', '.')) AS M6 FOR PRDI_INDICADOR IN ('Mayor plazo vencido' AS MAYOR_PLAZO_VCDO,
													    																				'Mayor valor vencido' AS MAYOR_VAL_VCDO,
													 																					'Endeudamiento promedio' AS ENDTO_PROM))
															), TEMP_ENDEUDAMIENTO_EDUCATIVO AS 
															(	
																SELECT T1.DEED_ID_TRAMAXML,		
																SUM(T1.DEED_SALDODEUDA) AS EDUC_SDO_DEUD,
																SUM(T1.DEED_DEMANDAJUDICIAL) AS EDUC_DEM_JUD,
																SUM(T1.DEED_CARTERACASTIGADA) AS EDUC_CARTERA_CSTGDA
																FROM DATACRED.DATAMODEL_TRAMA_XML_DET_ENDEUDAMIENTO_EDUCATIVO T1
																INNER JOIN 
																(	
																	SELECT MAX(DEED_FECHACORTE) AS DEED_FECHACORTE, DEED_ID_TRAMAXML, DEED_TIPOCREDITO
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DET_ENDEUDAMIENTO_EDUCATIVO
																	GROUP BY DEED_ID_TRAMAXML, DEED_TIPOCREDITO
																	HAVING DEED_TIPOCREDITO IN ('Tarjeta', 'Consumo') -- Consumo, Microcredito, Educativo, Vivienda, Comercial
																) T2 ON T1.DEED_ID_TRAMAXML = T2.DEED_ID_TRAMAXML AND T1.DEED_FECHACORTE = T2.DEED_FECHACORTE AND T1.DEED_TIPOCREDITO = T2.DEED_TIPOCREDITO
																GROUP BY T1.DEED_ID_TRAMAXML	
															), TEMP_ESTRUCTURA_VENCIMIENTO AS 
															(
																SELECT T1.CEVE_ID_TRAMAXML,
																SUM(T1.CEVE_PORVENCER) AS ESTR_VCTO_POR_VENC,
																SUM(T1.CEVE_VENCIDO) AS ESTR_VCTO_VCDO,
																SUM(T1.CEVE_NODEVENGAINT) AS ESTR_VCTO_NO_DEVENGA_INT,
																SUM(T1.CEVE_SALDODEUDA) AS ESTR_VCTO_SDO_DEUD,
																SUM(T1.CEVE_DEMANDAJUDICIAL) AS ESTR_VCTO_DEM_JUD,
																SUM(T1.CEVE_CARTERACASTIGADA) AS ESTR_VCTO_CARTERA_CSTGDA
																FROM DATACRED.DATAMODEL_TRAMA_XML_COMP_ESTRUCTURA_VENCIMIENTO T1
																INNER JOIN 
																(	
																	SELECT MAX(CEVE_FECHACORTE) AS CEVE_FECHACORTE, CEVE_ID_TRAMAXML, CEVE_OPCIONPARAM
																	FROM DATACRED.DATAMODEL_TRAMA_XML_COMP_ESTRUCTURA_VENCIMIENTO
																	GROUP BY CEVE_ID_TRAMAXML, CEVE_OPCIONPARAM
																	HAVING CEVE_OPCIONPARAM = 'CONS'
																) T2 ON T1.CEVE_ID_TRAMAXML = T2.CEVE_ID_TRAMAXML AND T1.CEVE_FECHACORTE = T2.CEVE_FECHACORTE AND T1.CEVE_OPCIONPARAM = T2.CEVE_OPCIONPARAM
																GROUP BY T1.CEVE_ID_TRAMAXML	
															), TEMP_DEUDA_HISTORICA AS 
															(	
																SELECT T1.RDHI_ID_TRAMAXML,	
																T1.RDHI_PORVENCER AS DEUD_HIST_POR_VENC,
																T1.RDHI_NODEVENGAINT AS DEUD_HIST_NO_DEVENGA_INT,
																T1.RDHI_VENCIDO0A1 AS DEUD_HIST_VCDO_M0_M1,		
																T1.RDHI_VENCIDO1A2 AS DEUD_HIST_VCDO_M1_M2,
																T1.RDHI_VENCIDO2A3 AS DEUD_HIST_VCDO_M2_M3,
																T1.RDHI_VENCIDO3A6 AS DEUD_HIST_VCDO_M3_M6,
																T1.RDHI_VENCIDO6A9 AS DEUD_HIST_VCDO_M6_M9,
																T1.RDHI_VENCIDO9A12 AS DEUD_HIST_VCDO_M9_M12,
																T1.RDHI_VENCIDO12A24 AS DEUD_HIST_VCDO_M12_M24,			
																T1.RDHI_VENCIDO24 AS DEUD_HIST_VCDO_MAS_M24,
																T1.RDHI_VENCIDO36 AS DEUD_HIST_VCDO_MAS_M36,	
																T1.RDHI_DEMANDAJUDICIAL AS DEUD_HIST_DEM_JUD,
																T1.RDHI_CARTERACASTIGADA AS DEUD_HIST_CART_CSTGDA,
																T1.RDHI_SALDODEUDA AS DEUD_HIST_SALDO_DEUDA 
																FROM DATACRED.DATAMODEL_TRAMA_XML_RECURSIVO_DEUDA_HISTORICA T1
																INNER JOIN 
																(	
																	SELECT MAX(RDHI_FECHACORTE) AS RDHI_FECHACORTE, RDHI_ID_TRAMAXML, RDHI_OPCIONPARAM
																	FROM DATACRED.DATAMODEL_TRAMA_XML_RECURSIVO_DEUDA_HISTORICA
																	GROUP BY RDHI_ID_TRAMAXML, RDHI_OPCIONPARAM
																	HAVING RDHI_OPCIONPARAM = 'CONS'
																) T2 ON T1.RDHI_ID_TRAMAXML = T2.RDHI_ID_TRAMAXML AND T1.RDHI_FECHACORTE = T2.RDHI_FECHACORTE AND T1.RDHI_OPCIONPARAM = T2.RDHI_OPCIONPARAM	
															), TEMP_ANALISIS_DETALLE_VENCIDO AS 
															(		
																SELECT T1.ADVE_ID_TRAMAXML,
																SUM(T1.ADVE_VENCIDO0A1) AS DET_VCDO_M0_M1,
																SUM(T1.ADVE_VENCIDO1A2) AS DET_VCDO_M1_M2,
																SUM(T1.ADVE_VENCIDO2A3) AS DET_VCDO_M2_M3,
																SUM(T1.ADVE_VENCIDO3A6) AS DET_VCDO_M3_M6,
																SUM(T1.ADVE_VENCIDO6A9) AS DET_VCDO_M6_M9,
																SUM(T1.ADVE_VENCIDO9A12) AS DET_VCDO_M9_M12,
																SUM(T1.ADVE_VENCIDO24A36) AS DET_VCDO_M24_M36,
																SUM(T1.ADVE_VENCIDO36) AS DET_VCDO_MAS_M36,
																SUM(T1.ADVE_DEMANDAJUDICIAL) AS DET_VCDO_DEM_JUD,
																SUM(T1.ADVE_CARTERACASTIGADA) AS DET_VCDO_CARTERA_CSTGDA,
																SUM(T1.ADVE_NODEVENGAINTERESESINV) AS DET_VCDO_NO_DEVENGA_INTS_INV,
																SUM(T1.ADVE_TOTALVENCIDOINV) AS DET_VCDO_TOT_VCDO_INV
																FROM DATACRED.DATAMODEL_TRAMA_XML_ANALISIS_DETALLE_VENCIDO T1
																INNER JOIN
																(
																	SELECT MAX(ADVE_FECHACORTE) AS ADVE_FECHACORTE, ADVE_ID_TRAMAXML
																	FROM DATACRED.DATAMODEL_TRAMA_XML_ANALISIS_DETALLE_VENCIDO
																	GROUP BY ADVE_ID_TRAMAXML
																) T2 ON T1.ADVE_ID_TRAMAXML = T2.ADVE_ID_TRAMAXML AND T1.ADVE_FECHACORTE = T2.ADVE_FECHACORTE	
																GROUP BY T1.ADVE_ID_TRAMAXML	
															), TEMP_SALDO_POR_VENCER_SIS_FIN AS 
															(
																SELECT T1.SVSF_ID_TRAMAXML,
																SUM(T1.SVSF_TOTALPORVENCER) AS SDOS_POR_VENC_SIS_FIN_TOT,
																SUM(T1.SVSF_PORVENCER0A1) AS SDOS_POR_VENC_SIS_FIN_M0_M1,
																SUM(T1.SVSF_PORVENCER1A3) AS SDOS_POR_VENC_SIS_FIN_M1_M3,
																SUM(T1.SVSF_PORVENCER3A6) AS SDOS_POR_VENC_SIS_FIN_M3_M6,
																SUM(T1.SVSF_PORVENCER6A12) AS SDOS_POR_VENC_SIS_FIN_M6_M12,
																SUM(T1.SVSF_PORVENCER12) AS SDOS_POR_VENC_SIS_FIN_MAS_M12
																FROM DATACRED.DATAMODEL_TRAMA_XML_SALDO_POR_VENCER_SIS_FIN T1
																INNER JOIN
																(
																	SELECT MAX(SVSF_FECHACORTE) AS SVSF_FECHACORTE, SVSF_ID_TRAMAXML
																	FROM DATACRED.DATAMODEL_TRAMA_XML_SALDO_POR_VENCER_SIS_FIN T1
																	GROUP BY SVSF_ID_TRAMAXML
																) T2 ON T1.SVSF_ID_TRAMAXML = T2.SVSF_ID_TRAMAXML AND T1.SVSF_FECHACORTE = T2.SVSF_FECHACORTE	
																GROUP BY T1.SVSF_ID_TRAMAXML	
															), TEMP_DEUDA_REPORTADA_INFOCOM AS
															(
																SELECT T1.DRIN_ID_TRAMAXML,
																SUM(T1.DRIN_TOTAL) AS DEUD_INFOCOM_TOT,
																SUM(T1.DRIN_PORVENCER) AS DEUD_INFOCOM_POR_VENC,
																SUM(T1.DRIN_NODEVENGAINTINV) AS DEUD_INFOCOM_NO_DEVENGA_INT_INV,
																SUM(T1.DRIN_VENCIDO) AS DEUD_INFOCOM_VCDO,
																SUM(T1.DRIN_DEMANDAJUDICIAL) AS DEUD_INFOCOM_DEM_JUD,
																SUM(T1.DRIN_CARTERACASTIGADA) AS DEUD_INFOCOM_CARTERA_CSTGDA,
																SUM(T1.DRIN_DIASVENCIDO) AS DEUD_INFOCOM_DIAS_VCDO
																FROM DATACRED.DATAMODEL_TRAMA_XML_DEUDA_REPORTADA_INFOCOM T1
																INNER JOIN
																(
																	SELECT MAX(DRIN_FECHACORTE) AS DRIN_FECHACORTE, DRIN_ID_TRAMAXML
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DEUDA_REPORTADA_INFOCOM T1
																	GROUP BY DRIN_ID_TRAMAXML
																) T2 ON T1.DRIN_ID_TRAMAXML = T2.DRIN_ID_TRAMAXML AND T1.DRIN_FECHACORTE = T2.DRIN_FECHACORTE	
																GROUP BY T1.DRIN_ID_TRAMAXML	
															), TEMP_DEUDA_TOTAL_TRES_SEGMENTOS AS
															(
																SELECT DTSE_ID_TRAMAXML,
																DTSE_PORVENCER AS DEUD_TOT_POR_VENC, 
																DTSE_NODEVENGAINT AS DEUD_TOT_NO_DEVENGA_INT,
																DTSE_VENCIDO AS DEUD_TOT_VCDO,
																DTSE_TOTAL AS DEUD_TOT,
																DTSE_DEMANDAJUDICIAL AS DEUD_TOT_DEM_JUD,
																DTSE_CARTERACASTIGADA AS DEUD_TOT_CARTERA_CSTGDA
																FROM DATACRED.DATAMODEL_TRAMA_XML_DEUDA_TOTAL_TRES_SEGMENTOS
																WHERE DTSE_TITULO IS NULL	
															), TEMP_CUOTA_ESTIMADA_MENSUAL_WEB AS 
															(
																SELECT CWEB_ID_TRAMAXML,
																CWEB_PAGO AS CUOTA_EST_M, 
																CWEB_NUMEROCREDITOSCOMERCIAL AS CREDITOS_COM, 
																CWEB_TOTALVENCIDO AS TOT_VCDO, 
																CWEB_TOTALDEMANDA AS TOT_DEM, 
																CWEB_TOTALCARTERA AS TOT_CARTERA, 
																CWEB_NUMEROCREDITOSIECE AS CREDITOS_IECE,
																CWEB_NUMEROOPERACIONESEXCLUIDAS AS OPS_EXCLUIDAS	
																FROM DATACRED.DATAMODEL_TRAMA_XML_CUOTA_ESTIMADA_MENSUAL_WEB	
															), TEMP_DEUDA_REPORTADA_RFR AS
															(	 
																SELECT T1.DREP_ID_TRAMAXML,
																SUM(T1.DREP_PORVENCER) AS DEUDA_RPTDO_RFR_POR_VENC, 
																SUM(T1.DREP_NODEVENGAINT) AS DEUDA_RPTDO_RFR_NO_DEVENGA_INT, 
																SUM(T1.DREP_VENCIDO) AS DEUDA_RPTDO_RFR_VCDO, 
																SUM(T1.DREP_DEMANDAJUDICIAL) AS DEUDA_RPTDO_RFR_DEM_JUD, 
																SUM(T1.DREP_CARTERACASTIGADA) AS DEUDA_RPTDO_RFR_CARTERA_CSTGDA, 
																SUM(T1.DREP_TOTAL) AS DEUDA_RPTDO_RFR_TOT, 
																SUM(T1.DREP_DIASVENCIDO) AS DEUDA_RPTDO_RFR_DIAS_VCDO, 
																SUM(T1.DREP_MAYORPLAZOVENCIDOINV) AS DEUDA_RPTDO_RFR_MAYOR_PLAZO_VCDO_INV, 
																SUM(T1.DREP_SALDOTOTALINV) AS DEUDA_RPTDO_RFR_SDO_TOT_INV
																FROM DATACRED.DATAMODEL_TRAMA_XML_DEUDA_REPORTADA_RFR T1
																INNER JOIN
																(
																	SELECT MAX(DREP_FECHACORTE) AS DREP_FECHACORTE, DREP_ID_TRAMAXML
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DEUDA_REPORTADA_RFR T1
																	GROUP BY DREP_ID_TRAMAXML
																) T2 ON T1.DREP_ID_TRAMAXML = T2.DREP_ID_TRAMAXML AND T1.DREP_FECHACORTE = T2.DREP_FECHACORTE	
																GROUP BY T1.DREP_ID_TRAMAXML	 
															), TEMP_DETALLE_DEUDA_REPORTADA_SBS AS
															(
																SELECT T3.*, NVL(T4.TC_ACTIVAS, 0) AS RPTDO_SBS_TC_ACTIVAS FROM
																(
																	SELECT T1.DSBS_ID_TRAMAXML,
																	MAX(T2.DSBS_FECHACORTE) AS DSBS_FECHACORTE,
																	SUM(DSBS_CUPO_MONTOORIGINAL) AS RPTDO_SBS_CUPO_MONTO_ORIG,
																	SUM(DSBS_TOTALVENCER) AS RPTDO_SBS_TOT_VENC,
																	SUM(DSBS_NDI) AS RPTDO_SBS_NDI,
																	SUM(DSBS_TOTALVENCIDO) AS RPTDO_SBS_TOT_VCDO,
																	SUM(DSBS_DEMANDA_JUDICIAL) AS RPTDO_SBS_DEM_JUD,
																	SUM(DSBS_CARTERA_CASTIGADA) AS RPTDO_SBS_CARTERA_CSTGDA,
																	SUM(DSBS_SALDODEUDA) AS RPTDO_SBS_SDO_DEUD,
																	SUM(DSBS_CUOTAMENSUAL) AS RPTDO_SBS_CUOTA_M
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_SBS T1
																	INNER JOIN
																	(
																		SELECT MAX(DSBS_FECHACORTE) AS DSBS_FECHACORTE, DSBS_ID_TRAMAXML, DSBS_TIPOCREDITO
																		FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_SBS T1
																		GROUP BY DSBS_ID_TRAMAXML, DSBS_TIPOCREDITO
																		HAVING DSBS_TIPOCREDITO IN ('Tarjeta', 'Consumo') -- Tarjeta, Consumo, Vivienda, Microcredito, Comercial
																	) T2 ON T1.DSBS_ID_TRAMAXML = T2.DSBS_ID_TRAMAXML AND T1.DSBS_FECHACORTE = T2.DSBS_FECHACORTE AND T1.DSBS_TIPOCREDITO = T2.DSBS_TIPOCREDITO	
																	GROUP BY T1.DSBS_ID_TRAMAXML
																) T3 LEFT JOIN
																(
																	SELECT DSBS_ID_TRAMAXML, COUNT(DSBS_TIPOCREDITO) AS TC_ACTIVAS, DSBS_FECHACORTE
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_SBS 
																	WHERE DSBS_TIPOCREDITO = 'Tarjeta'
																	GROUP BY DSBS_ID_TRAMAXML, DSBS_FECHACORTE
																	ORDER BY DSBS_FECHACORTE DESC  
																) T4 ON T3.DSBS_ID_TRAMAXML = T4.DSBS_ID_TRAMAXML AND T3.DSBS_FECHACORTE = T4.DSBS_FECHACORTE	
															), TEMP_DETALLE_DEUDA_REPORTADA_SICOM AS
															(
																SELECT T3.*, NVL(T4.TC_ACTIVAS, 0) AS RPTDO_SICOM_TC_ACTIVAS FROM
																(
																	SELECT T1.DDRS_ID_TRAMAXML,
																	MAX(T2.DDRS_FECHACORTE) AS DDRS_FECHACORTE,
																	SUM(DDRS_CUPO_MONTOORIGINAL) AS RPTDO_SICOM_CUPO_MONTO_ORIG,
																	SUM(DDRS_TOTALVENCER) AS RPTDO_SICOM_TOT_VENC,
																	SUM(DDRS_NDI) AS RPTDO_SICOM_NDI,
																	SUM(DDRS_TOTALVENCIDO) AS RPTDO_SICOM_TOT_VCDO,
																	SUM(DDRS_DEMANDA_JUDICIAL) AS RPTDO_SICOM_DEM_JUD,
																	SUM(DDRS_CARTERA_CASTIGADA) AS RPTDO_SICOM_CARTERA_CSTGDA,
																	SUM(DDRS_SALDODEUDA) AS RPTDO_SICOM_SDO_DEUD,
																	SUM(DDRS_CUOTAMENSUAL) AS RPTDO_SICOM_CUOTA_M
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DET_DEUDA_REPORTADA_SICOM  T1
																	INNER JOIN
																	(
																		SELECT MAX(DDRS_FECHACORTE) AS DDRS_FECHACORTE, DDRS_ID_TRAMAXML, DDRS_TIPOCREDITO
																		FROM DATACRED.DATAMODEL_TRAMA_XML_DET_DEUDA_REPORTADA_SICOM T1
																		GROUP BY DDRS_ID_TRAMAXML, DDRS_TIPOCREDITO
																		HAVING DDRS_TIPOCREDITO IN ('Tarjeta', 'Consumo') -- Tarjeta, Consumo, Vivienda, Microcredito, Comercial
																	) T2 ON T1.DDRS_ID_TRAMAXML = T2.DDRS_ID_TRAMAXML AND T1.DDRS_FECHACORTE = T2.DDRS_FECHACORTE AND T1.DDRS_TIPOCREDITO = T2.DDRS_TIPOCREDITO
																	GROUP BY T1.DDRS_ID_TRAMAXML
																) T3 LEFT JOIN
																(
																	SELECT DDRS_ID_TRAMAXML, COUNT(DDRS_TIPOCREDITO) AS TC_ACTIVAS, DDRS_FECHACORTE
																	FROM DATACRED.DATAMODEL_TRAMA_XML_DET_DEUDA_REPORTADA_SICOM 
																	WHERE DDRS_TIPOCREDITO = 'Tarjeta'
																	GROUP BY DDRS_ID_TRAMAXML, DDRS_FECHACORTE
																	ORDER BY DDRS_FECHACORTE DESC  
																) T4 ON T3.DDRS_ID_TRAMAXML = T4.DDRS_ID_TRAMAXML AND T3.DDRS_FECHACORTE = T4.DDRS_FECHACORTE		
															)

															SELECT
															T1.COD_SOCIO, T1.CODIGO_EQUIFAX,
															T3.ACTUAL_OPS_POR_VENC, T3.ACTUAL_SDOS_POR_VENC, T3.M1_M3_OPS_POR_VENC, T3.M1_M3_SDOS_POR_VENC, T3.M3_M6_OPS_POR_VENC, 
															T3.M3_M6_SDOS_POR_VENC, T3.M6_M12_OPS_POR_VENC, T3.M6_M12_SDOS_POR_VENC, T3.MAS_M12_OPS_POR_VENC, T3.MAS_M12_SDOS_POR_VENC,
															T4.ACTUAL_ACRS, T4.M6_ACRS, T4.M12_ACRS,
															T5.ACTUAL_CUOTA_EST_MENS, T5.M6_CUOTA_EST_MENS, T5.M12_CUOTA_EST_MENS, T5.M6F_CUOTA_EST_MENS, T5.M12F_CUOTA_EST_MENS,
															T6.ACTUAL_ENDTO_COM, T6.M6_ENDTO_COM, T6.M12_ENDTO_COM,
															T7.ACTUAL_ENDTO_FIN, T7.M6_ENDTO_FIN, T7.M12_ENDTO_FIN,
															T8.ACTUAL_SDO_VCDO_COM, T8.M6_SDO_VCDO_COM, T8.M12_SDO_VCDO_COM,
															T9.ACTUAL_SDO_VCDO_FIN, T9.M6_SDO_VCDO_FIN, T9.M12_SDO_VCDO_FIN,
															T10.SRI_ESTADO_C, T10.SRI_CLASE_C, T10.SRI_FECHA_INICIO_ACTS, T10.SRI_FECHA_SUSP_DEF, T10.SRI_ESTABLECIMIENTOS, T10.SRI_OBLG,
															T11.DEM_JUD_MONTO, T11.CARTERA_CSTGDA_MONTO, T11.VCDO_MONTO, T11.DEM_JUD_NRO, T11.CARTERA_CSTGDA_NRO, T11.VCDO_NRO,
															T12.TIPO_DOC,
															T13.RPTDO_RFR_SDO_SIN_VCTO, T13.RPTDO_RFR_NO_DEVENGA_INT, T13.RPTDO_RFR_VCDO, T13.RPTDO_RFR_DEM_JUD, 
															T13.RPTDO_RFR_CARTERA_CSTGDA, T13.RPTDO_RFR_SDO_DEUD, T13.RPTDO_RFR_CUOTA_MENSUAL,
															T14.FECHA_INICIO_HIST_CRED,
															T15.MAYOR_PLAZO_VCDO_M36, T15.MAYOR_VAL_VCDO_M36, T15.ENDTO_PROM_M36,
															T16.MAYOR_PLAZO_VCDO_M6, T16.MAYOR_VAL_VCDO_M6, T16.ENDTO_PROM_M6,
															T17.EDUC_SDO_DEUD, T17.EDUC_DEM_JUD, T17.EDUC_CARTERA_CSTGDA,
															T18.ESTR_VCTO_POR_VENC, T18.ESTR_VCTO_VCDO, T18.ESTR_VCTO_NO_DEVENGA_INT,
															T18.ESTR_VCTO_SDO_DEUD, T18.ESTR_VCTO_DEM_JUD, T18.ESTR_VCTO_CARTERA_CSTGDA,
															T19.DEUD_HIST_POR_VENC, T19.DEUD_HIST_NO_DEVENGA_INT, T19.DEUD_HIST_VCDO_M0_M1, T19.DEUD_HIST_VCDO_M1_M2,
															T19.DEUD_HIST_VCDO_M2_M3, T19.DEUD_HIST_VCDO_M3_M6, T19.DEUD_HIST_VCDO_M6_M9, T19.DEUD_HIST_VCDO_M9_M12,
															T19.DEUD_HIST_VCDO_M12_M24, T19.DEUD_HIST_VCDO_MAS_M24, T19.DEUD_HIST_VCDO_MAS_M36, 
															T19.DEUD_HIST_DEM_JUD, T19.DEUD_HIST_CART_CSTGDA, T19.DEUD_HIST_SALDO_DEUDA,
															T20.DET_VCDO_M0_M1, T20.DET_VCDO_M1_M2, T20.DET_VCDO_M2_M3, T20.DET_VCDO_M3_M6, T20.DET_VCDO_M6_M9, 
															T20.DET_VCDO_M9_M12, T20.DET_VCDO_M24_M36, T20.DET_VCDO_MAS_M36, T20.DET_VCDO_DEM_JUD, 
															T20.DET_VCDO_CARTERA_CSTGDA, T20.DET_VCDO_NO_DEVENGA_INTS_INV, T20.DET_VCDO_TOT_VCDO_INV,
															T21.SDOS_POR_VENC_SIS_FIN_TOT, T21.SDOS_POR_VENC_SIS_FIN_M0_M1, T21.SDOS_POR_VENC_SIS_FIN_M1_M3,
															T21.SDOS_POR_VENC_SIS_FIN_M3_M6, T21.SDOS_POR_VENC_SIS_FIN_M6_M12, T21.SDOS_POR_VENC_SIS_FIN_MAS_M12,
															T22.DEUD_INFOCOM_TOT, T22.DEUD_INFOCOM_POR_VENC, T22.DEUD_INFOCOM_NO_DEVENGA_INT_INV, T22.DEUD_INFOCOM_VCDO, 
															T22.DEUD_INFOCOM_DEM_JUD, T22.DEUD_INFOCOM_CARTERA_CSTGDA, T22.DEUD_INFOCOM_DIAS_VCDO,
															T23.DEUD_TOT_POR_VENC, T23.DEUD_TOT_NO_DEVENGA_INT, T23.DEUD_TOT_VCDO, T23.DEUD_TOT, T23.DEUD_TOT_DEM_JUD, T23.DEUD_TOT_CARTERA_CSTGDA,
															T24.CUOTA_EST_M, T24.CREDITOS_COM, T24.TOT_VCDO, T24.TOT_DEM, T24.TOT_CARTERA, T24.CREDITOS_IECE, T24.OPS_EXCLUIDAS,
															T25.DEUDA_RPTDO_RFR_POR_VENC, T25.DEUDA_RPTDO_RFR_NO_DEVENGA_INT, T25.DEUDA_RPTDO_RFR_VCDO, T25.DEUDA_RPTDO_RFR_DEM_JUD, T25.DEUDA_RPTDO_RFR_CARTERA_CSTGDA,
															T25.DEUDA_RPTDO_RFR_TOT, T25.DEUDA_RPTDO_RFR_DIAS_VCDO, T25.DEUDA_RPTDO_RFR_MAYOR_PLAZO_VCDO_INV, T25.DEUDA_RPTDO_RFR_SDO_TOT_INV,
															T26.RPTDO_SBS_CUPO_MONTO_ORIG, T26.RPTDO_SBS_TOT_VENC, T26.RPTDO_SBS_NDI, T26.RPTDO_SBS_TOT_VCDO, 
															T26.RPTDO_SBS_DEM_JUD, T26.RPTDO_SBS_CARTERA_CSTGDA, T26.RPTDO_SBS_SDO_DEUD, T26.RPTDO_SBS_CUOTA_M,
															T27.RPTDO_SICOM_CUPO_MONTO_ORIG, T27.RPTDO_SICOM_TOT_VENC, T27.RPTDO_SICOM_NDI, T27.RPTDO_SICOM_TOT_VCDO, 
															T27.RPTDO_SICOM_DEM_JUD, T27.RPTDO_SICOM_CARTERA_CSTGDA, T27.RPTDO_SICOM_SDO_DEUD, T27.RPTDO_SICOM_CUOTA_M,

															NVL(T13.RPTDO_RFR_TC_ACTIVAS, 0) + NVL(T26.RPTDO_SBS_TC_ACTIVAS, 0) + NVL(T27.RPTDO_SICOM_TC_ACTIVAS, 0) AS TC_ACTIVAS

															FROM TEMP_CONSULTA T1
															INNER JOIN TEMP_XML_REPORTE_360 T2 ON T1.ID_CONSULTA = T2.ID_CONSULTA
															LEFT JOIN TEMP_SALDOS_POR_VENCER T3 ON T2.ID_TRAMA_XML = T3.ASPV_ID_TRAMAXML
															LEFT JOIN TEMP_ACREDOR T4 ON T2.ID_TRAMA_XML = T4.HACR_ID_TRAMAXML
															LEFT JOIN TEMP_CUOTA_ESTIMADA T5 ON T2.ID_TRAMA_XML = T5.HCES_ID_TRAMAXML
															LEFT JOIN TEMP_ENDEUDAMIENTO_COMERCIAL T6 ON T2.ID_TRAMA_XML = T6.ECOM_ID_TRAMAXML
															LEFT JOIN TEMP_ENDEUDAMIENTO_FINANCIERO T7 ON T2.ID_TRAMA_XML = T7.EFIN_ID_TRAMAXML
															LEFT JOIN TEMP_VENCIDO_COMERCIAL T8 ON T2.ID_TRAMA_XML = T8.VCOM_ID_TRAMAXML
															LEFT JOIN TEMP_VENCIDO_FINANCIERO T9 ON T2.ID_TRAMA_XML = T9.VFIN_ID_TRAMAXML
															LEFT JOIN TEMP_INFORMACION_SRI T10 ON T2.ID_TRAMA_XML = T10.ISRI_ID_TRAMAXML
															LEFT JOIN TEMP_RESUMEN_INFORME T11 ON T2.ID_TRAMA_XML = T11.DRIN_ID_TRAMAXML
															LEFT JOIN TEMP_IDENTIFICACION T12 ON T2.ID_TRAMA_XML = T12.ICON_ID_TRAMAXML
															LEFT JOIN TEMP_DETALLE_DEUDA_REPORTADA_RFR T13 ON T2.ID_TRAMA_XML = T13.DRFR_ID_TRAMAXML
															LEFT JOIN TEMP_HISTORIAL_CREDITICIO T14 ON T2.ID_TRAMA_XML = T14.HCRE_ID_TRAMAXML
															LEFT JOIN TEMP_PERFIL_RIESGO_M36 T15 ON T2.ID_TRAMA_XML = T15.PRIE_ID_TRAMAXML
															LEFT JOIN TEMP_PERFIL_RIESGO_M6 T16 ON T2.ID_TRAMA_XML = T16.PRDI_ID_TRAMAXML
															LEFT JOIN TEMP_ENDEUDAMIENTO_EDUCATIVO T17 ON T2.ID_TRAMA_XML = T17.DEED_ID_TRAMAXML
															LEFT JOIN TEMP_ESTRUCTURA_VENCIMIENTO T18 ON T2.ID_TRAMA_XML = T18.CEVE_ID_TRAMAXML
															LEFT JOIN TEMP_DEUDA_HISTORICA T19 ON T2.ID_TRAMA_XML = T19.RDHI_ID_TRAMAXML
															LEFT JOIN TEMP_ANALISIS_DETALLE_VENCIDO T20 ON T2.ID_TRAMA_XML = T20.ADVE_ID_TRAMAXML
															LEFT JOIN TEMP_SALDO_POR_VENCER_SIS_FIN T21 ON T2.ID_TRAMA_XML = T21.SVSF_ID_TRAMAXML
															LEFT JOIN TEMP_DEUDA_REPORTADA_INFOCOM T22 ON T2.ID_TRAMA_XML = T22.DRIN_ID_TRAMAXML
															LEFT JOIN TEMP_DEUDA_TOTAL_TRES_SEGMENTOS T23 ON T2.ID_TRAMA_XML = T23.DTSE_ID_TRAMAXML
															LEFT JOIN TEMP_CUOTA_ESTIMADA_MENSUAL_WEB T24 ON T2.ID_TRAMA_XML = T24.CWEB_ID_TRAMAXML
															LEFT JOIN TEMP_DEUDA_REPORTADA_RFR T25 ON T2.ID_TRAMA_XML = T25.DREP_ID_TRAMAXML
															LEFT JOIN TEMP_DETALLE_DEUDA_REPORTADA_SBS T26 ON T2.ID_TRAMA_XML = T26.DSBS_ID_TRAMAXML
															LEFT JOIN TEMP_DETALLE_DEUDA_REPORTADA_SICOM T27 ON T2.ID_TRAMA_XML = T27.DDRS_ID_TRAMAXML";

        public static string SQL_MODELOTC_MONTO = @"WITH TEMP_CONSULTA AS 
													(
														SELECT MAX(CCON_ID_CONSULTA) AS ID_CONSULTA, MAX(CCON_CODIGOSOCIO) AS COD_SOCIO
														FROM DATACRED.DATAMODEL_CAB_CONSULTA
														GROUP BY CCON_NUMERO_IDENTIFICACION 
														HAVING CCON_NUMERO_IDENTIFICACION = :CEDULA --'1104811417'
													--	HAVING MAX(CCON_CODIGOSOCIO) = 33966	
													), TEMP_XML_REPORTE_360 AS 
													(
														SELECT MAX(TXML_ID_TRAMAXML) AS ID_TRAMA_XML, MAX(TXML_ID_CONSULTA) AS ID_CONSULTA
														FROM DATACRED.DATAMODEL_CAB_CONSULTA_TRAMA_XML
														WHERE TXML_METODO = 'ObtenerReporte360'
														GROUP BY TXML_NUMERO_IDENTIFICACION 
													), TEMP_FACTORES AS
													(
														SELECT SCV4_ID_TRAMAXML,
														SCV4_CUPOTARJETACREDITO AS CUPO_MAX_TC
														FROM DATACRED.DATAMODEL_TRAMA_XML_FACTORES_INFLUYEN_SCOREV4 T1
														INNER JOIN
														(
															SELECT MAX(SCV4_ID) AS SCV4_ID
															FROM DATACRED.DATAMODEL_TRAMA_XML_FACTORES_INFLUYEN_SCOREV4
															GROUP BY SCV4_ID_TRAMAXML
														) T2 ON T1.SCV4_ID = T2.SCV4_ID
													), TEMP_DETALLE_DEUDA_REPORTADA_RFR AS 
													(
														SELECT T3.*, NVL(T4.TC_ACTIVAS, 0) AS RPTDO_RFR_TC_ACTIVAS FROM
														(
															SELECT T1.DRFR_ID_TRAMAXML,			
															MAX(T2.DRFR_FECHACORTE) AS DRFR_FECHACORTE
															FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_RFR T1
															INNER JOIN 
															(
																SELECT MAX(DRFR_FECHACORTE) AS DRFR_FECHACORTE, DRFR_ID_TRAMAXML, DRFR_TIPOCREDITO
																FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_RFR
																GROUP BY DRFR_ID_TRAMAXML, DRFR_TIPOCREDITO
																HAVING DRFR_TIPOCREDITO IN ('Tarjeta', 'Consumo') -- Tarjeta, Consumo, Vivienda, Microcredito, Comercial
															) T2 ON T1.DRFR_ID_TRAMAXML = T2.DRFR_ID_TRAMAXML AND T1.DRFR_FECHACORTE = T2.DRFR_FECHACORTE AND T1.DRFR_TIPOCREDITO = T2.DRFR_TIPOCREDITO
															GROUP BY T1.DRFR_ID_TRAMAXML
														) T3 LEFT JOIN
														(
															SELECT DRFR_ID_TRAMAXML, COUNT(DRFR_TIPOCREDITO) AS TC_ACTIVAS, DRFR_FECHACORTE
															FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_RFR 
															WHERE DRFR_TIPOCREDITO = 'Tarjeta'
															GROUP BY DRFR_ID_TRAMAXML, DRFR_FECHACORTE
															ORDER BY DRFR_FECHACORTE DESC  
														) T4 ON T3.DRFR_ID_TRAMAXML = T4.DRFR_ID_TRAMAXML AND T3.DRFR_FECHACORTE = T4.DRFR_FECHACORTE	
													), TEMP_DETALLE_DEUDA_REPORTADA_SBS AS
													(
														SELECT T3.*, NVL(T4.TC_ACTIVAS, 0) AS RPTDO_SBS_TC_ACTIVAS FROM
														(
															SELECT T1.DSBS_ID_TRAMAXML,
															MAX(T2.DSBS_FECHACORTE) AS DSBS_FECHACORTE
															FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_SBS T1
															INNER JOIN
															(
																SELECT MAX(DSBS_FECHACORTE) AS DSBS_FECHACORTE, DSBS_ID_TRAMAXML, DSBS_TIPOCREDITO
																FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_SBS T1
																GROUP BY DSBS_ID_TRAMAXML, DSBS_TIPOCREDITO
																HAVING DSBS_TIPOCREDITO IN ('Tarjeta', 'Consumo') -- Tarjeta, Consumo, Vivienda, Microcredito, Comercial
															) T2 ON T1.DSBS_ID_TRAMAXML = T2.DSBS_ID_TRAMAXML AND T1.DSBS_FECHACORTE = T2.DSBS_FECHACORTE AND T1.DSBS_TIPOCREDITO = T2.DSBS_TIPOCREDITO	
															GROUP BY T1.DSBS_ID_TRAMAXML
														) T3 LEFT JOIN
														(
															SELECT DSBS_ID_TRAMAXML, COUNT(DSBS_TIPOCREDITO) AS TC_ACTIVAS, DSBS_FECHACORTE
															FROM DATACRED.DATAMODEL_TRAMA_XML_DETALLE_DEUDA_REPORTADA_SBS 
															WHERE DSBS_TIPOCREDITO = 'Tarjeta'
															GROUP BY DSBS_ID_TRAMAXML, DSBS_FECHACORTE
															ORDER BY DSBS_FECHACORTE DESC  
														) T4 ON T3.DSBS_ID_TRAMAXML = T4.DSBS_ID_TRAMAXML AND T3.DSBS_FECHACORTE = T4.DSBS_FECHACORTE	
													), TEMP_DETALLE_DEUDA_REPORTADA_SICOM AS
													(
														SELECT T3.*, NVL(T4.TC_ACTIVAS, 0) AS RPTDO_SICOM_TC_ACTIVAS FROM
														(
															SELECT T1.DDRS_ID_TRAMAXML,
															MAX(T2.DDRS_FECHACORTE) AS DDRS_FECHACORTE
															FROM DATACRED.DATAMODEL_TRAMA_XML_DET_DEUDA_REPORTADA_SICOM  T1
															INNER JOIN
															(
																SELECT MAX(DDRS_FECHACORTE) AS DDRS_FECHACORTE, DDRS_ID_TRAMAXML, DDRS_TIPOCREDITO
																FROM DATACRED.DATAMODEL_TRAMA_XML_DET_DEUDA_REPORTADA_SICOM T1
																GROUP BY DDRS_ID_TRAMAXML, DDRS_TIPOCREDITO
																HAVING DDRS_TIPOCREDITO IN ('Tarjeta', 'Consumo') -- Tarjeta, Consumo, Vivienda, Microcredito, Comercial
															) T2 ON T1.DDRS_ID_TRAMAXML = T2.DDRS_ID_TRAMAXML AND T1.DDRS_FECHACORTE = T2.DDRS_FECHACORTE AND T1.DDRS_TIPOCREDITO = T2.DDRS_TIPOCREDITO
															GROUP BY T1.DDRS_ID_TRAMAXML
														) T3 LEFT JOIN
														(
															SELECT DDRS_ID_TRAMAXML, COUNT(DDRS_TIPOCREDITO) AS TC_ACTIVAS, DDRS_FECHACORTE
															FROM DATACRED.DATAMODEL_TRAMA_XML_DET_DEUDA_REPORTADA_SICOM 
															WHERE DDRS_TIPOCREDITO = 'Tarjeta'
															GROUP BY DDRS_ID_TRAMAXML, DDRS_FECHACORTE
															ORDER BY DDRS_FECHACORTE DESC  
														) T4 ON T3.DDRS_ID_TRAMAXML = T4.DDRS_ID_TRAMAXML AND T3.DDRS_FECHACORTE = T4.DDRS_FECHACORTE		
													)


													SELECT
													T1.COD_SOCIO, T3.CUPO_MAX_TC,
													NVL(T4.RPTDO_RFR_TC_ACTIVAS, 0) + NVL(T5.RPTDO_SBS_TC_ACTIVAS, 0) + NVL(T6.RPTDO_SICOM_TC_ACTIVAS, 0) AS TC_ACTIVAS
													FROM TEMP_CONSULTA T1
													INNER JOIN TEMP_XML_REPORTE_360 T2 ON T1.ID_CONSULTA = T2.ID_CONSULTA
													LEFT JOIN TEMP_FACTORES T3 ON T2.ID_TRAMA_XML = T3.SCV4_ID_TRAMAXML
													LEFT JOIN TEMP_DETALLE_DEUDA_REPORTADA_RFR T4 ON T2.ID_TRAMA_XML = T4.DRFR_ID_TRAMAXML
													LEFT JOIN TEMP_DETALLE_DEUDA_REPORTADA_SBS T5 ON T2.ID_TRAMA_XML = T5.DSBS_ID_TRAMAXML
													LEFT JOIN TEMP_DETALLE_DEUDA_REPORTADA_SICOM T6 ON T2.ID_TRAMA_XML = T6.DDRS_ID_TRAMAXML
													";

        public static string SQL_MODELOTC_RIESGOS = @"WITH aux_1 AS (
														SELECT 
														max(fecha_genera) AS fecha
														FROM ANALISIS.ML_DIM_RIESGO_AGENCIA 
														),  aux_2 as(
														SELECT CODIGO_PERSONA,
															   CODIGO_CIUDAD,
															   codigo_residencia
														FROM (
														  SELECT CODIGO_PERSONA,
															   LPAD(CODIGO_PAIS,2,0)||LPAD(CODIGO_PROVINCIA,2,0)||LPAD(CODIGO_CIUDAD,2,0) as CODIGO_CIUDAD,
															   --CODIGO_PAIS||CODIGO_PROVINCIA||CODIGO_CIUDAD as CODIGO_CIUDAD,
															   CODIGO_ALTERNO as codigo_residencia
														  FROM VIMACOOP.PERS_DIRECCIONES sd
														  LEFT JOIN VIMACOOP.SIFV_TIPOS_RESIDENCIAS tr ON
														  sd.CODIGO_TIPO_RESIDENCIA = tr.codigo
														)), aux_3 as(
														SELECT 
														--t1.MCLI_NUMERO_ID CEDULA
														t1.CODIGO_PERSONA,
														(SELECT ss.CODIGO_AGENCIA
														 FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO (T1.CODIGO_PERSONA))ss
														 )  CODIGO_SUCURSAL,
														LPAD(t3.CODIGO_PAIS_NACIMIENTO,2,0)||LPAD(t3.CODIGO_PROVINCIA_NACIMIENTO,2,0)||LPAD(t3.CODIGO_CIUDAD_NACIMIENTO,2,0) AS ciudad_naci,
														t2.CODIGO_CIUDAD AS ciudad_resi,
														TRUNC(MONTHS_BETWEEN(SYSDATE, t3.FECHA_NACIMIENTO) / 12) edad,
														( select codigo_actividad
														   from vimacoop.pers_fuentes_ingreso
														   where codigo_persona = t3.codigo_persona
														   and numero_registro in (select max(numero_registro) 
																					from vimacoop.pers_fuentes_ingreso
																				   where codigo_persona = t3.codigo_persona and principal=1 )
														   and principal = 1 and estado = 1 
														) as codigo_ocupacion,
														t3.codigo_nivel_instruccion as CODIGO_INSTRUCCION,
														t2.codigo_residencia,
														T3.codigo_profesion
														FROM VIMACOOP.PERS_PERSONAS t1 
														LEFT JOIN aux_2 t2 ON t1.CODIGO_PERSONA=t2.CODIGO_PERSONA
														LEFT JOIN VIMACOOP.PERS_PERSONAS_NATURALES t3 ON t1.CODIGO_PERSONA=t3.CODIGO_PERSONA
														--WHERE t1.CODIGO_PERSONA='252350'
														WHERE t1.numero_identificacion= :CEDULA
														)
														SELECT 
														t1.CODIGO_PERSONA AS COD_SOCIO,
														t2.RIESGO_REP riesgo_agencia_rep,
														t2.RIESGO_INT riesgo_agencia_int,
														t3.RIESGO_REP riesgo_ciudad_naci_rep,
														t3.RIESGO_INT riesgo_ciudad_naci_int,
														t4.RIESGO_REP riesgo_ciudad_resi_rep,
														t4.RIESGO_INT riesgo_ciudad_resi_int,
														t5.RIESGO_REP riesgo_edad_rep,
														t5.RIESGO_INT riesgo_edad_int,
														t6.RIESGO_REP riesgo_ocupacion_rep,
														t6.RIESGO_INT riesgo_ocupacion_int,
														t7.RIESGO_REP riesgo_instruccion_rep,
														t7.RIESGO_INT riesgo_instruccion_int,
														t8.RIESGO_REP riesgo_vivienda_rep,
														t8.RIESGO_INT riesgo_viviendo_int,
														t9.RIESGO_REP riesgo_profesion_rep,
														t9.RIESGO_INT riesgo_profesion_int,
														t10.COSECHA_6_RIESGO30 riesgo_cosecha_6_int,
														t10.COSECHA_12_RIESGO30 riesgo_cosecha_12_int,
														t11.COSECHA_6_RIESGO_REP riesgo_cosecha_6_rep,
														t11.COSECHA_12_RIESGO_REP riesgo_cosecha_12_rep
														FROM aux_3 t1
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_AGENCIA t2
														ON t1.CODIGO_SUCURSAL=t2.CODIGO_SUCURSAL
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_CIUDAD_NACIMIENTO t3
														ON t1.CIUDAD_NACI=t3.ID_CIUDAD AND t2.FECHA_GENERA=t3.FECHA_GENERA
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_CIUDAD_RESIDENCIA t4
														ON t1.CIUDAD_RESI=t4.ID_CIUDAD AND t2.FECHA_GENERA=t4.FECHA_GENERA
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_EDAD t5
														ON t1.EDAD=t5.EDAD_ACTUAL AND t2.FECHA_GENERA=t5.FECHA_GENERA
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_OCUPACION t6
														ON t1.CODIGO_OCUPACION=t6.COD_ACTIVIDAD_PRINCIPAL AND t2.FECHA_GENERA=t6.FECHA_GENERA
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_TIPO_INSTRUCCION t7
														ON t1.CODIGO_INSTRUCCION=t7.CODIGO_INSTRUCCION AND t2.FECHA_GENERA=t7.FECHA_GENERA
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_TIPO_VIVIENDA t8
														ON t1.CODIGO_RESIDENCIA=t8.TIPO_VIVIENDA AND t2.FECHA_GENERA=t8.FECHA_GENERA
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_PROFESION t9
														ON t1.CODIGO_PROFESION=t9.CODIGO_PROFESION AND t2.FECHA_GENERA=t9.FECHA_GENERA
														LEFT JOIN ANALISIS.ml_dim_riesgo_cosechas_30 t10
														ON t1.codigo_sucursal=t10.CODIGO_SUCURSAL AND t2.FECHA_CORTE=t10.FECHA_CORTE
														LEFT JOIN ANALISIS.ML_DIM_RIESGO_COSECHAS_REP t11
														ON t1.codigo_sucursal=t11.CODIGO_SUCURSAL AND t2.FECHA_CORTE=t11.FECHA_CORTE";

        public static string SQL_PRODUCTO_MODELO = @"select * from coopcrea.analisis_reglas_productos where codigo_producto = :CODIGO_PRODUCTO and estado = 'A'";

        public static string SQL_DIAS_MORA_CREDITOS = @"SELECT
                                                            nvl(MAX(diasmoracal), 0) dias_mora
                                                        FROM
                                                            cred_tabla_amortiza_variable
                                                        WHERE
                                                                numero_credito = :NUMERO_CREDITO
                                                            AND ordencal = :CUOTA";

        public static string SQL_VERIFICA_CONSULTAS_MODELO = @"SELECT
                                                                    COUNT(*) consultas
                                                                FROM
                                                                    (
                                                                        SELECT
                                                                            sm.*,
                                                                            (
                                                                                SELECT
                                                                                    trunc(sysdate, 'MM')
                                                                                FROM
                                                                                    dual
                                                                            ) first_day,
                                                                            (
                                                                                SELECT
                                                                                    last_day(trunc(sysdate))
                                                                                FROM
                                                                                    dual
                                                                            ) last_day
                                                                        FROM
                                                                            coopcrea.tc_resultado_modelo sm
                                                                        WHERE
                                                                                sm.codigo_socio = :codigo_socio
                                                                            /*AND sm.codigo_socio NOT IN (
                                                                                SELECT
                                                                                    codigo_socio
                                                                                FROM
                                                                                    coopcrea.tc_solicitud_tc ts
                                                                                WHERE
                                                                                        ts.codigo_socio = sm.codigo_socio
                                                                                    AND ts.codigo_empresa = :codigo_empresa
                                                                            )*/
                                                                            AND (sm.veredicto = 0 AND sm.veredicto_reglas_negocio = 0 AND sm.codigo_socio = :codigo_socio) OR 
                                                                            (sm.veredicto = 1 AND sm.veredicto_reglas_negocio = 0 AND sm.codigo_socio = :codigo_socio)
                                                                            AND sm.id_consulta = (select max(id_consulta) from coopcrea.tc_resultado_modelo where codigo_socio = sm.codigo_socio)
                                                                    ) a
                                                                WHERE
                                                                    a.fecha_registro BETWEEN a.first_day AND a.last_day";

        public static string SQL_TOTAL_TARJETAS_USADAS = @"SELECT 
                                                                COUNT(tar.porcentajeusotarjeta) as total_tarjetas
                                                            FROM COOPCREA.EQ360_CABECERA_CONSULTAS cab 
                                                            INNER JOIN COOPCREA.EQ360_CALI_DETALLE_TARJETAS tar ON
                                                            tar.ID_CODIGO_CONSULTA  = cab.ID_CODIGO_CONSULTA 
                                                            WHERE cab.ID_CODIGO_CONSULTA = (SELECT MAX(ID_CODIGO_CONSULTA) FROM coopcrea.EQ360_CABECERA_CONSULTAS WHERE NUMERO_ID_CONSULTADA = cab.NUMERO_ID_CONSULTADA)
                                                            AND cab.NUMERO_ID_CONSULTADA  = :CEDULA
                                                            AND tar.cupo <> 0 
                                                            AND tar.porcentajeusotarjeta <> 0
                                                            GROUP BY tar.id_codigo_consulta";

        public static string SQL_UPDATE_RESULTADO_MODELO_TC = @"UPDATE coopcrea.tc_resultado_modelo rm
																SET
																	rm.veredicto_reglas_negocio = :veredicto
																WHERE
																		rm.codigo_socio = :codigo_socio
																	AND trunc(rm.fecha_registro) = trunc(sysdate)
																	AND rm.codigo_equifax = (
																		SELECT
																			MAX(ccon_codigo_equifax)
																		FROM
																			datacred.datamodel_cab_consulta
																		WHERE
																			ccon_numero_identificacion = :cedula
																	)
																	AND id_resultado = (
																		SELECT
																			MAX(id_resultado)
																		FROM
																			coopcrea.tc_resultado_modelo
																		WHERE
																			codigo_socio = :codigo_socio
																	)";

        public static string SQL_CALCULO_RCI_SOCIO = @"SELECT
															round(b.cuota_mensual / b.ingresos, 1) AS rci
														FROM
															(
																SELECT
																	nvl(a.sueldo_rol, 0) + ( nvl(a.pensiones, 0) + nvl(a.otros, 0) ) AS ingresos,
																	nvl(a.gasto_interno, 0) + nvl(a.cuota_estimada, 0)               AS cuota_mensual
																FROM
																	(
																		SELECT
																			(
																				SELECT
																					SUM(nvl(valor, 0))
																				FROM
																					coopcrea.socios_ingresos_egresos_cred
																				WHERE
																						codigo_socio = :codigo_socio
																					AND codigo_moneda = 1
																					AND tipo = 'E'
																					AND codigo = 5.12
																					AND codigo_empresa = :codigo_empresa
																			) AS gasto_interno,
																			(
																				SELECT
																					SUM(nvl(valor, 0))
																				FROM
																					coopcrea.socios_ingresos_egresos_cred
																				WHERE
																						codigo_socio = :codigo_socio
																					AND codigo_moneda = 1
																					AND tipo = 'I'
																					AND codigo = 4.01
																					AND codigo_empresa = :codigo_empresa
																			) AS sueldo_rol,
																			(
																				SELECT
																					SUM(nvl(valor, 0))
																				FROM
																					coopcrea.socios_ingresos_egresos_cred
																				WHERE
																						codigo_socio = :codigo_socio
																					AND codigo_moneda = 1
																					AND tipo = 'I'
																					AND codigo = 4.05
																					AND codigo_empresa = :codigo_empresa
																			) AS pensiones,
																			(
																				SELECT
																					SUM(nvl(valor, 0))
																				FROM
																					coopcrea.socios_ingresos_egresos_cred
																				WHERE
																						codigo_socio = :codigo_socio
																					AND codigo_moneda = 1
																					AND tipo = 'I'
																					AND codigo = 4.09
																					AND codigo_empresa = :codigo_empresa
																			) AS otros,
																			(
																				SELECT
																					b.hces_cuotamensual
																				FROM
																						 datacred.datamodel_cab_consulta_trama_xml a
																					INNER JOIN datacred.datamodel_trama_xml_historico_cuota_estimada b ON b.hces_id_tramaxml = a.txml_id_tramaxml
																																						  AND b.hces_retroactivo = 'Actual'
																				WHERE
																						a.txml_numero_identificacion = :cedula
																					AND a.txml_metodo = 'ObtenerReporte360'
																					AND a.txml_id_tramaxml = (
																						SELECT
																							MAX(txml_id_tramaxml)
																						FROM
																							datacred.datamodel_cab_consulta_trama_xml a
																						WHERE
																								a.txml_numero_identificacion = b.hces_numero_identificacion
																							AND a.txml_metodo = 'ObtenerReporte360'
																						GROUP BY
																							a.txml_numero_identificacion
																					)
																			) cuota_estimada
																		FROM
																			dual
																	) a
															) b";

        public static string SQL_SEGURO_PENDIENTE = @"SELECT COUNT(*) total
													FROM COOPCREA.TC_SEGURO_DESGRAVAMEN sd 
													WHERE sd.Segd_Estado_Aceptacion = 'D'
													AND sd.segd_codigo_socio = :codigo_socio";

        public static string SQL_INSERT_SOLICITUD_MODELO = @"INSERT INTO coopcrea.tc_solicitud_modelo (
																tsolm_codigo_socio,
																tsolm_codigo_empresa,
																tsolm_estado,
																tsolm_fecha_solicitud,
																tsolm_codigo_canal,
																tsolm_id_sucursal,
																tsolm_estado_solicitud,
																tsolm_tipo_solicitud
															) VALUES (
																:pn_codigo_socio,
																:pn_codigo_empresa,
																:pv_estado,
																 sysdate,
																:pn_codigo_canal,
																:pn_codigo_sucursal,
																:pn_estado_solicitud,
																:pn_tipo_solicitud
															)";

    }



}
