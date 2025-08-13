    UPDATE  Conf_Plantillas_Envio_Correos SET
     SERVIDOR_CORREO_SALIENTE = 'smtp.ckpnd.com',
     PUERTO = 2525,
     CORREO_ENVIA =  'creavirtual@crea.fin.ec',
     CONTRASENA = 'C6G30ls9vZ'
     WHERE codigo_mail=12;
    COMMIT;