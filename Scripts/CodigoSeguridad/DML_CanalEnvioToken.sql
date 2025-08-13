-- DML migracion y regularizacion de socio

-- Migracion de Juridicas
INSERT into COOPCREA.CONF_TOKEN_SOCIO (
	CODIGO_CONF_TOKEN,
	CODIGO_SOCIO,
    CODIGO_SOCIO_TITULAR,
    FECHA_HORA,
    CANAL_ENVIO,
    ESTADO,
    FECHA_HASTA,
    USUARIO,
    OBSERVACIONES
) select
    SEQ_CONF_TOKEN_SOCIO.nextval,
    ccta.codigo_socio,
    ccta.codigo_socio_titular,
    sysdate,
    'E',
    'A',
    TO_DATE('31-12-2999', 'dd-mm-yyyy'),
    '',
    'MIGRACION INCIAL'
  from COOPCREA.CAPTA_CUENTAS_TRANSA_APP_WEB ccta;


  -- Migracion de personas naturales
INSERT into COOPCREA.CONF_TOKEN_SOCIO (
	CODIGO_CONF_TOKEN,
	CODIGO_SOCIO,
    CODIGO_SOCIO_TITULAR,
    FECHA_HORA,
    CANAL_ENVIO,
    ESTADO,
    FECHA_HASTA,
    USUARIO,
    OBSERVACIONES
) select
    SEQ_CONF_TOKEN_SOCIO.nextval,
    scw.codigo_socio,
    '',
    sysdate,
    'S',
    'A',
    TO_DATE('31-12-2999', 'dd-mm-yyyy'),
    '',
    'MIGRACION INCIAL'
from COOPCREA.socios_claves_web scw;

-- Socios quemados en base

UPDATE COOPCREA.CONF_TOKEN_SOCIO
SET CANAL_ENVIO = 'E',
    OBSERVACIONES = 'REGULACION POR CORREO'
WHERE CODIGO_SOCIO in(277326, 258006, 267901, 252334, 268328, 253745, 268165, 257678, 252916, 38704, 253257,
                      38881, 252132, 40901, 38549, 254769, 38032, 39237,39212, 13367,247179,255913,39158,38980,
                      16690,267612,262261, 29488, 30630, 266828);
