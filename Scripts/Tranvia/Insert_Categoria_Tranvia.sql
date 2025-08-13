select * from socios;

select * from MDT_PAGOSERVICIOS.categorias_servicios_pagos order by codigo_categoria;

---Insert Categoria Tranvía
INSERT INTO mdt_pagoservicios.categorias_servicios_pagos (
    codigo_categoria,
    tipo,
    cantidad_acceso,
    nombre,
    descripcion,
    icono,
    route,
    estilos,
    favorito,
    titulo,
    codigo_servicio,
    titulo_referencia,
    placeholder_referencia,
    estado
) VALUES (
    15,
    'Tranvía Cuenca',
    10000,
    'Tranvía Cuenca',
    'Tickets Virtuales',
    './assets/resources/Tranvia.png',
    'tabs/pagoAgil/tran-via',
    'icono-circulo-crea municipios',
    'iconofavorito',
    'Tranvía Cuenca',
    NULL,
    NULL,
    NULL,
    'A'
);