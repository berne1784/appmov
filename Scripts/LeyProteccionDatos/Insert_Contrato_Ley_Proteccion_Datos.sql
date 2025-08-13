-- Procedimiento
declare
  -- Variable Local
  i clob;

begin
  -- Variable
i := '<center><b>Consentimiento para el tratamiento de datos personales de la Cooperativa de Ahorro y Crédito CREA LTDA.</b></center><br><br>
<div style="text-align: justify;">Yo, &NOMBRE_SOCIO&  con identificación &CEDULA& declaro que he leido la política completa de protección de datos personales en <a href="https://crea.fin.ec/wp-content/uploads/2023/08/POLITICA-PROTECCION-DE-DATOS-V.1-29-DE-AGOSTO-.pdf">https://crea.fin.ec/wp-content/uploads/2023/08/POLITICA-PROTECCION-DE-DATOS-V.1-29-DE-AGOSTO-.pdf</a> por tanto, doy mi consentimiento y autorización de manera libre, específica, informada e inequívoca, para que la Cooperativa CREA realice el tratamiento de mis datos personales, incluyendo los datos crediticios, sensibles y cualquier otro que hubiese entregado ya sea, de mi o de mi representada, abarcando aquellos datos que pueda entregar posteriormente o que la Cooperativa llegue a tener o haya tenido acceso.
<br><br>
Para ejercer mis derechos como el acceso, rectificación, oposición, supresión, limitación del tratamiento, portabilidad, no ser objeto de decisiones individualizadas y cualquier otro contemplado en la Ley Orgánica de Protección de Datos Personales, así como mi derecho a revocar mi consentimiento, estoy informado que puedo dirigir al delegado de protección de datos personales a la dirección de correo electrónico protecciondedatos@crea.fin.ec o, mediante formato escrito entregado en las oficinas de la Cooperativa CREA.
<br><br>
Con esta manifestación de consentimiento declaro que: a) Conozco que la Cooperativa de Ahorro y Crédito CREA LTDA. es la responsable del tratamiento de mis datos personales. b) Que la finalidad es realizar intermediación financiera, de manera específica las detalladas en la política completa y las que sean legítimas conforme mi relación contractual. c) Conozco mis derechos y la forma de ejercer frente a la Cooperativa. d) El tiempo de conservación será mientras dura la relación contractual y conforme la normativa le obligue a la Cooperativa CREA a conservar mis datos. e) Todos los datos entregados a la Cooperativa son verdaderos y me comprometo a comunicar inmediatamente cualquier modificación sobre los mismos. f) Conozco que los datos personales deben ser exactos, íntegros, precisos, completos, comprobables, claros; y, de no ser así me comprometo a actualizar o rectificar conforme sea oportuno. g) Conozco y autorizo para que la Cooperativa CREA pueda comunicar y ceder mis datos a terceros para ofrecerme productos o servicios financieros, o cuando esté habilitado u obligado legalmente para hacerlo. Estoy en pleno conocimiento que en algunos casos esto puede implicar transferencias internacionales de datos, para lo cual la Coopertiva me ha manifestado que dará cumplimiento a lo previsto en la Ley Orgánica de Protección de Datos Personales. 
<br><br>
La Cooperativa no será responsable de los resultados derivados del procesamiento de información que se realicen como consecuencia de datos erróneos, incompletos, desactualizados o inexactos. 
Reconozco el derecho de la Cooperativa a limitar la relación comercial en el caso de que esta autorización sea revocada.
<br>
<br>
<br>
<center><em><b>&NOMBRE_SOCIO&</b></em></center>
<center>__________________________</center>
<center><b>SOCIO</b></center>
<br>
<br>
<p style="text-align: right">
<b>Versión: 001</b><br>
<b>Fecha: 29 de agosto de 2023</b></p>
</div>
';

INSERT INTO WEB_CONFIGURACION (CODIGO, CONTRATO, ESTADO, DESCRIPCION) VALUES (24, i, 'A', 'Consentimiento para el tratamiento de datos personales');

end;
