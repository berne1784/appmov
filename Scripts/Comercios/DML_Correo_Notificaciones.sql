--Cambiar usuario y contraseña de correo

INSERT INTO COOPCREA.CONF_PLANTILLAS_ENVIO_CORREOS (CODIGO_MAIL, DESCRIPCION_MAIL, CORREO_ENVIA, ASUNTO, TITULO, CUERPO, SERVIDOR_CORREO_SALIENTE, PUERTO, PAGINA_WEB, EMAIL_CONTACTENOS, IMAGEN_ENCABEZADO_EMPRESA, CONTRASENA, IMAGEN_PIE) VALUES (13, 'E-MAIL SOLICITUD AFILIACION', 'creavirtual@crea.fin.ec', 'Comercios Afiliados', null, '<!DOCTYPE html> <html> <head> <meta charset="utf-8" /> <meta http-equiv="X-UA-Compatible" content="IE=edge"> <meta name="viewport" content="width=device-width, initial-scale=1.0"> <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.1.0/css/brands.css" integrity="sha384-7xAnn7Zm3QC1jFjVc1A6v/toepoG3JXboQYzbM0jrPzou9OFXm/fY6Z/XiIebl/k" crossorigin="anonymous"> <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.1.0/css/fontawesome.css" integrity="sha384-ozJwkrqb90Oa3ZNb+yKFW2lToAWYdTiF1vt8JiH5ptTGHTGcN7qdoR1F95e0kYyG" crossorigin="anonymous"> <style> * { margin: 0; padding: 0; -webkit-box-sizing: border-box; box-sizing: border-box; font-family: sans-serif } .container { width: 100%; padding: 15px } .container .content { margin: 0 auto; max-width: 530px; background: #fafafa } .container .content .logo { width: 100%; margin-bottom: 15px } .container .content .logo img { width: 100%; display: block } .container .content .txt { padding: 20px } .container .content .txt h1 { font-size: 20px; font-weight: 500; margin-bottom: 12px; /* letter-spacing: 2px */ } .container .content .txt p, .container .content .txt span { font-size: 16px; margin-bottom: 10px; text-align: justify; /* letter-spacing: 1px; */ /* color: #6d6d6d */ } .container .content .txt p:last-child { margin-bottom: none } .container .content .txt .field { width: 100% } .container .content .txt .field h2 { font-size: 14px; font-weight: 300; /* letter-spacing: 2px; */ padding: 6px 12px; padding-top: 8px; color: #FFF; background: #005aba; max-width: 160px; text-align: center; border-top-right-radius: 8px; border-top-left-radius: 8px } .container .content .txt .field .mensaje { border: 1px solid #005aba; padding: 8px; padding-bottom: 0; width: 100%; height: 100%; } .container .content .footer { border-top: 1px solid #efefef; width: 100%; margin-top: 15px; padding: 10px; background: #f5f5f5 } .container .content .footer p { font-size: 12px; width: 100%; text-align: center; color: #575757; margin-bottom: 2px } .container .content .footer p a { color: #22559c } .container .content .footer p b { font-weight: 500 } .container .content .footer .icons { width: 100%; display: -webkit-box; display: -ms-flexbox; display: flex; margin-top: 5px; -webkit-box-pack: center; -ms-flex-pack: center; justify-content: center } .container .content .footer .icons a { color: #797979; font-size: 22px; margin-right: 5px } .container .content .footer .icons a:last-child { margin-right: none } .container .content .developed { width: 100%; padding: 5px; text-align: center; background: #efefef } .container .content .developed p { color: #4e4e4e; font-size: 12px; margin-bottom: 3px } .container .content .developed p a img { display: inline-block; width: 75px } </style> </head>
<body>
<div class="container">
<div class="content">
<div class="logo"><img width="600" src="https://ws.crea.fin.ec/CDN/header-correo.jpeg"></div>
<div class="txt" style="width: 100%;">
<div class="field">
<h2>Solicitud de afiliación a comercios</h2>
<div class="mensaje">
<p>CREA informa que el COMERCIO %NAME_STORE% está interesado en formar parte de los establecimientos afiliados para pago mediante QR.<br>
<ul>
<li style="margin-left: 20px;">Nombre del Socio: %NAME_AFFILIATED%</li>
<li style="margin-left: 20px;">Teléfono: %CELLPHONE%</li>
<li style="margin-left: 20px;">Ciudad: %CITY%</li>
<li style="margin-left: 20px;">Dirección: %ADRRESS%</li>
</ul>
</p>
</div>
</div>
</div>
<div>
<p class="x_x_MsoNormal">
<img data-imagetype="External" width="400"
src="https://ws.crea.fin.ec/CDN/footer-correo.png" border="0" id="x_x__x0000_i1026"> 
<img data-imagetype="External"  style="width: 20%;"
src="https://ws.crea.fin.ec/CDN/tarjeta-animacion.gif" border="0" id="x_x__x0000_i1025">
</p>
</br>
<p style="color: #22559c; font-size: 72%;">
Llévela a todas partes pague donde quiera y controle sus consumos de inmediato.
</p>
</div>
</div>
</div>
</body>
</html>', 'smtp.ckpnd.com', 2525, 'www.crea.fin.ec', 'dizquierdo@crea.fin.ec,nmarquez@crea.fin.ec,jcaguana@crea.fin.ec,spallazhco@crea.fin.ec', 'https://vimasistem.com/cooperativas_img/banner-mail-crea.png', 'C6G30ls9vZ', 'https://vimasistem.com/assets/img/logo-vimasistem-fondo.jpg');

-- Modificar tabla CAPTA_BILLELECT_CATEGORIA

ALTER TABLE COOPCREA.CAPTA_BILLELECT_CATEGORIA ADD ESTILOS NVARCHAR2(60);
ALTER TABLE COOPCREA.CAPTA_BILLELECT_CATEGORIA ADD ICONO NVARCHAR2(200);
ALTER TABLE COOPCREA.CAPTA_BILLELECT_CATEGORIA ADD INFORMACION NVARCHAR2(500);


UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'telefoniafija', t.ICONO='./assets/icons/pagoAgil/alimentacion.svg', t.INFORMACION='Restaurantes, delivery' WHERE t.CODIGO_CAT = 1;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'sri', t.ICONO='./assets/icons/pagoAgil/educacion.svg', t.INFORMACION='Escuelas, academias' WHERE t.CODIGO_CAT = 2;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'pensionesalimenticas', t.ICONO='./assets/icons/pagoAgil/salud.svg', t.INFORMACION='Gym, hospitales, clinicas' WHERE t.CODIGO_CAT = 3;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'pagovehicular', t.ICONO='./assets/icons/pagoAgil/bellaza.svg', t.INFORMACION='Peluquerias, spa' WHERE t.CODIGO_CAT = 4;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'municipios', t.ICONO='./assets/icons/pagoAgil/autos.svg', t.INFORMACION='Mecánicas, repuestos, llantas, mantenimiento' WHERE t.CODIGO_CAT = 5;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'ieespagos', t.ICONO='./assets/icons/pagoAgil/hogar.svg', t.INFORMACION='Bazares' WHERE t.CODIGO_CAT = 6;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'catalagoproductos', t.ICONO='./assets/icons/pagoAgil/entretenimiento.svg', t.INFORMACION='Agencia de viajes' WHERE t.CODIGO_CAT = 7;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'catalagoproductos', t.ICONO='./assets/icons/pagoAgil/vestimenta.svg', t.INFORMACION='Boutiques, calzado' WHERE t.CODIGO_CAT = 8;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'empresasprivadas', t.ICONO='./assets/icons/pagoAgil/industrias.svg', t.INFORMACION='Fábricas y combustibles' WHERE t.CODIGO_CAT = 9;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'municipios', t.ICONO='./assets/icons/pagoAgil/trasporte.png', t.INFORMACION='Servicio de movilización y maquinaria' WHERE t.CODIGO_CAT = 10;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'energiaelectrica', t.ICONO='./assets/icons/pagoAgil/tecnologia.png', t.INFORMACION='Equipos tecnológicos e internet' WHERE t.CODIGO_CAT = 11;
UPDATE COOPCREA.CAPTA_BILLELECT_CATEGORIA t SET t.ESTILOS = 'pensionesalimenticas', t.ICONO='./assets/icons/pagoAgil/profecional.png', t.INFORMACION='Actividades de terceros' WHERE t.CODIGO_CAT = 12;


-- Habilitar o desabilitar la opcion comercios afiliados
INSERT INTO coopcrea.conf_parametrizaciones_sistema (
    codigo_parametrizacion_sistema,
    fdesde,
    id_parametro_sistema,
    tipo,
    vtexto,
    vnumero,
    vfecha,
    fhasta,
    descripcion,
    codigo_canal,
    codigo_producto,
    codigo_empresa,
    codigo_moneda,
    codigo_act_financiera
) VALUES (
    (select nvl(max(codigo_parametrizacion_sistema),0) + 1 from coopcrea.conf_parametrizaciones_sistema),
    systimestamp,
    'COMERCIOS_AFILIADOS',
    'T',
    'COMERCIOS:0',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Parametrizacion de comercios afiliados',
    1,
    103,
    1,
    1,
    5
);