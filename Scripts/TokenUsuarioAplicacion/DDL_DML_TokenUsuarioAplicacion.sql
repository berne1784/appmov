CREATE TABLE coopcrea.conf_usuarios_aplicacion (
    codigo_usr_aplicacion NUMBER NOT NULL,
    usuario               VARCHAR2(30),
    codigo_sucursal       VARCHAR2(8),
    descripcion           VARCHAR2(150),
    rol                   VARCHAR2(1),
    estado                VARCHAR2(1),
    fecha_sistema         TIMESTAMP
);
--drop table coopcrea.conf_usuarios_aplicacion;
--Comentarios
COMMENT ON COLUMN coopcrea.conf_usuarios_aplicacion.codigo_usr_aplicacion IS 'Id del registro de usuario';
COMMENT ON COLUMN coopcrea.conf_usuarios_aplicacion.usuario IS 'Nombre del usuario que realiza la peticion al endpoint del Back APP';
COMMENT ON COLUMN coopcrea.conf_usuarios_aplicacion.codigo_sucursal IS 'Codigo de sucursal ADMINISTRACION';
COMMENT ON COLUMN coopcrea.conf_usuarios_aplicacion.descripcion IS 'Breve descripcion del usuario a crear';
COMMENT ON COLUMN coopcrea.conf_usuarios_aplicacion.rol IS 'El tipo de peticion que va a realizar el usuario. C.R.U.D. C=Create, R=Read, U=Update, D=Delete';
COMMENT ON COLUMN coopcrea.conf_usuarios_aplicacion.estado IS 'Estado del usuario. A=Activo, I=Inactivo';
COMMENT ON COLUMN coopcrea.conf_usuarios_aplicacion.fecha_sistema IS 'Fecha del sistema en el que se crea el usuario';

--Constraints
ALTER TABLE coopcrea.conf_usuarios_aplicacion ADD CONSTRAINT PK_COD_USR_APLICACION PRIMARY KEY (codigo_usr_aplicacion,usuario);
ALTER TABLE coopcrea.conf_usuarios_aplicacion ADD CONSTRAINT CK_ROL CHECK ( rol IN ( 'C', 'R', 'U', 'D' ) );
ALTER TABLE coopcrea.conf_usuarios_aplicacion ADD CONSTRAINT CK_ESTADOUSR CHECK ( estado IN ( 'A', 'I') );


---Insert Usuario Pago Programado
INSERT INTO coopcrea.conf_usuarios_aplicacion (
    codigo_usr_aplicacion,
    usuario,
    codigo_sucursal,
    descripcion,
    rol,
    estado,
    fecha_sistema
) VALUES (
    (
        SELECT
            nvl(MAX(codigo_usr_aplicacion), 0) + 1
        FROM
            coopcrea.conf_usuarios_aplicacion
    ),
    'usrpagosprogramados',
    '0',
    'Usuario que realiza peticion al Back de la App, con rol solo de Lectura',
    'R',
    'A',
    systimestamp
);

---Insert Usuario VIMACOOP
INSERT INTO coopcrea.conf_usuarios_aplicacion (
    codigo_usr_aplicacion,
    usuario,
    codigo_sucursal,
    descripcion,
    rol,
    estado,
    fecha_sistema
) VALUES (
    (
        SELECT
            nvl(MAX(codigo_usr_aplicacion), 0) + 1
        FROM
            coopcrea.conf_usuarios_aplicacion
    ),
    'usrvimacoop',
    '0',
    'Usuario que realiza peticion al Back de la App, con rol solo de Lectura',
    'R',
    'A',
    systimestamp
);

---Insert Usuario Generacion Comprobantes
INSERT INTO coopcrea.conf_usuarios_aplicacion (
    codigo_usr_aplicacion,
    usuario,
    codigo_sucursal,
    descripcion,
    rol,
    estado,
    fecha_sistema
) VALUES (
    (
        SELECT
            nvl(MAX(codigo_usr_aplicacion), 0) + 1
        FROM
            coopcrea.conf_usuarios_aplicacion
    ),
    'usrgeneracomprobantes',
    '0',
    'Usuario que realiza peticion al Back de la App, con rol solo de Lectura',
    'R',
    'A',
    systimestamp
);
select *  from coopcrea.conf_usuarios_aplicacion;
--truncate table coopcrea.conf_usuarios_aplicacion;

select *
from coopcrea.conf_usuarios_aplicacion
where usuario = 'usrpagosprogramados'
and estado = 'A'
and rol = 'R';
