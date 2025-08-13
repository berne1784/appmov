--------------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla, Ing. Diana Sinchi
-- Fecha creacion: 14-MARZO-2023
-- Descripcion: Scripts para pagos programados
--------------------------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                DML: SE ACTUALIZA LOS CODIGOS DE SERVICIOS (CONSULTAS, PAGOS Y REVERSO) EM
*--------------------------------------------------------------------------------------------------------------------------*/
update mdt_pagoservicios.mdt_codigos_mediator set servicio_consulta=1000, servicio_pago=2000, servicio_reverso=3000 where id_entidad=100;
update mdt_pagoservicios.mdt_codigos_mediator set servicio_consulta=1000, servicio_pago=2000, servicio_reverso=3000 where id_entidad=101;
update mdt_pagoservicios.mdt_codigos_mediator set servicio_consulta=1000, servicio_pago=2000, servicio_reverso=3000 where id_entidad=102;

/*--------------------------------------------------------------------------------------------------------------------------
                                DML: Insert Formas de Pago
*--------------------------------------------------------------------------------------------------------------------------*/


INSERT INTO mdt_pagoservicios.forma_pago (
    id_formapago,
    descripcion,
    siglas,
    activo
) VALUES (
    1,
    'DEBITO A LA CUENTA',
    'DEB',
    1
);

INSERT INTO mdt_pagoservicios.forma_pago (
    id_formapago,
    descripcion,
    siglas,
    activo
) VALUES (
    2,
    'TARJETA DE CREDITO',
    'TC',
    1
);


/*--------------------------------------------------------------------------------------------------------------------------
                                        Menu APP - Pagos Programados
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS
(CODIGO_CATEGORIA, TIPO, CANTIDAD_ACCESO, NOMBRE, DESCRIPCION, ICONO, ROUTE, ESTILOS, FAVORITO, TITULO, CODIGO_SERVICIO, TITULO_REFERENCIA, PLACEHOLDER_REFERENCIA, ESTADO)
VALUES(16, 'Pagos Programados', 0, 'Pagos Programados', 'Pagos de servicios con pago programado', './assets/icons/pagos/Grupos/RECAUDACIONCONVENIOS.svg', '/tabs/pagos/pagos-programados', 'catalagoproductos', 'iconofavorito', 'Pagos Programados', '20', 'Número de identificación', NULL, 'A');

/*--------------------------------------------------------------------------------------------------------------------------
                                        DML CATEGORIAS DE SERVICIOS EN MEDIATOR
*--------------------------------------------------------------------------------------------------------------------------*/

UPDATE MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS
SET EXTREME_MEDIATOR=1, CODIGO_TRANSACCION='10000'
WHERE CODIGO_CATEGORIA=1;

UPDATE MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS
SET EXTREME_MEDIATOR=1, CODIGO_TRANSACCION='10100'
WHERE CODIGO_CATEGORIA=2;

UPDATE MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS
SET EXTREME_MEDIATOR=1, CODIGO_TRANSACCION='10300'
WHERE CODIGO_CATEGORIA=3;

UPDATE MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS
SET EXTREME_MEDIATOR=1
WHERE CODIGO_CATEGORIA=10;

UPDATE MDT_PAGOSERVICIOS.CATEGORIAS_SERVICIOS_PAGOS
SET EXTREME_MEDIATOR=1
WHERE CODIGO_CATEGORIA=11;

/*--------------------------------------------------------------------------------------------------------------------------
                                        DML SERVICIOS EN MEDIATOR
*--------------------------------------------------------------------------------------------------------------------------*/

UPDATE MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS
SET ID_ENTIDAD_MEDIATOR='100'
WHERE ID=2;

UPDATE MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS
SET ID_ENTIDAD_MEDIATOR='101'
WHERE ID=3;

UPDATE MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS
SET ID_ENTIDAD_MEDIATOR='101'
WHERE ID=6;

UPDATE MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS
SET ID_ENTIDAD_MEDIATOR='101'
WHERE ID=13;

