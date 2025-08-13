-----------------------------------PARAMETRIZACION PARA REIMPRESION DE COMPROBANTES----------------------------------------
CREATE TABLE coopcrea.conf_tipo_comprobantes (
    codigo_comprobante NUMBER NOT NULL,
    fdesde             TIMESTAMP NOT NULL,
    descripcion        VARCHAR2(100) NOT NULL,
    codigo_padre       NUMBER NOT NULL,
    estado             VARCHAR(1) NOT NULL,
    fhasta             TIMESTAMP NOT NULL
);

ALTER TABLE coopcrea.conf_tipo_comprobantes ADD CONSTRAINT pk_cod_comprobante PRIMARY KEY ( codigo_comprobante, fhasta );

---Comentarios Tabla
COMMENT ON COLUMN coopcrea.conf_tipo_comprobantes.codigo_comprobante IS 'Codigo del tipo de comprobante';
COMMENT ON COLUMN coopcrea.conf_tipo_comprobantes.fdesde IS 'Fecha de registro del tipo de comprobante';
COMMENT ON COLUMN coopcrea.conf_tipo_comprobantes.descripcion IS 'Nombre del tipo comprobante';
COMMENT ON COLUMN coopcrea.conf_tipo_comprobantes.codigo_padre IS 'Codigo del tipo comprobante superior';
COMMENT ON COLUMN coopcrea.conf_tipo_comprobantes.estado IS 'Indica si el tipo de comprobante esta activo o inactivo. A: Activo, I:Inactivo';
COMMENT ON COLUMN coopcrea.conf_tipo_comprobantes.fhasta IS 'Codigo del tipo de comprobante';

---Constraint para estados
ALTER TABLE coopcrea.conf_tipo_comprobantes  ADD CONSTRAINT CK_ESTADO_TIPOCOMPROBANTE CHECK (estado IN ('A','I'));

