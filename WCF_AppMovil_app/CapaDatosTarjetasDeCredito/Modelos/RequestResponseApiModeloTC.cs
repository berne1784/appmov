using CapaDatosTarjetasDeCredito.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosTarjetasDeCredito.Modelos
{
    public class RequestResponseApiModeloTC
    {
        public List<RequestModeloTC> details { get; set; }
    }

    public class RequestModeloTC
    {
        public string ACTUAL_ACRS { get; set; }
        public string ACTUAL_CUOTA_EST_MENS { get; set; }
        public string ACTUAL_ENDTO_COM { get; set; }
        public string ACTUAL_ENDTO_FIN { get; set; }
        public string ACTUAL_OPS_POR_VENC { get; set; }
        public string ACTUAL_SDOS_POR_VENC { get; set; }
        public string ACTUAL_SDO_VCDO_COM { get; set; }
        public string ACTUAL_SDO_VCDO_FIN { get; set; }
        public string AGENCIA { get; set; }
        public string AGE_CIUDAD { get; set; }
        public string AGE_PROV { get; set; }
        public string CARTERA_CSTGDA_MONTO { get; set; }
        public string CARTERA_CSTGDA_NRO { get; set; }
        public string COSECHA_MORA_12M { get; set; }
        public string COSECHA_MORA_6M { get; set; }
        public string CREDITOS_COM { get; set; }
        public string CREDITOS_IECE { get; set; }
        public string CUOTA_EST_M { get; set; }
        public string DEM_JUD_MONTO { get; set; }
        public string DEM_JUD_NRO { get; set; }
        public string DET_VCDO_CARTERA_CSTGDA { get; set; }
        public string DET_VCDO_DEM_JUD { get; set; }
        public string DET_VCDO_M0_M1 { get; set; }
        public string DET_VCDO_M1_M2 { get; set; }
        public string DET_VCDO_M24_M36 { get; set; }
        public string DET_VCDO_M2_M3 { get; set; }
        public string DET_VCDO_M3_M6 { get; set; }
        public string DET_VCDO_M6_M9 { get; set; }
        public string DET_VCDO_M9_M12 { get; set; }
        public string DET_VCDO_MAS_M36 { get; set; }
        public string DET_VCDO_NO_DEVENGA_INTS_INV { get; set; }
        public string DET_VCDO_TOT_VCDO_INV { get; set; }
        public string DEUDA_RPTDO_RFR_CARTERA_CSTGDA { get; set; }
        public string DEUDA_RPTDO_RFR_DEM_JUD { get; set; }
        public string DEUDA_RPTDO_RFR_DIAS_VCDO { get; set; }
        public string DEUDA_RPTDO_RFR_MAYOR_PLAZO_VCDO_INV { get; set; }
        public string DEUDA_RPTDO_RFR_NO_DEVENGA_INT { get; set; }
        public string DEUDA_RPTDO_RFR_POR_VENC { get; set; }
        public string DEUDA_RPTDO_RFR_SDO_TOT_INV { get; set; }
        public string DEUDA_RPTDO_RFR_TOT { get; set; }
        public string DEUDA_RPTDO_RFR_VCDO { get; set; }
        public string RPTDO_SBS_CARTERA_CSTGDA { get; set; }
        public string RPTDO_SBS_CUOTA_M { get; set; }
        public string RPTDO_SBS_CUPO_MONTO_ORIG { get; set; }
        public string RPTDO_SBS_DEM_JUD { get; set; }
        public string RPTDO_SBS_NDI { get; set; }
        public string RPTDO_SBS_SDO_DEUD { get; set; }
        public string RPTDO_SBS_TOT_VCDO { get; set; }
        public string RPTDO_SBS_TOT_VENC { get; set; }
        public string DEUD_HIST_CART_CSTGDA { get; set; }
        public string DEUD_HIST_DEM_JUD { get; set; }
        public string DEUD_HIST_NO_DEVENGA_INT { get; set; }
        public string DEUD_HIST_POR_VENC { get; set; }
        public string DEUD_HIST_SALDO_DEUDA { get; set; }
        public string DEUD_HIST_VCDO_M0_M1 { get; set; }
        public string DEUD_HIST_VCDO_M12_M24 { get; set; }
        public string DEUD_HIST_VCDO_M1_M2 { get; set; }
        public string DEUD_HIST_VCDO_M2_M3 { get; set; }
        public string DEUD_HIST_VCDO_M3_M6 { get; set; }
        public string DEUD_HIST_VCDO_M6_M9 { get; set; }
        public string DEUD_HIST_VCDO_M9_M12 { get; set; }
        public string DEUD_HIST_VCDO_MAS_M24 { get; set; }
        public string DEUD_HIST_VCDO_MAS_M36 { get; set; }
        public string DEUD_INFOCOM_CARTERA_CSTGDA { get; set; }
        public string DEUD_INFOCOM_DEM_JUD { get; set; }
        public string DEUD_INFOCOM_DIAS_VCDO { get; set; }
        public string DEUD_INFOCOM_NO_DEVENGA_INT_INV { get; set; }
        public string DEUD_INFOCOM_POR_VENC { get; set; }
        public string DEUD_INFOCOM_TOT { get; set; }
        public string DEUD_INFOCOM_VCDO { get; set; }
        public string DEUD_TOT { get; set; }
        public string DEUD_TOT_CARTERA_CSTGDA { get; set; }
        public string DEUD_TOT_DEM_JUD { get; set; }
        public string DEUD_TOT_NO_DEVENGA_INT { get; set; }
        public string DEUD_TOT_POR_VENC { get; set; }
        public string DEUD_TOT_VCDO { get; set; }
        public string EDAD { get; set; }
        public string EDUC_CARTERA_CSTGDA { get; set; }
        public string EDUC_DEM_JUD { get; set; }
        public string EDUC_SDO_DEUD { get; set; }
        public string ENDTO_PROM_M36 { get; set; }
        public string ENDTO_PROM_M6 { get; set; }
        public string ESTR_VCTO_CARTERA_CSTGDA { get; set; }
        public string ESTR_VCTO_DEM_JUD { get; set; }
        public string ESTR_VCTO_NO_DEVENGA_INT { get; set; }
        public string ESTR_VCTO_POR_VENC { get; set; }
        public string ESTR_VCTO_SDO_DEUD { get; set; }
        public string ESTR_VCTO_VCDO { get; set; }
        public string FECHA_INICIO_HIST_CRED { get; set; }
        public string GASTOS_TOT { get; set; }
        public string GENERO { get; set; }
        public string ING_TOT { get; set; }
        public string M12F_CUOTA_EST_MENS { get; set; }
        public string M12_ACRS { get; set; }
        public string M12_CUOTA_EST_MENS { get; set; }
        public string M12_ENDTO_COM { get; set; }
        public string M12_ENDTO_FIN { get; set; }
        public string M12_SDO_VCDO_COM { get; set; }
        public string M12_SDO_VCDO_FIN { get; set; }
        public string M1_M3_OPS_POR_VENC { get; set; }
        public string M1_M3_SDOS_POR_VENC { get; set; }
        public string M3_M6_OPS_POR_VENC { get; set; }
        public string M3_M6_SDOS_POR_VENC { get; set; }
        public string M6F_CUOTA_EST_MENS { get; set; }
        public string M6_ACRS { get; set; }
        public string M6_CUOTA_EST_MENS { get; set; }
        public string M6_ENDTO_COM { get; set; }
        public string M6_ENDTO_FIN { get; set; }
        public string M6_M12_OPS_POR_VENC { get; set; }
        public string M6_M12_SDOS_POR_VENC { get; set; }
        public string M6_SDO_VCDO_COM { get; set; }
        public string M6_SDO_VCDO_FIN { get; set; }
        public string MAS_M12_OPS_POR_VENC { get; set; }
        public string MAS_M12_SDOS_POR_VENC { get; set; }
        public string MAYOR_VAL_VCDO_M36 { get; set; }
        public string MAYOR_VAL_VCDO_M6 { get; set; }
        public string MAYOR_PLAZO_VCDO_M36 { get; set; }
        public string MAYOR_PLAZO_VCDO_M6 { get; set; }
        public string NAC_CIUDAD { get; set; }
        public string NAC_PQA { get; set; }
        public string NAC_PROV { get; set; }
        public string OPS_EXCLUIDAS { get; set; }
        public string RES_CIUDAD { get; set; }
        public string RES_PQA { get; set; }
        public string RES_PROV { get; set; }
        public string RIESGO_AGENCIA_INT { get; set; }
        public string RIESGO_AGENCIA_REP { get; set; }
        public string RIESGO_CIUDAD_NACI_INT { get; set; }
        public string RIESGO_CIUDAD_NACI_REP { get; set; }
        public string RIESGO_CIUDAD_RESI_INT { get; set; }
        public string RIESGO_CIUDAD_RESI_REP { get; set; }
        public string RIESGO_COSECHA_12_INT { get; set; }
        public string RIESGO_COSECHA_12_REP { get; set; }
        public string RIESGO_COSECHA_6_INT { get; set; }
        public string RIESGO_COSECHA_6_REP { get; set; }
        public string RIESGO_EDAD_INT { get; set; }
        public string RIESGO_EDAD_REP { get; set; }
        public string RIESGO_INSTRUCCION_INT { get; set; }
        public string RIESGO_INSTRUCCION_REP { get; set; }
        public string RIESGO_OCUPACION_INT { get; set; }
        public string RIESGO_OCUPACION_REP { get; set; }
        public string RIESGO_PROFESION_INT { get; set; }
        public string RIESGO_PROFESION_REP { get; set; }
        public string RIESGO_VIVIENDA_REP { get; set; }
        public string RIESGO_VIVIENDO_INT { get; set; }
        public string RPTDO_RFR_CARTERA_CSTGDA { get; set; }
        public string RPTDO_RFR_CUOTA_MENSUAL { get; set; }
        public string RPTDO_RFR_DEM_JUD { get; set; }
        public string RPTDO_RFR_NO_DEVENGA_INT { get; set; }
        public string RPTDO_RFR_SDO_DEUD { get; set; }
        public string RPTDO_RFR_SDO_SIN_VCTO { get; set; }
        public string RPTDO_RFR_VCDO { get; set; }
        public string SDOS_POR_VENC_SIS_FIN_M0_M1 { get; set; }
        public string SDOS_POR_VENC_SIS_FIN_M1_M3 { get; set; }
        public string SDOS_POR_VENC_SIS_FIN_M3_M6 { get; set; }
        public string SDOS_POR_VENC_SIS_FIN_M6_M12 { get; set; }
        public string SDOS_POR_VENC_SIS_FIN_MAS_M12 { get; set; }
        public string SDOS_POR_VENC_SIS_FIN_TOT { get; set; }
        public string SDO_DISP { get; set; }
        public string RPTDO_SICOM_CARTERA_CSTGDA { get; set; }
        public string RPTDO_SICOM_CUOTA_M { get; set; }
        public string RPTDO_SICOM_CUPO_MONTO_ORIG { get; set; }
        public string RPTDO_SICOM_DEM_JUD { get; set; }
        public string RPTDO_SICOM_NDI { get; set; }
        public string RPTDO_SICOM_SDO_DEUD { get; set; }
        public string RPTDO_SICOM_TOT_VCDO { get; set; }
        public string RPTDO_SICOM_TOT_VENC { get; set; }
        public string SRI_CLASE_C { get; set; }
        public string SRI_ESTABLECIMIENTOS { get; set; }
        public string SRI_ESTADO_C { get; set; }
        public string SRI_FECHA_INICIO_ACTS { get; set; }
        public string SRI_FECHA_SUSP_DEF { get; set; }
        public string SRI_OBLG { get; set; }
        public string TC_ACTIVAS { get; set; }
        public string TIPO_DOC { get; set; }
        public string TIPO_VDA { get; set; }
        public string TOT_CARTERA { get; set; }
        public string TOT_DEM { get; set; }
        public string TOT_VCDO { get; set; }
        public string VCDO_MONTO { get; set; }
        public string VCDO_NRO { get; set; }
    }

    #region REQUEST API MODELO TC V1.3
    [DataContract]
    public class RequestModeloTCV13
    {
        public string CODIGO_SOCIO { get; set; } //: "COD_003", 
        public string CODIGO_EQUIFAX { get; set; } //: "COD_004", 
        [DataMember]
        public int ACTUAL_ACRS { get; set; }//: 3,
        [DataMember]
        public decimal ACTUAL_CUOTA_EST_MENS { get; set; }//: 2095.29,
        [DataMember]
        public decimal ACTUAL_ENDTO_COM { get; set; }//: 0,
        [DataMember]
        public decimal ACTUAL_ENDTO_FIN { get; set; }//: 65715.42,
        [DataMember]
        public int ACTUAL_OPS_POR_VENC { get; set; }//: 9,
        [DataMember]
        public decimal ACTUAL_SDOS_POR_VENC { get; set; }//: 3585.96,
        [DataMember]
        public decimal ACTUAL_SDO_VCDO_COM { get; set; }//: 0,
        [DataMember]
        public decimal ACTUAL_SDO_VCDO_FIN { get; set; }//: 0,
        [DataMember]
        public string AGENCIA { get; set; }//: ,
        [DataMember]
        public string AGE_CIUDAD { get; set; }//: ,
        [DataMember]
        public decimal AGE_LATITUD { get; set; }//: 1.0,
        [DataMember]
        public decimal AGE_LONGITUD { get; set; }//: 1.0,
        [DataMember]
        public string AGE_PROV { get; set; }//: ,
        [DataMember]
        public int CANT_OPS_MORA { get; set; }//: 4,
        [DataMember]
        public int CANT_OPS_SIN_MORA { get; set; }//: 0,
        [DataMember]
        public decimal CARTERA_CSTGDA_MONTO { get; set; }//: 0,
        [DataMember]
        public int CARTERA_CSTGDA_NRO { get; set; }//: 0,
        [DataMember]
        public int CREDITOS_COM { get; set; }//: 0,
        [DataMember]
        public int CREDITOS_IECE { get; set; }//: 0,
        [DataMember]
        public decimal CUOTA_EST_M { get; set; }//: 2095.29,
        [DataMember]
        public decimal CUPO_MAX_TC { get; set; }//: 7600,
        [DataMember]
        public decimal DEM_JUD_MONTO { get; set; }//: 0,
        [DataMember]
        public int DEM_JUD_NRO { get; set; }//: 0,
        [DataMember]
        public decimal DEUD_TOTAL { get; set; }//: 638.16,
        [DataMember]
        public decimal DEUDA_RPTDO_RFR_CARTERA_CSTGDA { get; set; }//: 9121.43,
        [DataMember]
        public decimal DEUDA_RPTDO_RFR_DEM_JUD { get; set; }//: 8039.08,
        [DataMember]
        public int DEUDA_RPTDO_RFR_DIAS_VCDO { get; set; }//: 0,
        [DataMember]
        public string DEUDA_RPTDO_RFR_MAYOR_PLAZO_VCDO_INV { get; set; }//: De 0 a 1 mes,
        [DataMember]
        public decimal DEUDA_RPTDO_RFR_NO_DEVENGA_INT { get; set; }//: 5223.07,
        [DataMember]
        public decimal DEUDA_RPTDO_RFR_POR_VENC { get; set; }//: 61445.66,
        [DataMember]
        public decimal DEUDA_RPTDO_RFR_SDO_TOT_INV { get; set; }//: 0,
        [DataMember]
        public decimal DEUDA_RPTDO_RFR_TOT { get; set; }//: 61445.66,
        [DataMember]
        public decimal DEUDA_RPTDO_RFR_VCDO { get; set; }//: 2816.01,
        [DataMember]
        public int DIAS_ATRASO { get; set; }//: 9,
        [DataMember]
        public int EDAD { get; set; }//: 1,
        [DataMember]
        public decimal ENDTO_PROM_M36 { get; set; }//: 32883.67,
        [DataMember]
        public decimal ENDTO_PROM_M6 { get; set; }//: 3192.88,
        [DataMember]
        public string FECHA_INHB { get; set; }//: 2021 -09-17 00:00:00.000,
        [DataMember]
        public string FECHA_INICIO_HIST_CRED { get; set; }//: 2020 -09-30 00:00:00.000,
        [DataMember]
        public decimal GASTOS_TOT { get; set; }//: 1.0,
        [DataMember]
        public string GENERO { get; set; }//: ,
        [DataMember]
        public decimal ING_TOT { get; set; }//: 1.0,
        [DataMember]
        public decimal MAX_MONTO_OTGDO { get; set; }//: 55000,
        [DataMember]
        public decimal M12F_CUOTA_EST_MENS { get; set; }//: 1218.2,
        [DataMember]
        public int M12_ACRS { get; set; }//: 5,
        [DataMember]
        public decimal M12_CUOTA_EST_MENS { get; set; }//: 1639.82,
        [DataMember]
        public decimal M12_ENDTO_COM { get; set; }//: 242.09,
        [DataMember]
        public decimal M12_ENDTO_FIN { get; set; }//: 41117.96,
        [DataMember]
        public decimal M12_SDO_VCDO_COM { get; set; }//: 0,
        [DataMember]
        public decimal M12_SDO_VCDO_FIN { get; set; }//: 0,
        [DataMember]
        public int M1_M3_OPS_POR_VENC { get; set; }//: 6,
        [DataMember]
        public decimal M1_M3_SDOS_POR_VENC { get; set; }//: 2342.05,
        [DataMember]
        public int M3_M6_OPS_POR_VENC { get; set; }//: 4,
        [DataMember]
        public decimal M3_M6_SDOS_POR_VENC { get; set; }//: 2788.26,
        [DataMember]
        public decimal M6F_CUOTA_EST_MENS { get; set; }//: 1218.2,
        [DataMember]
        public int M6_ACRS { get; set; }//: 5,
        [DataMember]
        public decimal M6_CUOTA_EST_MENS { get; set; }//: 2397.04,
        [DataMember]
        public decimal M6_ENDTO_COM { get; set; }//: 104.25,
        [DataMember]
        public decimal M6_ENDTO_FIN { get; set; }//: 37110.14,
        [DataMember]
        public int M6_M12_OPS_POR_VENC { get; set; }//: 4,
        [DataMember]
        public decimal M6_M12_SDOS_POR_VENC { get; set; }//: 4905.49,
        [DataMember]
        public decimal M6_SDO_VCDO_COM { get; set; }//: 0,
        [DataMember]
        public decimal M6_SDO_VCDO_FIN { get; set; }//: 0,
        [DataMember]
        public int MAS_M12_OPS_POR_VENC { get; set; }//: 2,
        [DataMember]
        public decimal MAS_M12_SDOS_POR_VENC { get; set; }//: 52093.66,
        [DataMember]
        public string MAYOR_PLAZO_VCDO_M36 { get; set; }//: De 3 a 6 meses,
        [DataMember]
        public string MAYOR_PLAZO_VCDO_M6 { get; set; }//: Demanda Judicial,
        [DataMember]
        public decimal MAYOR_VAL_VCDO_M36 { get; set; }//: 471.72,
        [DataMember]
        public decimal MAYOR_VAL_VCDO_M6 { get; set; }//: 3255.76,
        [DataMember]
        public string NAC_CIUDAD { get; set; }//: ,
        [DataMember]
        public string NAC_PQA { get; set; }//: ,
        [DataMember]
        public string NAC_PROV { get; set; }//: ,
        [DataMember]
        public int N_DET_VCDO_CARTERA_CSTGDA { get; set; }//: 0,
        [DataMember]
        public int N_DET_VCDO_DEM_JUD { get; set; }//: 4,
        [DataMember]
        public int N_DET_VCDO_M0_M1 { get; set; }//: 2,
        [DataMember]
        public int N_DET_VCDO_M1_M2 { get; set; }//: 0,
        [DataMember]
        public int N_DET_VCDO_M24_M36 { get; set; }//: 0,
        [DataMember]
        public int N_DET_VCDO_M2_M3 { get; set; }//: 3,
        [DataMember]
        public int N_DET_VCDO_M3_M6 { get; set; }//: 2,
        [DataMember]
        public int N_DET_VCDO_M6_M9 { get; set; }//: 2,
        [DataMember]
        public int N_DET_VCDO_M9_M12 { get; set; }//: 3,
        [DataMember]
        public int N_DET_VCDO_MAS_M36 { get; set; }//: 1,
        [DataMember]
        public int N_DET_VCDO_NO_DEVENGA_INTS_INV { get; set; }//: 2,
        [DataMember]
        public int N_DEUDA_RPTDO_SBS_CARTERA_CSTGDA { get; set; }//: 0,
        [DataMember]
        public int N_DEUDA_RPTDO_SBS_DEM_JUD { get; set; }//: 0,
        [DataMember]
        public int N_DEUDA_RPTDO_SBS_NDI { get; set; }//: 0,
        [DataMember]
        public int N_DEUDA_RPTDO_SBS_TOT_VCDO { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_HIST_CART_CSTGDA { get; set; }//: 64,
        [DataMember]
        public int N_DEUD_HIST_DEM_JUD { get; set; }//: 46,
        [DataMember]
        public int N_DEUD_HIST_NO_DEVENGA_INT { get; set; }//: 36,
        [DataMember]
        public int N_DEUD_HIST_RFR_CART_CSTGDA { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_HIST_RFR_DEM_JUD { get; set; }//: 23,
        [DataMember]
        public int N_DEUD_HIST_RFR_DIAS_VCDO { get; set; }//: 28,
        [DataMember]
        public int N_DEUD_HIST_RFR_NDI { get; set; }//: 22,
        [DataMember]
        public int N_DEUD_HIST_RFR_VCDO { get; set; }//: 26,
        [DataMember]
        public int N_DEUD_HIST_SICOM_CART_CSTGDA { get; set; }//: 64,
        [DataMember]
        public int N_DEUD_HIST_SICOM_DEM_JUD { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_HIST_SICOM_DIAS_VCDO { get; set; }//: 14,
        [DataMember]
        public int N_DEUD_HIST_SICOM_NDI { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_HIST_SICOM_VCDO { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_HIST_VCDO_M0_M1 { get; set; }//: 20,
        [DataMember]
        public int N_DEUD_HIST_VCDO_M12_M24 { get; set; }//: 36,
        [DataMember]
        public int N_DEUD_HIST_VCDO_M1_M2 { get; set; }//: 6,
        [DataMember]
        public int N_DEUD_HIST_VCDO_M2_M3 { get; set; }//: 54,
        [DataMember]
        public int N_DEUD_HIST_VCDO_M3_M6 { get; set; }//: 52,
        [DataMember]
        public int N_DEUD_HIST_VCDO_M6_M9 { get; set; }//: 14,
        [DataMember]
        public int N_DEUD_HIST_VCDO_M9_M12 { get; set; }//: 25,
        [DataMember]
        public int N_DEUD_HIST_VCDO_MAS_M24 { get; set; }//: 18,
        [DataMember]
        public int N_DEUD_HIST_VCDO_MAS_M36 { get; set; }//: 28,
        [DataMember]
        public int N_DEUD_INFOCOM_CARTERA_CSTGDA { get; set; }//: 3,
        [DataMember]
        public int N_DEUD_INFOCOM_DEM_JUD { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_INFOCOM_DIAS_VCDO { get; set; }//: 2,
        [DataMember]
        public int N_DEUD_INFOCOM_NO_DEVENGA_INT_INV { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_INFOCOM_VCDO { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_TOT_CARTERA_CSTGDA { get; set; }//: 2,
        [DataMember]
        public int N_DEUD_TOT_DEM_JUD { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_TOT_NO_DEVENGA_INT { get; set; }//: 0,
        [DataMember]
        public int N_DEUD_TOT_VCDO { get; set; }//: 3,
        [DataMember]
        public int N_EDUC_CARTERA_CSTGDA { get; set; }//: 0,
        [DataMember]
        public int N_EDUC_DEM_JUD { get; set; }//: 4,
        [DataMember]
        public int N_ENT_CONS_M1 { get; set; }//: 1,
        [DataMember]
        public int N_ENT_CONS_M10 { get; set; }//: 1,
        [DataMember]
        public int N_ENT_CONS_M11 { get; set; }//: 1,
        [DataMember]
        public int N_ENT_CONS_M12 { get; set; }//: 1,
        [DataMember]
        public int N_ENT_CONS_M2 { get; set; }//: 2,
        [DataMember]
        public int N_ENT_CONS_M3 { get; set; }//: 2,
        [DataMember]
        public int N_ENT_CONS_M4 { get; set; }//: 3,
        [DataMember]
        public int N_ENT_CONS_M5 { get; set; }//: 2,
        [DataMember]
        public int N_ENT_CONS_M6 { get; set; }//: 1,
        [DataMember]
        public int N_ENT_CONS_M7 { get; set; }//: 2,
        [DataMember]
        public int N_ENT_CONS_M8 { get; set; }//: 2,
        [DataMember]
        public int N_ENT_CONS_M9 { get; set; }//: 1,
        [DataMember]
        public int N_ESTR_VCTO_CARTERA_CSTGDA { get; set; }//: 0,
        [DataMember]
        public int N_ESTR_VCTO_DEM_JUD { get; set; }//: 8,
        [DataMember]
        public int N_ESTR_VCTO_NO_DEVENGA_INT { get; set; }//: 0,
        [DataMember]
        public int N_ESTR_VCTO_VCDO { get; set; }//: 8,
        [DataMember]
        public int N_RPTDO_CARTERA_CSTGDA { get; set; }//: 0,
        [DataMember]
        public int N_RPTDO_DEM_JUD { get; set; }//: 0,
        [DataMember]
        public int N_RPTDO_NO_DEVENGA_INT { get; set; }//: 0,
        [DataMember]
        public int N_RPTDO_VCDO { get; set; }//: 0,
        [DataMember]
        public int N_SICOM_RPTDO_CARTERA_CSTGDA { get; set; }//: 0,
        [DataMember]
        public int N_SICOM_RPTDO_DEM_JUD { get; set; }//: 0,
        [DataMember]
        public int N_SICOM_RPTDO_NDI { get; set; }//: 0,
        [DataMember]
        public int N_SICOM_RPTDO_TOT_VCDO { get; set; }//: 0,
        [DataMember]
        public string NIVEL_RIESGO { get; set; }//: V,
        [DataMember]
        public int OPS_EXCLUIDAS { get; set; }//: 0,
        [DataMember]
        public int OPS_MORA { get; set; }//: 0,
        [DataMember]
        public int OPS_PROTESTO { get; set; }//: 0,
        [DataMember]
        public int PRES_CONSULTAS { get; set; }//: 0,
        [DataMember]
        public int PRES_DEUD_CSTGDA_DEMANDA { get; set; }//: 0,
        [DataMember]
        public int PRES_CREDITOS_HIPS { get; set; }//: 0,
        [DataMember]
        public int PRES_MORA { get; set; }//: 1,
        [DataMember]
        public decimal RATIO_DEUD_REC { get; set; }//: 0.54,
        [DataMember]
        public decimal RATIO_DEUD_VCDA { get; set; }//: 0,
        [DataMember]
        public string RES_CIUDAD { get; set; }//: ,
        [DataMember]
        public string RES_PQA { get; set; }//: ,
        [DataMember]
        public string RES_PROV { get; set; }//: ,
        [DataMember]
        public decimal SDO_DISP { get; set; }//: 1.0,
        [DataMember]
        public decimal SDO_TOT_MORA { get; set; }//: 0,
        [DataMember]
        public string SRI_CLASE_C { get; set; }//: RIMPE,
        [DataMember]
        public string SRI_ESTADO_C { get; set; }//: ACTIVO,
        [DataMember]
        public string SRI_FECHA_INICIO_ACTS { get; set; }//: 2002 -11-20 00:00:00.000,
        [DataMember]
        public string SRI_FECHA_SUSP_DEF { get; set; }//: 2015 -09-15 00:00:00.000,
        [DataMember]
        public string SRI_OBLG { get; set; }//: N,
        [DataMember]
        public int TIEMPO_DESDE_PRIMER_CREDITO { get; set; }//: 72,
        [DataMember]
        public int TIEMPO_INHB { get; set; }//: 0,
        [DataMember]
        public string TIPO_DOC { get; set; }//: C,
        [DataMember]
        public string TIPO_VDA { get; set; }//: ,
        [DataMember]
        public decimal TOT_CARTERA { get; set; }//: 1241.3,
        [DataMember]
        public decimal TOT_DEM { get; set; }//: 2117.76,
        [DataMember]
        public decimal TOT_OPS { get; set; }//: 0,
        [DataMember]
        public decimal TOT_VCDO { get; set; }//: 239.98,
        [DataMember]
        public decimal T_DET_VCDO_TOT_VCDO_INV { get; set; }//: 160.2,
        [DataMember]
        public decimal T_DEUDA_RPTDO_SBS_CUOTA_M { get; set; }//: 210.71,
        [DataMember]
        public decimal T_DEUDA_RPTDO_SBS_CUPO_MONTO_ORIG { get; set; }//: 9756.71,
        [DataMember]
        public decimal T_DEUDA_RPTDO_SBS_TOT_VENC { get; set; }//: 4269.76,
        [DataMember]
        public decimal T_DEUDA_RPTDO_SBS_SDO_DEUD { get; set; }//: 4269.76,
        [DataMember]
        public decimal T_DEUD_HIST_POR_VENC { get; set; }//: 2375830.72,
        [DataMember]
        public decimal T_DEUD_HIST_RFR_X_VENC { get; set; }//: 123121.84,
        [DataMember]
        public decimal T_DEUD_HIST_SALDO_DEUDA { get; set; }//: 0,
        [DataMember]
        public decimal T_DEUD_HIST_SICOM_X_VENC { get; set; }//: 4103.36,
        [DataMember]
        public decimal T_DEUD_INFOCOM_POR_VENC { get; set; }//: 284.14,
        [DataMember]
        public decimal T_DEUD_INFOCOM_TOT { get; set; }//: 284.14,
        [DataMember]
        public decimal T_DEUD_TOT { get; set; }//: 131714.98,
        [DataMember]
        public decimal T_DEUD_TOT_POR_VENC { get; set; }//: 131714.98,
        [DataMember]
        public decimal T_EDUC_SDO_DEUD { get; set; }//: 263429.96,
        [DataMember]
        public decimal T_ESTR_VCTO_POR_VENC { get; set; }//: 263429.96,
        [DataMember]
        public decimal T_ESTR_VCTO_SDO_DEUD { get; set; }//: 263429.96,
        [DataMember]
        public decimal T_RPTDO_SDO_DEUD { get; set; }//: 61445.66,
        [DataMember]
        public int N_TC_ACTIVAS { get; set; }//: 2,
        [DataMember]
        public decimal T_RPTDO_SDO_SIN_VCTO { get; set; }//: 61445.66,
        [DataMember]
        public decimal T_SDOS_POR_VENC_SIS_FIN_M0_M1 { get; set; }//: 7171.92,
        [DataMember]
        public decimal T_SDOS_POR_VENC_SIS_FIN_M1_M3 { get; set; }//: 4684.1,
        [DataMember]
        public decimal T_SDOS_POR_VENC_SIS_FIN_M3_M6 { get; set; }//: 5576.52,
        [DataMember]
        public decimal T_SDOS_POR_VENC_SIS_FIN_M6_M12 { get; set; }//: 9810.98,
        [DataMember]
        public decimal T_SDOS_POR_VENC_SIS_FIN_MAS_M12 { get; set; }//: 104187.32,
        [DataMember]
        public decimal T_SDOS_POR_VENC_SIS_FIN_TOT { get; set; }//: 131430.84,
        [DataMember]
        public decimal T_SICOM_RPTDO_CUOTA_M { get; set; }//: 8.94,
        [DataMember]
        public decimal T_SICOM_RPTDO_CUPO_MONTO_ORIG { get; set; }//: 142.07,
        [DataMember]
        public decimal T_SICOM_RPTDO_SDO_DEUD { get; set; }//: 142.07,
        [DataMember]
        public decimal T_SICOM_RPTDO_TOT_VENC { get; set; }//: 142.07,
        [DataMember]
        public int TIEMPO_SIN_OPS { get; set; }//: 37,
        [DataMember]
        public decimal UTIL_TC { get; set; }//: 1.14,
        [DataMember]
        public decimal VALOR_DEUD_CSTGDA_DEMANDA_JUD { get; set; }//: 0,
        [DataMember]
        public decimal VALOR_DEUD_VCDAS { get; set; }//: 9.95,
        [DataMember]
        public decimal VCDO_MONTO { get; set; }//: 0,
        [DataMember]
        public int VCDO_NRO { get; set; }//: 0
    }
    #endregion

    #region REQUEST API MODELO TC V1
    [DataContract]
    public class RequestModeloTC2
    {
        public string CODIGO_SOCIO { get; set; } //: "COD_003", 
        public string CODIGO_EQUIFAX { get; set; } //: "COD_004", 
        [DataMember]
        public string AGENCIA { get; set; } //: "BAHÍA", 
        [DataMember]
        public string AGE_CIUDAD { get; set; } //: "GUAYAQUIL", 
        [DataMember]
        public string AGE_PROVINCIA { get; set; } //: "GUAYAS", 
        [DataMember]
        public decimal AVG_MONTO_SOLICITADO { get; set; } //: 5250, 
        [DataMember]
        public int CARGA_FAMILIAR { get; set; } //: 2, 
        [DataMember]
        public string CODIGO_AGENCIA { get; set; } //: "29", 
        [DataMember]
        public string CODIGO_LUGARNAC { get; set; } //: "01090102", 
        [DataMember]
        public string CODIGO_LUGARRES { get; set; } //: "1090104", 
        [DataMember]
        public decimal CUOTA_ESTIMADA { get; set; } //: 623.05, 
        [DataMember]
        public decimal CUPO_TOTAL_TC { get; set; } //: 620, 
        [DataMember]
        public decimal DEUDA_BANCOS { get; set; } //: 10646.18, 
        [DataMember]
        public decimal DEUDA_COOPS { get; set; } //: 0, 
        [DataMember]
        public decimal DEUDA_INFOCOM { get; set; } //: 719, 
        [DataMember]
        public int EDAD { get; set; } //: 30, 
        [DataMember]
        public string ESTADO_CIVIL { get; set; } //: "DIVORCIADO", 
        [DataMember]
        public string FECHA_NACIMIENTO { get; set; } //: "1993-03-09 00:00:00", 
        [DataMember]
        public string FECHA_ULT_CREDITO { get; set; } //: "2023-02-28 00:00:00", 
        [DataMember]
        public decimal GASTOS_TOTAL { get; set; } //: 407.19, 
        [DataMember]
        public string GENERO { get; set; } //: "M", 
        [DataMember]
        public decimal INGRESOS_TOTAL { get; set; } //: 1370.35, 
        [DataMember]
        public int MAX_DIAS_MORA { get; set; } //: 1, 
        [DataMember]
        public decimal MAX_MONTO_SOLICITADO { get; set; } //: 5500, 
        [DataMember]
        public decimal MIN_MONTO_SOLICITADO { get; set; } //: 5000, 
        [DataMember]
        public string NAC_CIUDAD { get; set; } //: "GUAYAQUIL", 
        [DataMember]
        public string NAC_PARROQUIA { get; set; } //: "BOLIVAR (SAGRARIO)", 
        [DataMember]
        public string NAC_PROVINCIA { get; set; } //: "GUAYAS", 
        [DataMember]
        public string NIVEL_ESTUDIOS { get; set; } //: "PRIMARIA", 
        [DataMember]
        public int NUM_CONSULTAS_REALIZADAS { get; set; } //: 2, 
        [DataMember]
        public int N_TC_ACTIVAS { get; set; } //: 1, 
        [DataMember]
        public decimal PORC_USA_TC { get; set; } //: 0.65, 
        [DataMember]
        public decimal PROM_SALDO_12M { get; set; } //: 1698.98, 
        [DataMember]
        public decimal PROM_SALDO_3M { get; set; } //: 930.78, 
        [DataMember]
        public decimal PROM_SALDO_6M { get; set; } //: 1358.54, 
        [DataMember]
        public decimal PROM_SALDO_9M { get; set; } //: 1660.59, 
        [DataMember]
        public string RES_CIUDAD { get; set; } //: "GUAYAQUIL", 
        [DataMember]
        public string RES_PARROQUIA { get; set; } //: "FEBRES CORDERO",
        [DataMember]
        public string RES_PROVINCIA { get; set; } //: "GUAYAS", 
        [DataMember]
        public decimal SALDO_PROM_TC_6M { get; set; } //: 1025.99, 
        [DataMember]
        public decimal SALDO_TOTAL_TC { get; set; } //: 405.12, 
        [DataMember]
        public int SCORE { get; set; } //: 666, 
        [DataMember]
        public int SCORE_DEUDOR { get; set; } //: 842, 
        [DataMember]
        public decimal STD_SALDO_12M { get; set; } //: 2748.47, 
        [DataMember]
        public decimal STD_SALDO_3M { get; set; } //: 2647, 
        [DataMember]
        public decimal STD_SALDO_6M { get; set; } //: 2803.75, 
        [DataMember]
        public decimal STD_SALDO_9M { get; set; } //: 2770.64, 
        [DataMember]
        public decimal TC_CUPO_MAX { get; set; } //: 620, 
        [DataMember]
        public string TIPO_VIVIENDA { get; set; } //: "VIVE CON FAMILIARES", 
        [DataMember]
        public int TOTAL_CREDITOS { get; set; } //: 2, 
        [DataMember]
        public int TOTAL_CREDITOS_CANCELADOS { get; set; } //: 0, 
        [DataMember]
        public int TOTAL_CREDITOS_MORA { get; set; } //: 1, 
        [DataMember]
        public int TOTAL_CREDITOS_VIGENTES { get; set; } //: 2, 
        public int TIEMPO_TRANSC_ULT_CREDITO { get; set; } //: 0, 
        public decimal DEUDA_TOTAL { get; set; } //: 11365.18, 
        [DataMember]
        public string MAYOR_PLAZO_VENCIDO { get; set; } //: "Cartera Castigada" 
    }
    #endregion

    [DataContract]
    public class ResponseModeloTC
    {
        [DataMember]
        public string res_id { get; set; }
        [DataMember]
        public List<DetailsResponseModeloTC> details { get; set; }
        public string date { get; set; }
        public List<DetailResponseMontoModeloTC> montos { get; set; }
    }

    [DataContract]
    public class DetailsResponseModeloTC
    {
        public string codigo_socio { get; set; }
        public string codigo_equifax { get; set; }
        [DataMember]
        public int score { get; set; }
        [DataMember]
        public ScoreExpResponse score_exp { get; set; }
        public string observacion { get; set; }
        [DataMember]
        public string rating { get; set; }
        [DataMember]
        public int rating_code { get; set; }
    }

    [DataContract]
    public class ScoreExpResponse
    {
        [DataMember]
        public string VCDO_NRO { get; set; }//: 1,
        [DataMember]
        public string N_DEUD_HIST_VCDO_M1_M2 { get; set; }//: 1,
        [DataMember]
        public string N_DEUD_HIST_NO_DEVENGA_INT { get; set; }//: 1,
        [DataMember]
        public string VCDO_MONTO { get; set; }//: 1,
        [DataMember]
        public string TIEMPO_DESDE_PRIMER_CREDITO { get; set; }//: -1,

        public string RES_PROV { get; set; }//: 1,
        [DataMember]
        public string TIPO_VDA_HIPOTECADA { get; set; }//: -1,
        [DataMember]
        public string M6_ACRS { get; set; }//: -1,
        [DataMember]
        public string SRI_OBLG_S { get; set; }//: 1,
        [DataMember]
        public string TIPO_VDA_PROPIA { get; set; }//: -1,
        [DataMember]
        public string AGE_CIUDAD { get; set; }//: 1, ///TEMPORAL
        [DataMember]
        public string TIEMPO_HIST_CRED { get; set; }//: 1,
        [DataMember]
        public string AGENCIA { get; set; }//: 1, ////TEMPORAL
        [DataMember]
        public string N_ENT_CONS_M11 { get; set; }//: 1,
        [DataMember]
        public string NAC_CIUDAD { get; set; }//: -1,
        [DataMember]
        public string M12_ENDTO_COM { get; set; }//: 1,
        [DataMember]
        public string UTIL_TC { get; set; }//: -1,
        [DataMember]
        public string SRI_CLASE_C_RIMPE { get; set; }//: -1,
        [DataMember]
        public string N_ENT_CONS_M7 { get; set; }//: -1,
        [DataMember]
        public string TIPO_VDA_FAMILIARES { get; set; }//: 1
    }

    //---Objetos para Consumir API que devuelve el Cupo de TC
    [DataContract]
    public class RequestMontoModeloTC
    {
        [DataMember]
        public List<DetailRequestMontoModeloTC> details { get; set; }
    }

    [DataContract]
    public class ResponseMontoModeloTC
    {
        [DataMember]
        public string res_id { get; set; }
        [DataMember]
        public List<DetailResponseMontoModeloTC> details { get; set; }
    }

    public class DetailRequestMontoModeloTC
    {
        public decimal CUPO_MAX_TC { get; set; }
        public int N_TC_ACTIVAS { get; set; }
    }

    public class DetailResponseMontoModeloTC
    {
        public int monto { get; set; }
    }
}