UPDATE MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS
SET ID_ENTIDAD_MEDIATOR='102'
WHERE ID=44;

UPDATE MDT_PAGOSERVICIOS.LISTA_SERVICIOS_PAGOS
SET ID_ENTIDAD_MEDIATOR='101'
WHERE ID=105;


--------------------------------------------------------------------------------------------------------------------------
--        Insert del contrato en la tabla de los registros del contrato
--------------------------------------------------------------------------------------------------------------------------
INSERT INTO COOPCREA.WEB_CONFIGURACION
(CODIGO, CONTRATO, ESTADO, DESCRIPCION)
VALUES(20, '<table id="tabla1" style="border: 1px solid; width: 25%; margin-bottom: 5%; border-collapse: collapse; margin: auto">
	<thead>
		<tr>
			<th style="border: 1px solid;"><b>PRODUCTO<b></th>
			<th style="border: 1px solid;"><b>PAGOS PROGRAMADOS<b></th>
		</tr>
	</thead>
	<tbody>
		<tr>
			<td style="border: 1px solid; text-align: center;"><b>TIPO SOCIO<b></td>
			<td style="border: 1px solid; text-align: right;"><span style="float: left"></span>&TIPO_SOCIO&</td>
		</tr>
		<tr>
			<td style="border: 1px solid; text-align: center;"><b>&AHORRO_TARJETA&<b></td>
			<td style="border: 1px solid; text-align: right;"><span style="float: left"></span>&RESP_AHORRO_TARJETA&</td>
		</tr>
		<tr>
			<td style="border: 1px solid; text-align: center;"><b>&NUMERO_TARJETA&<b></td>
			<td style="border: 1px solid; text-align: right;"><span style="float: left"></span>&NUMERO_CUENTA_TARJETA&</td>
		</tr>
		<tr>
			<td style="border: 1px solid; text-align: center;"><b>TIPO DE CUENTA<b></td>
			<td style="border: 1px solid; text-align: right;"><span style="float: left"></span>&TIPO_CUENTA&</td>
		</tr>
		<tr>
			<td style="border: 1px solid; text-align: center;"><b>CANAL DE PAGO<b></td>
			<td style="border: 1px solid; text-align: right;"><span style="float: left"></span>&TIPO_CANAL&</td>
		</tr>
		<tr>
			<td style="border: 1px solid; text-align: center;"><b>SERVICIO DE<b></td>
			<td style="border: 1px solid; text-align: right;"><span style="float: left"></span>&CATEGORIA_CONTRATO&</td>
		</tr>
		<tr>
			<td style="border: 1px solid; text-align: center;"><b>EMPRESA<b></td>
			<td style="border: 1px solid; text-align: right;"><span style="float: left"></span>&SERVICIO_CONTRATO&</td>
		</tr>
	</tbody>
</table>
<p>En la ciudad de Cuenca, a los &DIA_CONTRATO& días del mes de &MES_CONTRATO& del año &ANIO_CONTRATO&, comparece, por una parte, la Cooperativa de Ahorro y Crédito CREA., en adelante “La Cooperativa o CREA”; y, por otra parte, comparece &NOMBRE_SOCIO& con cédula de ciudadanía número &NUMERO_ID& en adelante “El Socio” o “Titular”. Los comparecientes de forma conjunta podrán ser denominadas como “Las partes” quienes libre y voluntariamente declaran haber leído el presente instrumento y aceptar íntegramente las condiciones que se encuentran contenidas al tenor de las siguientes cláusulas:</p>
<p><b>CLÁUSULA PRIMERA: ANTECEDENTES:</b></p>
<p>1.	La COOPERATIVA DE AHORRO Y CRÉDITO “CREA” LTDA., tiene entre sus objetivos la prestación de servicios de recaudación, cobro de valores y/o títulos representativos de una obligación de pago a favor de terceros, mediante &FORMA_PAGO& que mantiene el socio de la Cooperativa CREA. Servicios que podrán acceder por medio de sus plataformas virtuales, aplicativo celular “CREAmovil”, web transaccional “CREA EN LINEA”, los que en adelante se denominarán “servicios electrónicos”.</p>
<p>2.	Es de interés del SOCIO contratar la prestación del servicio de recaudación y cobro de facturas, pagos que serán realizados mediante &FORMA_PAGO2& que mantiene en la Cooperativa de Ahorro y Crédito CREA Ltda. El Consumo será destinado para el pago del servicio de &CATEGORIA_CONTRATO& prestado por &SERVICIO_CONTRATO&, que corresponde al código &REFERENCIA_CONTRATO&.</p> 
<p>3.	Dentro del presente instrumento, se establece los términos y  condiciones de prestación del servicio de recaudación el cual el socio declara haber entendido en su totalidad.</p> 
<p><b>CLÁUSULA SEGUNDA: OBJETO. –</b> La Cooperativa CREA realizará la recaudación y pago de facturas a favor de terceros de los servicios que el socio solicite sean cancelados de manera mensual.</p>
<p>El SOCIO/CLIENTE podrá autorizar la recaudación, consumo, cobro y débito de obligaciones propias o aquellas en las cuales el deudor sea un tercero.</p> 
<p><b>CLÁUSULA TERCERA: COMISIONES DEL SERVICIO RECAUDACION. -</b>  La comisión del servicio de recaudación se regirá conforme lo determinado en la ley y constará en el tarifario publicado en la página web de la Cooperativa www.crea.fin.ec o, en los tarifarios que se encuentran de manera física en las oficinas. </p>
<p>El socio conoce que las tarifas divulgadas por la Cooperativa serán de inmediata aplicación. El socio conoce su obligación de revisar el tarifario por medio de los canales oficiales de la Cooperativa.</p>
<p><b>CLÁUSULA CUARTA: CONDICIONES GENERALES DEL SERVICIO . - </p></b>
<p>1.	Es única y exclusiva responsabilidad del Socio, la entrega de información que sea necesaria para la prestación del servicio de recaudación. Por lo tanto, es obligación del socio mantener el saldo o cupo disponible a fin de efectuar el pago requerido; caso contrario, la Cooperativa no está obligada a proceder con el débito y correspondiente pago.</p>  
<p>2.	En caso de existir operaciones o instrucciones derivadas de este contrato que requieran ser anuladas o modificadas deberá de ser solicitadas o realizadas  inmediatamente por el socio, caso contrario las acreditaciones o pagos realizados, serán única y exclusiva responsabilidad del SOCIO. Para lo cual, las partes aclaran que la responsabilidad de la Cooperativa se limita a la ejecución diligente de dichas instrucciones derivadas del presente contrato.</p> 
<p>3.	El pago se considera realizado en la fecha en la que se disponga de &TIPO_PAGO& suficiente para que se realice el débito respectivo. Se entiende como fondos disponibles, aquellos que no están sujetos a retención o bloqueo.</p>
<p>4.	La COOPERATIVA no asumirá responsabilidad alguna por los pagos que no pueda efectuar el SOCIO/ CLIENTE a causa de defecto en la información, errores emitidos por el socio o  falta de &TIPO_PAGO&.</p>
<p>5.	La COOPERATIVA estará obligado a cumplir con las condiciones del presente contrato, salvo caso fortuito o fuerza mayor o de causa no imputable a la COOPERATIVA que imposibiliten su cumplimiento.</p>
<p>6.	Según las necesidades de la COOPERATIVA, se podrá variar el diseño y operatividad del presente servicio; de igual manera, se podrá ampliar sus servicios. Situación que será comunicada al SOCIO a través de los canales disponibles de la Cooperativa. </p>
<p>7.	Las partes expresamente estipulan que el cargo por consumo a la tarjeta de crédito y pago objeto de este contrato no podrá ser efectuado de manera parcial, siendo obligación del SOCIO/CLIENTE mantener saldo suficiente el cual permita cancelar el valor total adeudado. La COOPERATIVA no efectuará pagos parciales, dicho consumo constará en el estado de cuenta correspondiente.</p> 
<p>8.	La Cooperativa no será responsable por los consumos, pagos efectuados ni las acciones que se desprendan del uso indebido de la tarjeta de crédito.</p>
<p>9.	En tal sentido, cualquier reclamo que pudiese surgir respecto al monto de los valores o  cobros ejecutados o no ejecutados deberán ser planteados directamente a la empresa, siempre que la transferencia por parte de la COOPERATIVA hubiera sido efectuada satisfactoriamente.</p>
<p>Autorizaciones:</p> 
<p>El socio autoriza el débito de los valores que tenga pendiente por los servicios de la empresa. </p>
<p>El socio autoriza que en caso de que no registre saldo o cupo durante tres meses consecutivos el presente contrato termine de manera unilateral, sin que esto suponga incumplimiento alguno por parte de la Cooperativa.</p> 
<p>El Socio conoce y acepta que se le notificar&aacute por medio de su correo electr&oacutenico registrado dos veces en el mes los intentos de pago generados por la Cooperativa.</p>
<p>1.	El socio acepta que se envíe a su correo electrónico todas las notificaciones respectos a: a) la aceptación del presente contrato de pago programado; b) Notificaciones de pago , c) reversos, d) comprobantes de pago, e) terminación de contrato.</p>
<p><b>CLÁUSULA QUINTA: COMUNICACIONES Y NOTIFICACIONES ELECTRÓNICAS ENTRE CREA Y EL SOCIO: </b> El socio acepta que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos, así como movimientos y transacciones que realice utilizando dichas plataformas lo hará de forma electrónica, al correo electrónico &CORREO_ELECTRONICO& considerando que entiende que los términos y condiciones de este acuerdo son, en su totalidad, de manera electrónica.</p>
<p><b>CLÁUSULA SEXTA: VIGENCIA. –</b> El presente instrumento entrará en vigencia a partir de la fecha de su aceptación y tendrá una duración &HASTA_EL& &FECHA_FIN_CONTRATO&. El socio podrá dar por terminado el presente instrumento en cualquier momento, pudiendo hacerlo de manera directa mediante los servicios electrónicos CREAmóvil,  CREAvirtual o de manera directa en cualquiera de la oficinas de la Cooperativa. </p>
<p><b>CLÁUSULA SÉPTIMA: CAUSAS DE TERMINACIÓN DEL CONTRARO. -</b> El presente contrato podrá terminar:</p>
<p>1. Por mutuo acuerdo de las partes; y,</p>
<p>2. Por declaración unilateral de una de las partes en caso de incumplimiento de una o más de las obligaciones que emanan de este instrumento. </p>
<p>3. Las demás establecidas en este contrato. </p>
<p><b>CLÁUSULA OCTAVA: CONTROVERSIAS: </b> En el caso de controversias en la ejecución de este contrato, las partes renuncian fuero y domicilio y se someterán expresamente a los jueces y tribunales competentes de la ciudad de Cuenca, provincia del Azuay y al trámite establecido en la ley.</p>
<p><b>CLÁUSULA NOVENA: ACEPTACIÓN: </b> Las partes declaran aceptar en su totalidad y de manera expresa, el contenido de las cláusulas establecidas en el presente instrumento, por haber sido elaborado en seguridad de sus intereses; y, declaran expresamente estar de acuerdo en el contenido de todas y cada una de las cláusulas precedentes a cuyas estipulaciones se someten.</p>
<p><em>&NOMBRE_SOCIO&</em></p>
<p>________________________________</p>
<p><b>ACEPTADO POR: </b>&NOMBRE_SOCIO&</p>
<p><b>CEDULA: </b>&NUMERO_ID&</p>', 'A', 'CONTRATO DE PAGO PROGRAMADO');
