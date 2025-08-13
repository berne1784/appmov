INSERT INTO WEB_CONFIGURACION (CODIGO, CONTRATO, ESTADO, DESCRIPCION) VALUES (17,'OK', 'A', ' TABLA DE SERVICIOS DIFERENCIADO PARA TC');
INSERT INTO WEB_CONFIGURACION (CODIGO, CONTRATO, ESTADO, DESCRIPCION) VALUES (18,'OK ', 'A', ' TABLA DE SERVICIOS DIFERENCIADO PARA TC V2');

--Codigo html
/*
<!DOCTYPE html>
<html>
	<head>
		<meta charset="utf-8" />
		<meta http-equiv="X-UA-Compatible" content="IE=edge">
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<style>
			table, td, th {
				border: 1px solid;
			}

			table {
				width: 100%;
				border-collapse: collapse;
			}

			th {
				height: 25px;
			}

			.text-center {
				text-align: center;
			}

			.left {
				float: left;
			}

			.right {
				text-align: right;
			}
		</style>

	</head>
	<body>
		<table>
			<col>
			<col>
			<colgroup span="3"></colgroup>
			<thead>
				<tr>
					<th rowspan="2">Servicio Genérico</th>
					<th colspan="2" scope="colgroup">Servicios con cargos diferenciado</th>
					<th rowspan="2">Valor</th>
				</tr>
				<tr>
					<th>Nombre del servicio</th>
					<th>Rango</th>
				</tr>
			</thead>
			<tbody>
				<tr>
					<td rowspan="7" scope="rowgroup" class="text-center">Avances de efectivo con Tarjeta de Crédito</td>
					<td rowspan="7" scope="rowgroup" class="text-center">App/Web</td>
					<td scope="row" class="text-center">$ 0.01 - $ 100,00</td>
					<td scope="row" class="right"><span class="left">$ </span>4,46</td>
				</tr>
				<tr>
					<td scope="row" class="text-center">$ 100,01 - $ 200,00</td>
					<td scope="row" class="right"><span class="left">$</span>8,93</td>
				</tr>
				<tr>
					<td scope="row" class="text-center">$ 200,01 - $ 300,00</td>
					<td scope="row" class="right"><span class="left">$</span>13,39</td>
				</tr>
				<tr>
					<td scope="row" class="text-center">$ 300,01 - $ 500,00</td>
					<td scope="row" class="right"><span class="left">$</span>17,86</td>
				</tr>
				<tr>
					<td scope="row" class="text-center">$ 500,01 - $ 700,00</td>
					<td scope="row" class="right"><span class="left">$</span>22,32</td>
				</tr>
				<tr>
					<td scope="row" class="text-center">$ 700,01 - $ 1.000,00</td>
					<td scope="row" class="right"><span class="left">$</span>26,79</td>
				</tr>
				<tr>
					<td scope="row" class="text-center">a partir de $ 1.000,01</td>
					<td scope="row" class="right"><span class="left">$</span>31,25</td>
				</tr>
			</tbody>
		</table>
	</body>
</html>    
*/
    
SELECT * FROM WEB_CONFIGURACION ORDER BY codigo;
