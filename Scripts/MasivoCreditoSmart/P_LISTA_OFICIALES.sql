PROCEDURE P_LISTA_OFICIALES(Pv_error             out varchar2,
                              C_LISTA_OFICIALES     out ref_cursor)
	IS
	BEGIN
		open C_LISTA_OFICIALES FOR
		select
			sus.CODIGO_USUARIO,
			sus.USU_APELLIDOS,
			sus.USU_NOMBRES,
			sus.USU_CARGO,
			sus.CODIGO_SUCURSAL,
			sus.EMAIL,
			sus.USER_DIRECTORIO_ACTIVO
			FROM sifv_usuarios_sistema sus
			WHERE sus.ESTADO = 'A'
			AND sus.USU_FECHA_EXPIRACION > sysdate
			AND sus.CODIGO_USUARIO IN(
			select
			sur.CODIGO_USUARIO
			from SIFV_USUARIOS_ROLES sur
			WHERE sur.CODIGO_ROL = 'OFC_SR'
			OR sur.CODIGO_ROL = 'OFC_JR'
			OR  sur.CODIGO_ROL = 'NAT_FIN'
			OR sur.CODIGO_USUARIO = 585 -- Solicitud Magaly Marquez 22-12-2022
			OR sur.CODIGO_USUARIO = 807 -- Solicitud Magaly Marquez 18-1-2023
			OR sur.CODIGO_USUARIO = 998 -- Solicitud Magaly Marquez 11-1-2024 Remplazo Antonieta Pozo
			);
		
	EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: ' || sqlerrm;
  END P_LISTA_OFICIALES; 