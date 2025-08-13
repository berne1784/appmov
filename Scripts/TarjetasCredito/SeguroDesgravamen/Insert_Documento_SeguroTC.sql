-- Procedimiento
declare
  -- Variable Local
  i clob;

begin
  -- Variable
i := '<center><b>PÓLIZA DE SEGURO DE VIDA COLECTIVA - DESGRAVAMEN TARJETA DE CRÉDITO</b></center><br><br>
<center><b>SOLICITUD DE SEGURO Y AUTORIZACIÓN DE DÉBITO</b></center><br><br>
El/la tarjetahabiente solicita a la Compañía de Seguros, la adhesión de forma expresa, libre y voluntariamente a la póliza de seguros vigente a la fecha de la solicitud de ingreso al seguro de vida colectiva desgravamen; y, designa como su Asesor de Seguros, al Asesor de Seguros contratado por la Cooperativa. Además, de acuerdo con los requisitos de asegurabilidad expresados en la póliza de seguros contratada, el tarjetahabiente se compromete a declarar objetivamente su estado de salud a la fecha de solicitud del seguro, bajo pena de nulidad relativa por declaración inexacta o reticente conforme consta en la normativa ecuatoriana que regula el Contrato del Seguro. 
<br><br>
El tarjetahabiente, de ser el caso, autoriza a la Compañía de Seguros, a realizar los chequeos y exámenes médicos necesarios para evaluar su estado de salud; por lo tanto, acepta que la compañía y luego de analizar la declaración de salud, los resultados de los chequeos y exámenes médicos, ésta se reserve el derecho de aceptar, limitar o rechazar la solicitud de adhesión al seguro o extraprimar la tasa de riesgo pactada en el contrato de seguros. 
<br><br>
El tarjetahabiente declara que ha sido informado y acepta que puede existir un ajuste de tasa en caso de alta siniestralidad del grupo asegurado, cambio de aseguradora o condiciones de la póliza; tasa que será ajustada en función de los porcentajes y condiciones de la póliza de seguros. Por tanto, autoriza expresamente que las variaciones de las condiciones de la póliza y/o tasa sean reajustadas y que surtan los efectos y modificaciones pertinentes en el estado de cuenta, sin que para esto medie una nueva autorización.
<br><br>
El tarjetahabiente declara que la Cooperativa le dio a conocer las condiciones del seguro las cuales acepta y autoriza que la información sea enviada al correo electrónico que mantiene registrado en CREA.
<br><br>
<center><b>CONOCIMIENTO DE BENEFICIOS Y EXCLUSIONES DE SEGUROS</b></center><br>
<ol>
<li>El tarjetahabiente declara que, conoce los beneficios y exclusiones del Contrato de Seguros al que se está adhiriendo, que ha recibido información precisa y que, tiene derecho en cualquier momento a solicitar una copia del contrato de seguros y sus anexos.</li>
<li>El socio conoce y acepta que en caso de superar los 45 días consecutivos de atraso en el pago de su tarjeta de crédito perderá la cobertura del seguro de desgravamen.</li>
<li>Conoce y acepta que las condiciones del seguro de desgravamen pueden ser modificadas por la aseguradora, por tanto, declara que se sujetará a las condiciones que a la fecha del reclamo se encuentre vigente y en virtud de que ha sido informado y ha otorgado su consentimiento, de tal forma que renuncia a reclamo alguno por esta causa.</li>
<li>La documentación entregada o enviada al socio será de su responsabilidad y custodio. </li>
<li>El/la tarjetahabiente conoce y acepta las condiciones de la Aseguradora, así como autoriza a la Cooperativa de Ahorro y Crédito CREA LTDA. el débito por el seguro de desgravamen.</li>
<li>Los datos de carácter personal, así como financieros de los socios que reposan en la Cooperativa de Ahorro y Crédito CREA, están protegidos y sujetos a sigilo conforme en el Código Orgánico Monetario y Financiero y las demás normas previstas en la ley.</li>
<li>Los datos personales no serán tratados o comunicados para un fin distinto para el cual fueron recogidos, a menos que concurra una de las causales que habiliten un nuevo tratamiento conforme la ley. Con este antecedente, el socio autoriza el tratamiento de sus datos personales, conforme la política establecida por la Cooperativa la cual declara conocer.</li>
<li>La Cooperativa CREA mantiene dos alternativas para la contratación de la Póliza de Seguro de Vida Colectiva Desgravamen siendo estas Seguros Interoceánica y Seguros Mapfre; así mismo, conozco que la Entidad ha realizado un análisis sobre la mejor elección en cuanto a las condiciones particulares, exclusiones, reclamos y tasa; siendo ésta Seguros Interoceánica; por tanto, autorizo y acepto la contratación de la póliza referida con la Aseguradora seleccionada como mejor opción por la Cooperativa para los socios. En caso de que a futuro la Cooperativa CREA, considere una mejor alternativa para la cobertura de la Póliza de Seguro de Vida Colectiva Desgravamen, autorizo para que se proceda a contratar con dicha opción.</li>
</ol>
<center><b>DESIGNACIÓN DE BENEFICIARIO</b></center><br>
Designo a la Cooperativa de Ahorro y Crédito CREA Ltda. como beneficiario acreedor del valor asegurado en caso de siniestro. 
<br><br>
Para constancia de la anterior, suscribo (mos) el presente documento, en la ciudad de &CIUDAD&, &DIAS_CONTRATO& de &MES_CONTRATO& de &ANIO_CONTRATO&. Sin perjuicio de la fecha de suscripción, este documento será válido y se entenderá plenamente ejecutable a partir de la fecha de entrega y activación de la tarjeta de crédito.
<br><br>
El socio declara que ha sido informado y conoce claramente los términos y condiciones del producto solicitado, los cuales de manera libre y voluntaria acepta y autoriza en su totalidad. 
<br><br>
He sido informado sobre términos y condiciones:  <b>  SI ( X )        NO (   ) </b>
<br><br>

<b>Nombre del Tarjetahabiente: </b><em>&NOMBRE_SOCIO&</em><br>
<b>CI: </b><em><b>&CEDULA&</b></em><br>
</div>
';

INSERT INTO WEB_CONFIGURACION (CODIGO, CONTRATO, ESTADO, DESCRIPCION) VALUES (25, i, 'A', 'Seguro Desgravamen TC');

end;