---Insert 
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (1, systimestamp, 'TODOS', 0, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (2, systimestamp, 'TRANSFERENCIAS', 0, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (3, systimestamp, 'PAGO SERVICIOS', 0, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (31, systimestamp, 'EXTREME MEDIATOR', 3, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (32, systimestamp, 'FACILITO', 3, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (33, systimestamp, 'PAGO AGIL', 3, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (4, systimestamp, 'PRODUCTOS SMART', 0, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (5, systimestamp, 'RECARGAS', 0, 'A', to_date('31/12/2999','dd/mm/yyyy'));
COMMIT;

SELECT * FROM  CONF_TIPO_COMPROBANTES;

------TABLA DE CATEGORIAS
/*	{
		tipo: "Municipios",
		cantidadAcceso: 0,
		nombre: "Municipios",
		descripcion: "Patentes, Prediales, Varios",
		icono: "./assets/icons/pagos/Grupos/MUNICIPIOS.svg",
		route: "/tabs/pagos/pagos-detalle",
		estilos: "municipios",
		favorito: "iconofavortio",
		infoPago: {
			titulo: "Municipios",
			servicio: {
				id: "1"
			},
			referencia: {
				titulo: "N�mero de planilla",
				placeholder: "Ej. 00015",
			}
		}
	}*/
    
---Tabla para las categorias del Pago de Servicios
CREATE TABLE mdt_pagoservicios.categorias_servicios_pagos (
    codigo_categoria       NUMBER NOT NULL,
    tipo                   VARCHAR2(60) NOT NULL,
    cantidad_acceso        NUMBER DEFAULT 0 NOT NULL,
    nombre                 VARCHAR2(100) NOT NULL,
    descripcion            VARCHAR2(300) NOT NULL,
    icono                  VARCHAR2(200) NOT NULL,
    route                  VARCHAR2(100) NOT NULL,
    estilos                VARCHAR2(60) NOT NULL,
    favorito               VARCHAR2(60) NOT NULL,
    titulo                 VARCHAR2(100),
    codigo_servicio        VARCHAR2(5),
    titulo_referencia      VARCHAR2(100),
    placeholder_referencia VARCHAR2(100),
    estado                 VARCHAR2(1)
);
---Primary Key
ALTER TABLE mdt_pagoservicios.categorias_servicios_pagos ADD CONSTRAINT PK_COD_CATEGORIA PRIMARY KEY (codigo_categoria);

---Constraint para estados
ALTER TABLE mdt_pagoservicios.categorias_servicios_pagos  ADD CONSTRAINT CK_ESTADO_CATEGORIAS CHECK (estado IN ('A','I'));

---Insert Categorias
insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (1, 'Municipios','Municipios','Patentes, Prediales, Varios','./assets/icons/pagos/Grupos/MUNICIPIOS.svg','/tabs/pagos/pagos-detalle','municipios','iconofavortio','Municipios','1','N�mero de planilla','Ej. 00015','A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (2, 'Agua','Agua Potable','Consumo Agua potable','./assets/icons/pagos/Grupos/AGUAPOTABLE.svg','/tabs/pagos/pagos-detalle','aguapotable','iconofavortio','Agua Potable','2','N�mero de planilla','Ej. 00015','A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (3, 'Electricidad','Energ�a El�ctrica','Consumos de Energ�a El�ctrica','./assets/icons/pagos/Grupos/ENERGIAELECTRICA.svg','/tabs/pagos/pagos-detalle','energiaelectrica','iconofavortio','Energ�a El�ctrica','3','N�mero de planilla','Ej. 00015','A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (4, 'Vehicular','Pago Vehicular','Matriculaci�n, multas, certificados de no adeudar','./assets/icons/pagos/Grupos/PAGOVEHICULAR.svg','/tabs/pagos/pagos-detalle','pagovehicular','iconofavortio','Pago Vehicular','5','N�mero de refencia','Ej. ABC7100','A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (5, 'IESS','IESS','Instituto Ecuatoriano de Seguridad Social','./assets/icons/pagos/Grupos/IESS.svg','/tabs/pagos/pagos-iess/8/8','ieespagos','icononofavortio',NULL,NULL,NULL,NULL,'A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (6, 'SRI','SRI','Servicio de Rentas Internas','./assets/icons/pagos/Grupos/SRI.svg','/tabs/pagos/pagos-sri/6/6','sri','icononofavortio',NULL,NULL,NULL,NULL,'A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (7, 'Comercios','Establecimientos Comerciales','Pago a empresas privadas','./assets/icons/pagos/Grupos/EMPRESASPRIVADAS.svg','/tabs/pagos/pagos-detalle','empresasprivadas','icononofavortio','Establecimientos Comerciales','7','N�mero de refencia','Ej. 0105382259','A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (8, 'Catalogo','Cat�logos de Productos','Pagos','./assets/icons/pagos/Grupos/CATALOGOS.svg','/tabs/pagos/pagos-detalle','catalagoproductos','icononofavortio','Cat�logo','10','N�mero de refencia','Ej. 0105382259','A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (9, 'SUPA','Pensiones Alimenticias','SUPA','./assets/icons/pagos/Grupos/PENSIONESALIMENTOS.svg','/tabs/pagos/pagos-supa/10/999','pensionesalimenticas','icononofavortio',NULL,NULL,NULL,NULL,'A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (10, 'Telefonia','Telefon�a Fija y m�vil','Etapa Tel�fono, Planes de celular y Recargas','./assets/icons/pagos/Grupos/TELFONIAFIJA.svg','/tabs/pagos/pagos-detalle','telefoniafija','icononofavortio','Telefon�a','9','N�mero de refencia','Ej. 0789512332','A');

insert into mdt_pagoservicios.categorias_servicios_pagos (codigo_categoria, tipo, nombre, descripcion, icono, route, estilos, favorito, titulo, codigo_servicio, titulo_referencia, placeholder_referencia, estado) 
values (11, 'CableInternet','Cable e Internet','Cable e Internet','./assets/icons/pagos/Grupos/TVPAGADA.svg','/tabs/pagos/pagos-detalle','telefoniafija','icononofavortio','Cable e Internet','19','N�mero de refencia','Ej. 0987815223','A');


select * from mdt_pagoservicios.categorias_servicios_pagos;

/******************************************************************************
        MODIFICACIONES: MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS
******************************************************************************/
---Se actualiza tabla: mdt_pagoservicios.lista_servicios_pagos y se agrega la columna ID_ENTIDAD
ALTER TABLE mdt_pagoservicios.lista_servicios_pagos ADD id_entidad NUMBER DEFAULT 0;
COMMENT ON COLUMN mdt_pagoservicios.lista_servicios_pagos.id_entidad IS 'Codigo de la entidad';

---Se actualiza la tabla: mdt_pagoservicios.lista_servicios_pagos para agregar el ID_ENTIDAD a ETAPA, MUNICIPIO MACAS y ERRSSA
UPDATE mdt_pagoservicios.lista_servicios_pagos SET id_entidad = 100 WHERE id = 2; --MUNICIPIO MACAS
UPDATE mdt_pagoservicios.lista_servicios_pagos SET id_entidad = 101 WHERE NOMBRE_REFERENCIA = 'ETAPA'; --ETAPA
UPDATE mdt_pagoservicios.lista_servicios_pagos SET id_entidad = 102 WHERE NOMBRE ='EERSSA'; --EMPRESA ELECT. LOJA
COMMIT;



-------PARTE II
--Productos Smart
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (41, systimestamp, 'PLAZO FIJO SMART', 4, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (42, systimestamp, 'CREDITO SMART', 4, 'A', to_date('31/12/2999','dd/mm/yyyy'));
insert into coopcrea.conf_tipo_comprobantes (codigo_comprobante, fdesde, descripcion, codigo_padre, estado, fhasta) values (43, systimestamp, 'AHORRO PROGRAMADO SMART', 4, 'A', to_date('31/12/2999','dd/mm/yyyy'));


--Para Desactivar: TODOS y AHORRO PROGRAMADO SMART
update coopcrea.conf_tipo_comprobantes set estado='I' where codigo_comprobante=1;
update coopcrea.conf_tipo_comprobantes set estado='I' where codigo_comprobante=43;


--MUNICIPIO CUENCA - EMOV
UPDATE mdt_pagoservicios.lista_servicios_pagos SET id_entidad = 1000 WHERE id =1; --MUNICIPIO CUENCA
UPDATE mdt_pagoservicios.lista_servicios_pagos SET id_entidad = 1001 WHERE id = 7; --EMOV

-- CENTRO SUR
UPDATE mdt_pagoservicios.lista_servicios_pagos lp SET lp.ID_ENTIDAD = 1002 WHERE lp.ID = 4;

-- AGUA BANIOS
UPDATE mdt_pagoservicios.lista_servicios_pagos lp SET lp.ID_ENTIDAD = 1003 WHERE lp.ID = 8;

