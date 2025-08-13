--------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 05-FEBREO-2024

-- Descripcion: Billetera Externa: CORAL HIPERMERCADOS
--------------------------------------------------------------------------------

spool DML_BilleteraMovilExterna.log

/*--------------------------------------------------------------------------------------------------------------------------
                           SE CREA USUARIO DE APLICACION PARA CORAL HIPERMERCADOS
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.conf_usuarios_aplicacion (
    codigo_usr_aplicacion,
    usuario,
    codigo_sucursal,
    descripcion,
    rol,
    estado,
    fecha_sistema
) VALUES (
    7,
    'coral_hipermercados',
    '0',
    'Usuario para billetera externa. Coral Hipermercados',
    'R',
    'A',
    systimestamp
);

/*--------------------------------------------------------------------------------------------------------------------------
                           SE CREA USUARIO DE APLICACION PARA CORAL HIPERMERCADOS
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.conf_usuarios_aplicacion (
    codigo_usr_aplicacion,
    usuario,
    codigo_sucursal,
    descripcion,
    rol,
    estado,
    fecha_sistema
) VALUES (
    8,
    'lartizco',
    '0',
    'Usuario para billetera externa. Grupo Lartizco',
    'R',
    'A',
    systimestamp
);

COMMIT;
prompt Done. 
spool off