-----------------------------------------------
-- Creado por: Ing. Sergio Pallazhco
-- Fecha creacion: 05-01-2023
-- Descripcion: Notificaciones de aceptación terminos y condiciones de la app
------------------------------------------------

spool DDL_RegistroTerminosCondiciones.log

/*--------------------------------------------------------------------------------------------------------------------------
                   registrar terminos y condiciones
*--------------------------------------------------------------------------------------------------------------------------*/

INSERT INTO COOPCREA.CONF_PLANTILLAS_ENVIO_CORREOS (CODIGO_MAIL, DESCRIPCION_MAIL, CORREO_ENVIA, ASUNTO, TITULO, CUERPO, SERVIDOR_CORREO_SALIENTE, PUERTO, PAGINA_WEB, EMAIL_CONTACTENOS, IMAGEN_ENCABEZADO_EMPRESA, CONTRASENA, IMAGEN_PIE) VALUES (11, 'E-MAIL ACEPTACION CONTRATO', 'notificaciones@crea.fin.ec', 'TERMINOS Y CONDICIONES APP CREA', null, '<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <style>
        *
        .container {
            width: 50%;
            padding: 15px;
        }

        .content {
            margin: 0 auto;
            width: 60%;
            background: #fafafa;
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="content">
            <div>
                <p class="x_MsoNormal"><img data-imagetype="External"
                        src="https://ws.crea.fin.ec/CDN/header-correo.jpeg" border="0"
                        id="x__x0000_i1027" style="width:250px !important; height:25px !important"></p>
                    </br></br>
                <div>
                    <p class="x_m-300661015081756436socio">Estimad@ soci@:</br> <b>{{NOMBRESAPELLIDOS}}</b></p>
                    <div>
                        <p class="x_MsoNormal">Cooperativa CREA, envía adjunto el documento con los términos y condiciones para la usabilidad de APP CREAMóvil y CREA en Línea. <b><span
                            aria-hidden="true"><br aria-hidden="true">Para consultas por favor comunicarse con nuestro Contac Center 075005500.</p>
                    </div>
                </div>
            </br></br>
                <div>
                    <p class="x_MsoNormal"><img data-imagetype="External"
                            src="https://ws.crea.fin.ec/CDN/footer-correo.png" border="0"
                            id="x__x0000_i1026" style="width:5in; height:1in">
                        </br>
                            <img data-imagetype="External"
                            src="https://ws.crea.fin.ec/CDN/tarjeta-animacion.gif" border="0"
                            id="x__x0000_i1025" style="width:2.0833in; height:1.177in"></p>
                </div>
            </div>
        </div>
    </div>
</body>
</html>', 'smtp.office365.com', 587, 'www.crea.fin.ec', 'info@crea.fin.ec', 'https://vimasistem.com/cooperativas_img/banner-mail-crea.png', 'Yealink.2023', 'https://vimasistem.com/assets/img/logo-vimasistem-fondo.jpg');



UPDATE WEB_CONFIGURACION SET ESTADO = 'D' WHERE CODIGO = 1;


COMMIT;
prompt Done. 
spool off