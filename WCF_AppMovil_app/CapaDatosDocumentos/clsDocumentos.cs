using CapaDatos;
using CapaFirmaElectronica;
using CapaModelo;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Diagnostics;
using System.Web;
using log4net;
using iTextSharp.text.pdf.events;

namespace CapaDatosDocumentos
{
    public class clsDocumentos
    {

        private int _esSocioEmpleado = 0;

        public string CleanString(string str)
        {
            return Regex.Replace(str, @"[^0-9A-Za-z]", "", RegexOptions.None);
        }
        string[] datosConexionBD = new string[3];
        private readonly CultureInfo _culture;
        r2d2 r = new r2d2();
        Numalet let = new Numalet();
        clsTexto t = new clsTexto();

        public clsDocumentos()
        {
            _culture = new CultureInfo("es-EC");
        }

        public void ImpPagarePDF(string SNombreSocio, string SCedula, string sNumCreditox, string sCodigoProducto, string sNroSociox, string sTipoGarantia, string sCodProdGarantia, out string sNombrePDF, out string sRuta, out clsRespuestasJSON sRespuesta)
        {
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            clsInformacionCredito clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            sRuta = "";
            sNombrePDF = "";
            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";
            string sError, sPVError, sNomEmp = "CREA", sDiasVista = "";            

            try
            {
                string sUnidad = "C";
                string sNombreDirectorio = "PagaresCreditoLinea";

                string sNombreArchivo = "Pagare_" + sNumCreditox;
                sNombrePDF = sNombreArchivo;
                string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;

                string fic = sRutaPrincipal + @"\" + sNombrePDF + ".pdf";
                //string fic = r.pathTemp + @"temp\" + sNombreArchivo + ".pdf";

                string sTipoIdentificacion="";
                string sTipoIdentifConyuge="";
                string email = "";

                Directory.CreateDirectory(sRutaPrincipal);
                File.Delete(fic);


                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //DATOS DEL CREDITO 
                DataSet dtDatos = clsSoliCred.CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + sNroSociox, out sError);
                sTipoIdentificacion = dtDatos.Tables[0].Rows[0]["codigo_identificacion"].ToString().Trim();
                email = dtDatos.Tables[0].Rows[0]["email"].ToString();
                //----DATOS SOCIOS PAGARE--
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dti = clsSoliCred.DatosSocioImpPag(sNroSociox, sNumCreditox, "1", out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : DATOS SOCIOS PAGARE";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS SOCIO PAGARE";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet diasVista = clsSoliCred.CargarDatosSql("select max(trunc(t.fecha)) - min(trunc(c.fecha_credito)) as dias_vista, min(trunc(t.fecha)) as fecha_inicio "
                         + "from cred_tabla_amortiza_contratada t, cred_creditos c "
                         + "where t.numero_credito = c.numero_credito "
                         + "and   c.numero_credito = " + sNumCreditox, out sError);
                if (diasVista.Tables[0].Rows.Count != 0)
                {
                    sDiasVista = diasVista.Tables[0].Rows[0]["dias_vista"].ToString().Trim();
                }
                else
                {
                    sDiasVista = "0";
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //----DATOS DEL CRÉDITO PAGARE
                DataSet d1 = clsSoliCred.DatosImpresionPagare(sNumCreditox, sNroSociox, out sPVError, out sError);                
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : DATOS CRÉDITO PAGARE";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS CRÉDITO PAGARE";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //-----DATOS GARANTES PAGARE---
                DataSet dsGar = clsSoliCred.DatosGarantesImpPag("1", sNumCreditox, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : DATOS GARANTES PAGARE";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS GARANTES PAGARE";
                    return;
                }

                string porpagar = "";
                string NumCuotas = "";
                string fecha_credito = "";
                string ciudad = "";
                string sCiudad = "";
                string sTasaInteres = "";

                if (d1.Tables[0].Rows.Count != 0)
                {
                    porpagar = d1.Tables[0].Rows[0]["MONTO_REAL"].ToString();
                    NumCuotas = d1.Tables[0].Rows[0]["NUM_CUOTAS"].ToString();
                    fecha_credito = d1.Tables[0].Rows[0]["fecha_credito"].ToString();
                    ciudad = d1.Tables[0].Rows[0]["DESCRIPCION_DIR_SOCIO"].ToString().Trim();
                    sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString().Trim();
                    sTasaInteres = d1.Tables[0].Rows[0]["tasa_interes"].ToString().Trim();
                }

                /**************************PASAR DE NUMEROS A LETRAS*****************************/
                string sLec = "";
                string sTo = "";
                double dH = 0;
                if (!string.IsNullOrEmpty(porpagar))
                {
                    dH = Convert.ToDouble(porpagar);
                }
               
                try
                {
                    //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                    Numalet let = new Numalet();
                    let.MascaraSalidaDecimal = "00/100";
                    let.ConvertirDecimales = false;
                    let.Decimales = 0;
                    let.ApocoparUnoParteEntera = true;
                    sLec = let.ToCustomString(dH.ToString()).ToUpper();
                    if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                    {
                        sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                        if (sTo.Length == 1)
                            sTo += "0/100";
                        else
                            sTo += "/100";
                    }
                    else
                        sTo = "00/100";
                }
                catch (Exception ex)
                {
                    sLec = "" + ex;
                }

                sLec += " " + sTo;
                /**************************FIN PASAR DE NUMEROS A LETRAS*****************************/


                clsTexto t = new clsTexto();

                //--------------INICIO PDF----------------
                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                Document Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Ricardo Velastegui");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

                //Doc.SetMargins(40.0f, 20.0f, 140.0f, 70f);
                Doc.SetMargins(72.0f, 72.0f, 105.0f, 60.0f);

                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
                PDFFooter pdf = new PDFFooter();
                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

                //pdf.sRutaEncabezado = @"\Images\creditosSmart\cabeceraPagare.png";
                //pdf.sRutaPiePagina = @"\Images\creditosSmart\footer.png";

                pdf.sRutaEncabezado = @"\Images\creditosSmart\headerpagare1.png";
                pdf.sRutaPiePagina = @"\Images\creditosSmart\footerdocumento1.png";

                //pdf.sRutaPiePagina = @"\Images\piePaginaDoc.jpg";

                writer.PageEvent = pdf;

                Doc.Open();

                //------TITULO--------------
              //  iTextSharp.text.Chunk c = new iTextSharp.text.Chunk
              //  ("No.   " + sNumCreditox + "\n\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
              //  iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph();
              //  p.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
              //  p.Font.IsBold();
              //  p.Add(c);
                BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
                string fontDefault = BaseFont.TIMES_ROMAN;
                int sizeDefaultTitleGen = 16;
                int sizeDefaultTitle = 12;
                int sizeDefault = 10;
                BaseColor FontColourTitle = new BaseColor(31, 73, 125);

                /*iTextSharp.text.Chunk title = new iTextSharp.text.Chunk
                ("PAGARÉ A LA ORDEN"
                  + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefaultTitleGen, Font.BOLD,FontColourTitle));*/

                iTextSharp.text.Chunk numdoc = new iTextSharp.text.Chunk
                ("\n\nN°"+ sNumCreditox
                  + "\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefaultTitle,Font.BOLD));

                //+ "Para constacia firmamos en la ciudad de " + d1.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 9));
                //System.DateTime.Now.ToString("dd/MM/yyyy")

                iTextSharp.text.Paragraph p0 = new iTextSharp.text.Paragraph();
                p0.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p0.Font.IsBold();
                //p0.Add(title);
                p0.Add(numdoc);

                Doc.Add(p0);

                iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
                ("Debo y pagaré solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de Cuenca o en el lugar que fuera demandado o solicitado a la orden de la "
                  + "COOPERATIVA DE AHORRO Y CRÉDITO " + "CREA Ltda." + " la suma de: $ " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
                  + "la misma que será cancelada mediante vencimientos sucesivos, que tiene los plazos de vista que se adjunta en la tabla de amortización "
                  + "al presente documento, en dinero en efectivo y a mí entera satisfacción." + "\n"

                  + "Dejo expresa constancia de que este crédito lo he recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mí cuenta"
                  + " todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora, pagaré adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta"
                  + " obligación, calculando de acuerdo con lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor capital vencido y no pagado hasta la total"
                  + " cancelación del crédito." + "\n"

                  + "En caso de incurrir en mora en el pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los pagos no vencidos aún; por cuyo motivo,"
                  + " el acreedor unilateralmente y con su sola aseveración sin que medie notificación o formalidad alguna, podrá declarar de plazo vencido toda la obligación y entonces se consideran de plazo vencido"
                  + " todas las obligaciones cuyos vencimientos se hubieran anticipado como consecuencia de la aplicación de esta cláusula de aceleración de pagos pactada." + "\n"

                  + "Autorizo para que, en este caso de mora, disponga de los valores que en mí cuenta mantengo en la COOPERATIVA DE AHORRO Y CRÉDITO " + "CREA  Ltda." + " o provenientes de documentos entregados para el cobro "
                  + "e impute tales valores al pago total o parcial de este pagaré, intereses y los gastos ocasionados por la mora, sin que deba para esto la "
                  + " COOPERATIVA DE AHORRO Y CRÉDITO " + "CREA Ltda." + " dar aviso alguno ni reciba nueva autorización." + "\n"

                  + "Asimismo, me obligo a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no"
                  + " podrá hacerse por partes ni aún por mis herederos o sucesores." + "\n"

                  + "En caso de juicio renuncio a los beneficios de fuero, domicilio, orden o exclusión (de bienes) y quedo, en todo lo relativo a este instrumento, expresamente sometido a los jueces competentes de la ciudad de Cuenca, provincia del Azuay o, al lugar de elección del acreedor y, al procedimiento ejecutivo o que corresponda, "

                  + "obligándome, irrevocablemente, al fiel cumplimiento de lo aquí estipulado." + "\n"

                  + "De acuerdo con el artículo 55.1 del Código Orgánico General de Procesos, para efectos de citación electrónica, telemática o notificación judicial o extrajudicial," +
                  " autorizo de manera expresa y acepto que se realice a mi correo electrónico registrado en la Cooperativa o, por cualquier otro medio de notificación que la entidad" +
                  " considere apropiado a su discreción. Declaro que los medios elegidos por la COOPERATIVA DE AHORRO Y CRÉDITO CREA Ltda. serán plenamente válidos y suficientes." + "\n"

                  + "Conforme a la Ley de Comercio Electrónico, Firmas y Mensajes de Datos, autorizo y doy expresamente mi consentimiento a fin de que, en caso de que sea requerido, los documentos de crédito generados," +
                  " así como este pagaré puedan ser (des)materializados en cualquier momento a elección del acreedor, para su presentación de procesos judiciales o el uso que estime conveniente." + "\n"

                  + "Quedando autorizada la acreedora COOPERATIVA DE AHORRO Y CRÉDITO CREA Ltda. para que debite cualquier valor disponible en mi cuenta y lo aplique al pago total o parcial de esta obligación," +
                  " sin requerir aviso previo ni nueva autorización." + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                //+ "Con una sola firma electrónica acepto la obligación y el visto bueno de la misma, así como los intereses establecidos en este pagaré." 

                //+ "Para constacia firmamos en la ciudad de " + d1.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 9));
                //System.DateTime.Now.ToString("dd/MM/yyyy")

                iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
                p1.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                p1.Font.IsBold();
                p1.Add(c1);

               // Doc.Add(p);
                Doc.Add(p1);

                iTextSharp.text.Chunk c1_1 = new iTextSharp.text.Chunk
                ("\n\nSin protesto, exímase de presentación para el pago, así como de avisos por falta del mismo.\n\nPara constancia firmamos en la ciudad de " + sCiudad + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n"
                  //+ "Con una sola firma electrónica acepto la obligación y el visto bueno de la misma, así como los intereses establecidos en este pagaré." 
                  + "\n\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                iTextSharp.text.Paragraph p1_1 = new iTextSharp.text.Paragraph();
                p1_1.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                p1_1.Font.IsBold();
                p1_1.Add(c1_1);

                Doc.Add(p1_1);

                PdfPTable tLeyenda = new PdfPTable(3);
                tLeyenda.WidthPercentage = 100;
                tLeyenda.TotalWidth = page.Width - 120;
                tLeyenda.HorizontalAlignment = 0;
                float[] widthstLeyen = new float[] { .3f, .3f, .3f };
                tLeyenda.SetWidths(widthstLeyen);
                tLeyenda.SpacingBefore = 02f;


                string s = "";
                string sSocio = SNombreSocio;
                string sCedSocio = SCedula;
                string nomConyug = "";
                string cedCon = "";

                if (dti.Tables[0].Rows.Count != 0)
                {
                    s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
                }


                if (dti.Tables[0].Rows.Count != 0)
                {
                    nomConyug = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " " +
                                dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " " +
                                dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim();
                    cedCon = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString().Trim();
                    sTipoIdentifConyuge = dti.Tables[0].Rows[0]["SING_COD_IDENTIFICACION_CONYUGE"].ToString();

                }

                bool tieneConyuge = false;
                bool sFirmaConyuge = false;

                if (s.Equals("1") || s.Equals("5"))
                    tieneConyuge = true;

                if (dti.Tables[0].Rows.Count != 0)
                {
                    if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                        sFirmaConyuge = true;
                }

                if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
                {
                    iTextSharp.text.Chunk c2 = new iTextSharp.text.Chunk
                    ("        f.) ___________________________                     f.)___________________________" + "\n");


                    



                    iTextSharp.text.Chunk c3 = new iTextSharp.text.Chunk
                    ("Socio: ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));

                    iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
                    (t.igualaDer(sSocio.Trim(), 63), iTextSharp.text.FontFactory.GetFont(fontDefault, 8));

                    iTextSharp.text.Chunk c5 = new iTextSharp.text.Chunk
                    ("          Cónyuge: ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));

                    iTextSharp.text.Chunk c6 = new iTextSharp.text.Chunk
                    (t.igualaDer(nomConyug.Trim(), 50) + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                    iTextSharp.text.Chunk c7;
                    if (sTipoIdentificacion == "P")
                    {
                        c7 = new iTextSharp.text.Chunk
                        ("Pasaporte:", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }
                    else
                    {
                        c7 = new iTextSharp.text.Chunk
                        ("CI:       ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }

                    iTextSharp.text.Chunk c8 = new iTextSharp.text.Chunk
                    (t.igualaDer(sCedSocio.Trim(), 80), iTextSharp.text.FontFactory.GetFont(fontDefault, 8));

                    iTextSharp.text.Chunk c9;
                    if (sTipoIdentifConyuge == "P")
                    {
                        c9 = new iTextSharp.text.Chunk
                        ("Pasaporte:     ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }
                    else
                    {
                        c9 = new iTextSharp.text.Chunk
                        ("CI:            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }

                    iTextSharp.text.Chunk c10 = new iTextSharp.text.Chunk
                    (t.igualaDer(cedCon.Trim(), 26) + "\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, 8));



                    iTextSharp.text.Chunk c11 = new iTextSharp.text.Chunk
                    ("VISTO BUENO  ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));//System.DateTime.Now.ToString("dd/MM/yyyy")

                    iTextSharp.text.Chunk c12 = new iTextSharp.text.Chunk
                    ("     "+ sCiudad + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n\n\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));


                    iTextSharp.text.Chunk c13 = new iTextSharp.text.Chunk
                    ("        f.) ___________________________                     f.)___________________________" + "\n");

                    iTextSharp.text.Chunk c14 = new iTextSharp.text.Chunk
                    ("Socio: ", iTextSharp.text.FontFactory.GetFont(fontDefault, 8, iTextSharp.text.Font.BOLD));

                    iTextSharp.text.Chunk c15 = new iTextSharp.text.Chunk
                    (t.igualaDer(sSocio.Trim(), 63), iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                    iTextSharp.text.Chunk c16 = new iTextSharp.text.Chunk
                    ("Cónyuge: ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));

                    iTextSharp.text.Chunk c17 = new iTextSharp.text.Chunk
                    (t.igualaDer(nomConyug.Trim(), 50) + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                    iTextSharp.text.Chunk c18;
                    if (sTipoIdentificacion == "P")
                    {
                        c18 = new iTextSharp.text.Chunk
                        ("Pasaporte:", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }
                    else
                    {
                        c18 = new iTextSharp.text.Chunk
                        ("CI:       ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }

                    iTextSharp.text.Chunk c19 = new iTextSharp.text.Chunk
                    (t.igualaDer(sCedSocio.Trim(), 80), iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                    iTextSharp.text.Chunk c20;
                    if (sTipoIdentifConyuge == "P")
                    {
                        c20 = new iTextSharp.text.Chunk
                        ("Pasaporte:", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }
                    else
                    {
                        c20 = new iTextSharp.text.Chunk
                       ("CI:       ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }

                    iTextSharp.text.Chunk c21 = new iTextSharp.text.Chunk
                    (t.igualaDer(cedCon.Trim(), 20) + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                    iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
                    p2.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                    //Añade el campo firma en blanco
                   //writer.AddAnnotation(signField1);
                    

                    /*p2.Add(c2);*/
                    p2.Add(c3); p2.Add(c4); p2.Add(c5); p2.Add(c6); p2.Add(c7); p2.Add(c8); p2.Add(c9); p2.Add(c10); p2.Add(c11); p2.Add(c12);
                    /*p2.Add(c13);*/ p2.Add(c14); p2.Add(c15); p2.Add(c16); p2.Add(c17); p2.Add(c18); p2.Add(c19); p2.Add(c20); p2.Add(c21);
                    Doc.Add(p2);
                }
                else
                {
                    if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                    {
                        iTextSharp.text.Chunk cc1 = new iTextSharp.text.Chunk("        f.)___________________________ \n");

                        iTextSharp.text.Chunk cc2 = new iTextSharp.text.Chunk
                        ("Socio : ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));

                        iTextSharp.text.Chunk cc3 = new iTextSharp.text.Chunk
                        (t.igualaDer(sSocio.Trim(), 53) + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, 8));

                        iTextSharp.text.Chunk cc3_1;
                        if (sTipoIdentificacion == "P")
                        {
                            cc3_1 = new iTextSharp.text.Chunk
                            ("Pasaporte:", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                        }
                        else
                        {
                            cc3_1 = new iTextSharp.text.Chunk
                            ("CI:       ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                        }

                        iTextSharp.text.Chunk cc3_2;
                        if (sTipoIdentificacion == "P")
                        {
                            cc3_2 = new iTextSharp.text.Chunk
                            (t.igualaDer(sCedSocio.Trim(), 20)
                            + "\nRepresentante : " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString()
                            + "\nPasaporte:" + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));
                        }
                        else
                        {
                            cc3_2 = new iTextSharp.text.Chunk
                            (t.igualaDer(sCedSocio.Trim(), 20)
                            + "\nRepresentante : " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString()
                            + "\nCI:       " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));
                        }

                        iTextSharp.text.Chunk cc4 = new iTextSharp.text.Chunk
                        ("VISTO BUENO  ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));//System.DateTime.Now.ToString("dd/MM/yyyy")

                        iTextSharp.text.Chunk cc5 = new iTextSharp.text.Chunk
                        ("     " + sCiudad + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                        iTextSharp.text.Chunk cc1_1 = new iTextSharp.text.Chunk
                        ("        f.)___________________________ \n");

                        iTextSharp.text.Chunk cc6 = new iTextSharp.text.Chunk
                        ("Socio  : ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));

                        iTextSharp.text.Chunk cc7 = new iTextSharp.text.Chunk
                        (t.igualaDer(sSocio.Trim(), 53) + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                        iTextSharp.text.Chunk cc7_1;
                        if (sTipoIdentificacion == "P")
                        {
                            cc7_1 = new iTextSharp.text.Chunk
                            ("Pasaporte:", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                        }
                        else
                        {
                            cc7_1 = new iTextSharp.text.Chunk
                            ("CI:       ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                        }

                        iTextSharp.text.Chunk cc7_2;
                        if (sTipoIdentificacion == "P")
                        {
                            cc7_2 = new iTextSharp.text.Chunk
                            (t.igualaDer(sCedSocio.Trim(), 20)
                            + "\nRepresentante : " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString()
                            + "\nPasaporte:" + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));
                        }
                        else
                        {
                            cc7_2 = new iTextSharp.text.Chunk
                            (t.igualaDer(sCedSocio.Trim(), 20)
                            + "\nRepresentante : " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString()
                            + "\nCI:       " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));
                        }


                        iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
                        p3.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                        /*p3.Add(cc1);*/ p3.Add(cc2); p3.Add(cc3); p3.Add(cc3_1); p3.Add(cc3_2); p3.Add(cc4); p3.Add(cc5); /*p3.Add(cc1_1);*/ p3.Add(cc6); p3.Add(cc7); p3.Add(cc7_1); p3.Add(cc7_2);
                        Doc.Add(p3);
                    }
                    else
                    {

                        PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                        signField1.FieldName = "FirmaDigital1";
                        signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                        signField1.SetPage();
                        signField1.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);
                        

                        /*PdfAppearance tp1 = PdfAppearance.CreateAppearance(writer, 72, 48);
                        tp1.SetColorStroke(BaseColor.BLUE);
                        tp1.SetColorFill(BaseColor.LIGHT_GRAY);
                        tp1.Rectangle(0.5f, 0.5f, 71.5f, 47.5f);
                        tp1.FillStroke();
                        tp1.SetColorFill(BaseColor.BLUE);
                        ColumnText.ShowTextAligned(tp1, Element.ALIGN_CENTER, new Phrase("FIRME AQUI"), 36, 24, 25);
                        signField1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, tp1);
                        */




                        PdfPCell cell1 = new PdfPCell();
                        cell1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        FieldPositioningEvents fieldPositioningEvents1 = new FieldPositioningEvents(writer, signField1);
                        cell1.CellEvent = fieldPositioningEvents1;
                        cell1.FixedHeight = 50f;
                        cell1.Border = Rectangle.NO_BORDER;
                        tLeyenda.AddCell(cell1);

                        //Celda después 1
                        PdfPCell cell_af1 = new PdfPCell(new Phrase("            ",iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        cell_af1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        cell_af1.Border = Rectangle.NO_BORDER;
                        tLeyenda.AddCell(cell_af1);

                        //Celda después 2
                        PdfPCell cell_af2 = new PdfPCell(new Phrase("            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        cell_af2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        cell_af2.Border = Rectangle.NO_BORDER;
                        tLeyenda.AddCell(cell_af2);

                        string captionSoc;

                        if (sTipoIdentificacion == "P")
                        {
                            captionSoc = "Pasaporte:         ";
                        }
                        else
                        {
                            captionSoc = "C.I.:              ";
                        }

                        PdfPCell celFirmSoc = new PdfPCell(new Phrase("\nSocio:    " + sSocio + "\n"
                        + captionSoc + sCedSocio + "\n\n\n"
                        , iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        celFirmSoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSoc.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFirmSoc.Colspan = 3;
                        tLeyenda.AddCell(celFirmSoc);



                        PdfPCell celdVisto = new PdfPCell(new Phrase("VISTO BUENO\n\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        celdVisto.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdVisto.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        celdVisto.Colspan = 3;
                        tLeyenda.AddCell(celdVisto);



                        PdfFormField signField2 = PdfFormField.CreateSignature(writer);
                        signField2.FieldName = "FirmaDigital2";
                        signField2.Flags = PdfAnnotation.FLAGS_PRINT;
                        signField2.SetPage();
                        signField2.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);

                        /*PdfAppearance tp2 = PdfAppearance.CreateAppearance(writer, 72, 48);
                        tp2.SetColorStroke(BaseColor.BLUE);
                        tp2.SetColorFill(BaseColor.LIGHT_GRAY);
                        tp2.Rectangle(0.5f, 0.5f, 71.5f, 47.5f);
                        tp2.FillStroke();
                        tp2.SetColorFill(BaseColor.BLUE);
                        ColumnText.ShowTextAligned(tp2, Element.ALIGN_CENTER, new Phrase("FIRME AQUI"), 36, 24, 25);
                        signField2.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, tp2);
                        */


                        PdfPCell cell2 = new PdfPCell();
                        cell2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        FieldPositioningEvents fieldPositioningEvents = new FieldPositioningEvents(writer, signField2);
                        cell2.CellEvent = fieldPositioningEvents;
                        cell2.FixedHeight = 50f;
                        cell2.Border = Rectangle.NO_BORDER;

                        tLeyenda.AddCell(cell2);

                        //Celda después 1
                        PdfPCell cell_af21 = new PdfPCell(new Phrase("            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        cell_af21.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        cell_af21.Border = Rectangle.NO_BORDER;
                        tLeyenda.AddCell(cell_af21);

                        //Celda después 2
                        PdfPCell cell_af22 = new PdfPCell(new Phrase("            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        cell_af22.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        cell_af22.Border = Rectangle.NO_BORDER;
                        tLeyenda.AddCell(cell_af22);

                        tLeyenda.AddCell(celFirmSoc);


                        Doc.Add(tLeyenda);

                    }


                }


                /*iTextSharp.text.Chunk c22 = new iTextSharp.text.Chunk
                ("Exímase de presentación para el pago así como de avisos por falta del mismo." + "\n\n"
                 + "En Cuenca, " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10));

                iTextSharp.text.Paragraph p22 = new iTextSharp.text.Paragraph();
                p22.Add(c22);
                Doc.Add(p22);*/


                //---NUEVA PAGINA

                /*
                Doc.NewPage();
                //-------------
                iTextSharp.text.Chunk c28 = new iTextSharp.text.Chunk
                 ("AUTORIZACION Y SOLICITUD", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefaultTitleGen, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Paragraph p28 = new iTextSharp.text.Paragraph();
                p28.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p28.Add(c28);
                //Doc.Add(p28);


                iTextSharp.text.Chunk c29 = new iTextSharp.text.Chunk
                ("Declaro (amos) que la información que he suministrado es verídica y doy (damos) mi (nuestros) consentimiento(s) expreso(s) e irrevocable(s)"
                + " a la vez que solicito a la COOPERATIVA DE AHORRO Y CRÉDITO " + "CREA" + " O a quien sea en el futuro el acreedor del crédito solicitado para:" + "\n"


                + "          a) Consultar en cualquier tiempo, en los buros de crédito autorizado por la SEPS, toda la información relevante para conocer mi desempeño como deudor"
                + ", mi capacidad de pago o para valorar el riesgo futuro de concederme un crédito." + "\n"


                + "          b) Reportar a los buros de créditos autorizado por, la SEPS, La información crediticia, tanto sobre el cumplimiento oportuno como sobre el incumplimiento"
                + " si lo hubiere, de mis obligaciones crediticias, de tal forma que estas presenten una información veraz, pertinente, completa, actualizada y exacta "
                + "de mi desempeño como deudor después de haber cruzado y procesado diversos datos útiles para obtener una información significativa." + "\n"

                + "          c) Conservar, tanto por la COOPERATIVA DE AHORRO Y CRÉDITO " + "CREA" + " Como por los Buros de Créditos Autorizados por las SIBS la información crediticia, "
                + "con las debidas actualizaciones y durante el periodo necesario señalado en sus reglamentos a la información indicada en los literales b) y d) de esta autorización y solicitud." + "\n"


                + "          d) Suministrar a los Buros de Créditos Autorizado por la SIBS datos relativos a mis solicitudes de crédito, así como otros atinentes a mis relaciones comerciales, financieras y en general "
                + "socioeconómicas que yo haya entregado o que consten en registros públicos, bases de datos públicas o documentos públicos." + "\n"

                + "La presente autorización y solicitud no me (nos) impedirá ejercer mí (nuestros) derecho(s) a corroborar en cualquier tiempo que la información suministrada es veraz, completa, exacta"
                + " y actualizada, y en caso de que no lo sea, a que se informe sobre las correcciones efectuadas." + "\n"

                + "Declaro (amos) haber leído cuidadosamente el contenido de , la presente autorización y solicitud, además haber comprendido a cabalidad, razón por la cual entiendo (demos) sus alcances y sus implicación. \n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                iTextSharp.text.Paragraph p29 = new iTextSharp.text.Paragraph();
                p29.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                p29.Add(c29);
                //Doc.Add(c29);

                PdfPTable tLeyenda2 = new PdfPTable(1);
                tLeyenda2.WidthPercentage = 100;
                tLeyenda2.TotalWidth = page.Width - 120;
                tLeyenda2.HorizontalAlignment = 0;
                float[] widthstLeyen2 = new float[] { .3f };
                tLeyenda2.SetWidths(widthstLeyen2);
                tLeyenda2.SpacingBefore = 02f;


                if (tieneConyuge && sFirmaConyuge)//***VALIDA SI TIENE CONYUGE Y SI FIRMA
                {

                iTextSharp.text.Chunk c31 = new iTextSharp.text.Chunk
                    ("Socio: ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));

                    iTextSharp.text.Chunk c32 = new iTextSharp.text.Chunk
                    (t.igualaDer(sSocio.Trim(), 53), iTextSharp.text.FontFactory.GetFont(fontDefault, 8));

                    iTextSharp.text.Chunk c33 = new iTextSharp.text.Chunk
                    ("Cónyuge: ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));

                    iTextSharp.text.Chunk c34 = new iTextSharp.text.Chunk
                    (t.igualaDer(nomConyug.Trim(), 53) + "\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                    iTextSharp.text.Chunk c35;
                    if (sTipoIdentificacion == "P")
                    {
                        c35 = new iTextSharp.text.Chunk
                        ("Pasaporte:", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }
                    else
                    {
                        c35 = new iTextSharp.text.Chunk
                        ("CI:       ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }

                    iTextSharp.text.Chunk c36 = new iTextSharp.text.Chunk
                    (t.igualaDer(sCedSocio.Trim(), 70), iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));

                    iTextSharp.text.Chunk c37;
                    if (sTipoIdentifConyuge == "P")
                    {
                        c37 = new iTextSharp.text.Chunk
                        ("Pasaporte:     ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }
                    else
                    {
                        c37 = new iTextSharp.text.Chunk
                        ("CI:            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault, iTextSharp.text.Font.BOLD));
                    }

                    iTextSharp.text.Chunk c38 = new iTextSharp.text.Chunk
                    (t.igualaDer(cedCon.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault));


                    iTextSharp.text.Paragraph p30 = new iTextSharp.text.Paragraph();
                    p30.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                }
                else
                {

                    PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                    signField1.FieldName = "FirmaDigital1";
                    signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                    signField1.SetPage();
                    signField1.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);


                    PdfPCell cell1 = new PdfPCell();

                    // This is the event attached to the cell that tells the writer to fill the field with the signature data
                    FieldPositioningEvents fieldPositioningEvents1 = new FieldPositioningEvents(writer, signField1);
                    cell1.CellEvent = fieldPositioningEvents1;
                    cell1.FixedHeight = 50f;
                    cell1.Border = Rectangle.NO_BORDER;

                    tLeyenda2.AddCell(cell1);

                    string captionSoc;

                    if (sTipoIdentificacion == "P")
                    {
                        captionSoc = "Pasaporte:         ";
                    }
                    else
                    {
                        captionSoc = "C.I.:              ";
                    }

                    PdfPCell celFirmSoc = new PdfPCell(new Phrase("\nSocio:    " + sSocio + "\n"
                    + captionSoc + sCedSocio + "\n\n\n"
                    , iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                    celFirmSoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFirmSoc.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFirmSoc.Colspan = 2;
                    tLeyenda2.AddCell(celFirmSoc);



                    PdfPCell celdVisto = new PdfPCell(new Phrase("VISTO BUENO\n\n\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                    celdVisto.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVisto.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tLeyenda2.AddCell(celdVisto);



                    PdfFormField signField2 = PdfFormField.CreateSignature(writer);
                    signField2.FieldName = "FirmaDigital2";
                    signField2.Flags = PdfAnnotation.FLAGS_PRINT;
                    signField2.SetPage();
                    signField2.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);

                    PdfPCell cell2 = new PdfPCell();

                    // This is the event attached to the cell that tells the writer to fill the field with the signature data
                    FieldPositioningEvents fieldPositioningEvents = new FieldPositioningEvents(writer, signField2);
                    cell2.CellEvent = fieldPositioningEvents;
                    cell2.FixedHeight = 50f;
                    cell2.Border = Rectangle.NO_BORDER;

                    tLeyenda2.AddCell(cell2);

                    tLeyenda2.AddCell(celFirmSoc);


                    //Doc.Add(tLeyenda2);

                }

                */

                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

                Doc.Close();
                string path = fic;

                sRuta = path;
            }
            catch (Exception ex)
            {
                System.Diagnostics.StackTrace st = new System.Diagnostics.StackTrace(ex, true);
                System.Diagnostics.StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = "Ha ocurrido un error al momento de imprimor el pagaré..." + ex.Message + " Linea: " + linea;
                sRespuesta.TipoError = "Exception : IMPRIMIR PAGARE";

                return;
            }
        }

        private void FirmarDocumento(string sNombrePagarePDF, string sNombreSolicitudPDF, string sNombreTablaPDF, string sNombreAutorizacionPDF, string sNombreAdemdumPDF,
            string sRutaPagare, string sRutaSolicitud, string sRutaTabla, string sRutaAutorizacion, string sRutaAdemdum,
            string sNumCredito, string sNombreSocio, string sCedula, string sCodSocio, out string sMensajeError, out string sTipoError, out string sRespuestaS)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            sMensajeError = ""; sTipoError = "";
            sRespuestaS = "";
            string sRespuestaTabla = "", sRespuestaSOli = "", sRespuestaAutorizacion = "", sRespuestaAdemdum="", sUrlEnviada = "", sRespuestaSecurityData = "";
            string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar el crédito en línea. 
                                            Por favor comunicarse a cualquier oficina de la institución.";
            string sProceso = "";
            string sParametros = @"sNombrePagarePDF: " + sNombrePagarePDF
                + "  sNombreSolicitudPDF: " + sNombreSolicitudPDF 
                + "  sNombreTablaPDF: " + sNombreTablaPDF
                + "  sNombreAutorizacionPDF: " + sNombreAutorizacionPDF
                + "  sNombreAdemdumPDF: " + sNombreAdemdumPDF
                + "  sRutaPagare: " + sRutaPagare 
                + "  sRutaSolicitud: " + sRutaSolicitud
                + "  sRutaTabla: " + sRutaTabla 
                + "  sRutaAutorizacion: " + sRutaAutorizacion
                + "  sRutaAdemdum: " + sRutaAdemdum + "sNumCredito: " + sNumCredito 
                + "  sNombreSocio: " + sNombreSocio + "sCedula: " + sCedula + "sCodSocio: " + sCodSocio;

            try
            {
                string sPVError, sError;

                sProceso = "Proceso 1";
                DataSet ds = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSociosFirmaDigital(sCodSocio, "1", out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sPVError = sPVError.Replace("\"", "-");
                        sPVError = sPVError.Replace("/", "-");
                        sPVError = sPVError.Replace("\n", "-");

                        sMensajeError = sPVError;
                        sTipoError = "MENSAJE BD : OBTENER LOS DATOS PARA LA FIRMA";

                        log.Error("Proceso 1: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    }
                }
                else
                {
                    sError = sError.Replace("\"", "-");
                    sError = sError.Replace("/", "-");
                    sError = sError.Replace("\n", "-");

                    sMensajeError = sError;
                    sTipoError = "ERROR : OBTENER LOS DATOS PARA LA FIRMA";
                    log.Error("Proceso 1: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                string sDireccionIP, sNumeroCedula, sEmail, sNombre, sApellido1, sApellido2, sDireccion, sTelefono, sCiudad, sPais, sNombreArchivo, sUsuario, sProvincia,
                    sCorreoFirma, sCopiaCorreoFirma;

                sProceso = "Proceso 2";
                byte[] picArray1 = File.ReadAllBytes(sRutaPagare);
                byte[] picArray2 = File.ReadAllBytes(sRutaSolicitud);
                byte[] picArray3 = File.ReadAllBytes(sRutaTabla);
                byte[] picArray4 = File.ReadAllBytes(sRutaAutorizacion);

                log.Error("Proceso 2: OK - # " + sCodSocio.ToString());

                sProceso = "Proceso 3";
                try
                {
                    sDireccionIP = ds.Tables[0].Rows[0]["URL"].ToString();
                    sNumeroCedula = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString());
                    sEmail = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["email"].ToString());
                    sNombre = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_nombres"].ToString());
                    sApellido1 = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString());
                    sApellido2 = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString());
                    sDireccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    sDireccion = HttpUtility.UrlEncode(sDireccion);
                    sTelefono = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["numero"].ToString());
                    sCiudad = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["ciudad"].ToString());
                    sPais = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["pais"].ToString());
                    sNombreArchivo = sNombrePagarePDF + ".pdf";
                    sUsuario = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["usuario"].ToString());
                    sProvincia = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["provincia"].ToString());
                    sCorreoFirma = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString());
                    sCopiaCorreoFirma = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString());

                    log.Error("Proceso 3: OK - # " + sCodSocio.ToString());

                }
                catch(Exception ex)
                {
                    mensajeErrorFirma = @"[FIRMA DIGITAL] Estimado socio(a) sus datos no se encuentran actualizados. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                    sMensajeError = mensajeErrorFirma;
                    sTipoError = "Datos Firma Digital: " + ex;

                    log.Error("Proceso 3: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    return;
                }

                string sParametroCorreo = "&emailEmpresa=" + sCorreoFirma + "&emailEmpresaCopia=" + sCopiaCorreoFirma;


                string sUrl1 = "", sUrl2, sUrl3, sUrl4, sUrl5 = "";

                sUrl1 = sUrl1 = sDireccionIP + "?cedula=" + sNumeroCedula + "&nombre=" + sNombre + "&ap1=" + sApellido1 + "&ap2=" + sApellido2 + "&direccion=" + sDireccion + "&telefono=" + sTelefono + "&provincia=" + sProvincia + "&ciudad=" + sCiudad + "&pais=" + sPais + "&email=" + sEmail + "&nom=" + sNombreArchivo + "&usuario=" + sUsuario + "&generaFirma=" + "1" + "&nomFirma=" + "" + "&pass=" + "" + sParametroCorreo +
                    "&idFirmanteEmpresa=" + "0190158977001" + "&envio=" + "0" + "&identificador=" + sNumCredito + "&firmante=" + "pagare";

                sNombreArchivo = sNombreSolicitudPDF + ".pdf";

                sUrl2 = sDireccionIP + "?cedula=" + sNumeroCedula + "&nombre=" + sNombre + "&ap1=" + sApellido1 + "&ap2=" + sApellido2 + "&direccion=" + sDireccion + "&telefono=" + sTelefono + "&provincia="
                    + sProvincia + "&ciudad=" + sCiudad + "&pais=" + sPais + "&email=" + sEmail + "&nom=" + sNombreArchivo + "&usuario=" + sUsuario + "&generaFirma=" + "0" + 
                    "&idFirmanteEmpresa=" + "0190158977001" + "&envio=" + "0" + "&identificador=" + sNumCredito + "&firmante=" + "";

                sNombreArchivo = sNombreTablaPDF + ".pdf";
                sUrl3 = sDireccionIP + "?cedula=" + sNumeroCedula + "&nombre=" + sNombre + "&ap1=" + sApellido1 + "&ap2=" + sApellido2 + "&direccion=" + sDireccion + "&telefono=" + sTelefono + "&provincia=" + sProvincia + "&ciudad=" + sCiudad + "&pais=" + sPais + "&email=" + sEmail + "&nom=" + sNombreArchivo + "&usuario=" + sUsuario + "&generaFirma=" + "0"  + 
                    "&idFirmanteEmpresa=" + "0190158977001" + "&envio=" + "0" + "&identificador=" + sNumCredito + "&firmante=" + "";

                if (_esSocioEmpleado == 1)
                {
                    sNombreArchivo = sNombreAutorizacionPDF + ".pdf";
                    sUrl4 = sDireccionIP + "?cedula=" + sNumeroCedula + "&nombre=" + sNombre + "&ap1=" + sApellido1 + "&ap2=" + sApellido2 + "&direccion=" + sDireccion + "&telefono=" + sTelefono + "&provincia="
                    + sProvincia + "&ciudad=" + sCiudad + "&pais=" + sPais + "&email=" + sEmail + "&nom=" + sNombreArchivo + "&usuario=" + sUsuario + "&generaFirma=" + "0" +  
                    "&idFirmanteEmpresa=" + "0190158977001" + "&envio=" + "0" + "&identificador=" + sNumCredito + "&firmante=" + "";


                    sNombreArchivo = sNombreAdemdumPDF + ".pdf";
                    sUrl5 = sDireccionIP + "?cedula=" + sNumeroCedula + "&nombre=" + sNombre + "&ap1=" + sApellido1 + "&ap2=" + sApellido2 + "&direccion=" + sDireccion + "&telefono=" + sTelefono + "&provincia="
                    + sProvincia + "&ciudad=" + sCiudad + "&pais=" + sPais + "&email=" + sEmail + "&nom=" + sNombreArchivo + "&usuario=" + sUsuario + "&generaFirma=" + "2" + 
                    "&idFirmanteEmpresa=" + "0190158977001" + "&envio=" + "1" + "&identificador=" + sNumCredito + "&firmante=" + "";
                }
                else
                {
                    sNombreArchivo = sNombreAutorizacionPDF + ".pdf";
                    sUrl4 = sDireccionIP + "?cedula=" + sNumeroCedula + "&nombre=" + sNombre + "&ap1=" + sApellido1 + "&ap2=" + sApellido2 + "&direccion=" + sDireccion + "&telefono=" + sTelefono + "&provincia="
                     + sProvincia + "&ciudad=" + sCiudad + "&pais=" + sPais + "&email=" + sEmail + "&nom=" + sNombreArchivo + "&usuario=" + sUsuario + "&generaFirma=" + "2" +
                     "&idFirmanteEmpresa=" + "0190158977001" + "&envio=" + "1" + "&identificador=" + sNumCredito + "&firmante=" + "";
                }

                /*
                * Pagare
                */
                sProceso = "Proceso 4";
                clsCertificadoElectronico.subirDocumento(sUrl1, picArray1, out sRespuestaS, out sMensajeError);
                sUrlEnviada = sUrl1;
                sRespuestaSecurityData = sRespuestaS;
                if (sMensajeError.Length == 0)
                {
                    if (!clsUtilitariosFirma.IsDocSigned(sUrl1, sRespuestaS, out sMensajeError))
                    {
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;

                        log.Error("Proceso 4: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }

                    clsVariablesJson entity = null;
                    string sNomFirma = "";
                    string sPass = "";
                    try
                    {
                        entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(sRespuestaS);
                        sRespuestaS = entity.resp;
                        sNomFirma = entity.nomFirma;
                        sPass = entity.pass;
                    }
                    catch (Exception ex)
                    {
                        StackTrace st = new StackTrace(ex, true);
                        StackFrame frame = st.GetFrame(st.FrameCount - 1);
                        int linea = frame.GetFileLineNumber();                        
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                        sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Proceso 4: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                    sParametros += "SNomFirma: " + sNomFirma + " sPass: " + sPass + sParametroCorreo;
                    /*
                     * Solicitud credito
                     */
                    sProceso = "Proceso 5";
                    sUrl2 += "&nomFirma=" + sNomFirma + "&pass=" + sPass + sParametroCorreo;
                    clsCertificadoElectronico.subirDocumento(sUrl2, picArray2, out sRespuestaSOli, out sMensajeError);
                    sUrlEnviada = sUrl2;
                    sRespuestaSecurityData = sRespuestaSOli;
                    if (sMensajeError.Length != 0)
                    {
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Proceso 5: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                    else
                    {
                        if (!clsUtilitariosFirma.IsDocSigned(sUrl2, sRespuestaSOli, out sMensajeError))
                        {
                            mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                            sTipoError = sMensajeError;
                            sMensajeError = mensajeErrorFirma;
                            log.Error("Proceso 5: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                            return;
                        }
                    }
                
                    try
                    {
                        entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(sRespuestaSOli);
                        sRespuestaSOli = entity.resp;
                    }
                    catch (Exception ex)
                    {
                        StackTrace st = new StackTrace(ex, true);
                        StackFrame frame = st.GetFrame(st.FrameCount - 1);
                        int linea = frame.GetFileLineNumber();
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. 2";
                        sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Proceso 5: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }


                    /*
                     * Tabla amortizacion
                     */
                    sProceso = "Proceso 6";
                    sUrl3 += "&nomFirma=" + sNomFirma + "&pass=" + sPass + sParametroCorreo;
                    clsCertificadoElectronico.subirDocumento(sUrl3, picArray3, out sRespuestaTabla, out sMensajeError);
                    sUrlEnviada = sUrl3;
                    sRespuestaSecurityData = sRespuestaTabla;
                    if (sMensajeError.Length != 0)
                    {
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Proceso 6: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                    else
                    {
                        if (!clsUtilitariosFirma.IsDocSigned(sUrl3, sRespuestaTabla, out sMensajeError))
                        {
                            mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                            sTipoError = sMensajeError;
                            sMensajeError = mensajeErrorFirma;
                            log.Error("Proceso 6: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                            return;
                        }
                    }


                    try
                    {
                        entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(sRespuestaTabla);
                        sRespuestaTabla = entity.resp;
                    }
                    catch (Exception ex)
                    {
                        StackTrace st = new StackTrace(ex, true);
                        StackFrame frame = st.GetFrame(st.FrameCount - 1);
                        int linea = frame.GetFileLineNumber();
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                        sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Proceso 6: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }


                    /*
                     * Autorizacion Credito en Linea
                     */
                    sProceso = "Proceso 7";
                    sUrl4 += "&nomFirma=" + sNomFirma + "&pass=" + sPass + sParametroCorreo;
                    clsCertificadoElectronico.subirDocumento(sUrl4, picArray4, out sRespuestaAutorizacion, out sMensajeError);
                    sUrlEnviada = sUrl4;
                    sRespuestaSecurityData = sRespuestaAutorizacion;
                    if (sMensajeError.Length != 0)
                    {
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Proceso 7: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                    else
                    {
                        if (!clsUtilitariosFirma.IsDocSigned(sUrl4, sRespuestaAutorizacion, out sMensajeError))
                        {
                            mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                            sTipoError = sMensajeError;
                            sMensajeError = mensajeErrorFirma;
                            log.Error("Proceso 7: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                            return;
                        }
                    }

                    try
                    {
                        entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(sRespuestaAutorizacion);
                        sRespuestaAutorizacion = entity.resp;
                    }
                    catch (Exception ex)
                    {
                        StackTrace st = new StackTrace(ex, true);
                        StackFrame frame = st.GetFrame(st.FrameCount - 1);
                        int linea = frame.GetFileLineNumber();
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                        sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Proceso 7: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }

                    /*
                     * ADEMDUM CESANTIA
                     * SI el socio es empleado de crea
                     */
                    if(_esSocioEmpleado == 1)
                    {
                        sProceso = "Proceso 8";
                        sUrl5 += "&nomFirma=" + sNomFirma + "&pass=" + sPass + sParametroCorreo;
                        byte[] picArray5 = File.ReadAllBytes(sRutaAdemdum);
                        clsCertificadoElectronico.subirDocumento(sUrl5, picArray5, out sRespuestaAdemdum, out sMensajeError);
                        sUrlEnviada = sUrl5;
                        sRespuestaSecurityData = sRespuestaAdemdum;
                        if (sMensajeError.Length != 0)
                        {
                            sTipoError = sMensajeError;
                            sMensajeError = mensajeErrorFirma;
                            log.Error("Proceso 8: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                            return;
                        }
                        else
                        {
                            if (!clsUtilitariosFirma.IsDocSigned(sUrl5, sRespuestaAdemdum, out sMensajeError))
                            {
                                mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                                sTipoError = sMensajeError;
                                sMensajeError = mensajeErrorFirma;
                                log.Error("Proceso 8: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                                return;
                            }
                        }


                        try
                        {
                            entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(sRespuestaAdemdum);
                            sRespuestaAdemdum = entity.resp;
                        }
                        catch (Exception ex)
                        {
                            StackTrace st = new StackTrace(ex, true);
                            StackFrame frame = st.GetFrame(st.FrameCount - 1);
                            int linea = frame.GetFileLineNumber();
                            mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores.";
                            sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                            sMensajeError = mensajeErrorFirma;
                            log.Error("Proceso 8: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                            return;
                        }
                    }

                    bool grabarDocs = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                        .GrabarDocumentosFirmadosCredLinea(sNumCredito, sRespuestaS, sRespuestaSOli, sRespuestaTabla, sRespuestaAutorizacion, sRespuestaAdemdum, out sPVError, out sError);

                    if (sError.Length != 0)
                    {
                        sMensajeError = sError;
                        sTipoError = "ERROR : GUARDAR DOCUMENTOS FIRMADOS";
                        log.Error("Proceso 8: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }

                    if (sPVError.Length != 0)
                    {
                        sMensajeError = sPVError;
                        sTipoError = "MENSAJE BD : GUARDAR DOCUMENTOS FIRMADOS";
                        log.Error("Proceso 8: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                }
                else
                {
                    sTipoError = "ERROR : FIRMA PAGARE APP";
                    sMensajeError = mensajeErrorFirma;
                    log.Error("Proceso 8: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                }

            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sMensajeError = mensajeErrorFirma;
                sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                log.Error("Proceso 8: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
            }
        }

        private void FirmarDocumentoV2(string sRutaInstructivo, string sNombrePagarePDF, string sNombreSolicitudPDF, string sNombreTablaPDF, string sNombreAutorizacionPDF, string sNombreAdemdumPDF,
            string sRutaPagare, string sRutaSolicitud, string sRutaTabla, string sRutaAutorizacion, string sRutaAdemdum,
            string sNumCredito, string sCodProducto, string sTipoGarantia, string sCodGarantia,
            string sNombreSocio, string sCedula, string sCodSocio, out string sMensajeError, out string sTipoError, out string sRespuestaS)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            sMensajeError = ""; sTipoError = "";
            sRespuestaS = "";
            string sCodigoDactilar = "";
            string sVersion;
            string sNumPaso = "1";


            string sRespuestaTabla = "", sRespuestaSOli = "", sRespuestaAutorizacion = "", sRespuestaAdemdum = "", sUrlEnviada = "", sRespuestaSecurityData = "", sRespuestaPagare = "";
            string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar el crédito en línea. 
                                            Por favor comunicarse a cualquier oficina de la institución.";
            string sProceso = "";
            string sParametros = @"sNombrePagarePDF: " + sNombrePagarePDF
                + "  sNombreSolicitudPDF: " + sNombreSolicitudPDF
                + "  sNombreTablaPDF: " + sNombreTablaPDF
                + "  sNombreAutorizacionPDF: " + sNombreAutorizacionPDF
                + "  sNombreAdemdumPDF: " + sNombreAdemdumPDF
                + "  sRutaPagare: " + sRutaPagare
                + "  sRutaSolicitud: " + sRutaSolicitud
                + "  sRutaTabla: " + sRutaTabla
                + "  sRutaAutorizacion: " + sRutaAutorizacion
                + "  sRutaAdemdum: " + sRutaAdemdum + ", sNumCredito: " + sNumCredito
                + "  sNombreSocio: " + sNombreSocio + ", sCedula: " + sCedula + ", sCodSocio: " + sCodSocio;



            try
            {
                string sPVError, sError;

                sProceso = "Proceso " + sNumPaso;
                DataSet ds = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSociosFirmaDigital(sCodSocio, "1", out sPVError, out sError); // CodigoProducto: 1 - servicios2.securitydata.net.ec V3, 2 - 1 - servicios2.securitydata.net.ec V4
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sPVError = sPVError.Replace("\"", "-");
                        sPVError = sPVError.Replace("/", "-");
                        sPVError = sPVError.Replace("\n", "-");

                        sMensajeError = sPVError;
                        sTipoError = "MENSAJE BD : OBTENER LOS DATOS PARA LA FIRMA";

                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    }
                }
                else
                {
                    sError = sError.Replace("\"", "-");
                    sError = sError.Replace("/", "-");
                    sError = sError.Replace("\n", "-");

                    sMensajeError = sError;
                    sTipoError = "ERROR : OBTENER LOS DATOS PARA LA FIRMA";
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                string sDireccionIP, sNumeroCedula, sEmail, sNombre, sApellido1, sApellido2, sDireccion, sTelefono, sCiudad, sPais, sNombreArchivo, sUsuario, sPassword, sProvincia,
                    sCorreoFirma, sCopiaCorreoFirma;


                sNumPaso = "2";
                sProceso = "Proceso " + sNumPaso;
                byte[] picArray0 = File.ReadAllBytes(sRutaInstructivo);
                byte[] picArray1 = File.ReadAllBytes(sRutaPagare);
                byte[] picArray2 = File.ReadAllBytes(sRutaSolicitud);
                byte[] picArray3 = File.ReadAllBytes(sRutaTabla);
                byte[] picArray4 = File.ReadAllBytes(sRutaAutorizacion);

                log.Error("Proceso " + sNumPaso + ": OK - # " + sCodSocio.ToString());

                sProceso = "Proceso " + sNumPaso;
                try
                {
                    sDireccionIP = ds.Tables[0].Rows[0]["URL"].ToString();
                    sNumeroCedula = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    sEmail = ds.Tables[0].Rows[0]["email"].ToString();
                    sNombre = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    sApellido1 = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    sApellido2 = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    sDireccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    sDireccion = sDireccion.Trim(); // Quitar los espacios en blanco iniciales y finales
                    sTelefono = ds.Tables[0].Rows[0]["numero"].ToString();
                    sCiudad = ds.Tables[0].Rows[0]["ciudad"].ToString();
                    sPais = ds.Tables[0].Rows[0]["pais"].ToString();
                    sNombreArchivo = sNombrePagarePDF + ".pdf";
                    sUsuario = ds.Tables[0].Rows[0]["usuario"].ToString();
                    sPassword = ds.Tables[0].Rows[0]["password"].ToString();
                    sProvincia = ds.Tables[0].Rows[0]["provincia"].ToString();
                    sCorreoFirma = ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString();
                    sCopiaCorreoFirma = ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString();
                    sCodigoDactilar = ds.Tables[0].Rows[0]["codigo_dactilar"].ToString();

                    //Validar datos para la firma
                    //Cambio de Ricardo
                    if (!sNumeroCedula.Trim().Equals(sNumeroCedula))
                    {
                        mensajeErrorFirma = @"[FIRMA DIGITAL] Estimado socio(a) debe actualizar sus datos de identificación. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                        sMensajeError = mensajeErrorFirma;
                        sTipoError = "Datos Firma Digital: error de datos";

                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }

                    if (!sEmail.Trim().Equals(sEmail))
                    {
                        mensajeErrorFirma = @"[FIRMA DIGITAL] Estimado socio(a) debe actualizar sus datos de correo electrónico. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                        sMensajeError = mensajeErrorFirma;
                        sTipoError = "Datos Firma Digital: error de datos";

                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }

                    if (!sTelefono.Trim().Equals(sTelefono))
                    {
                        mensajeErrorFirma = @"[FIRMA DIGITAL] Estimado socio(a) debe actualizar sus datos de contacto (telefono). 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                        sMensajeError = mensajeErrorFirma;
                        sTipoError = "Datos Firma Digital: error de datos";

                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }

                    log.Error("Proceso " + sNumPaso + ": OK - # " + sCodSocio.ToString());

                }
                catch (Exception ex)
                {
                    mensajeErrorFirma = @"[FIRMA DIGITAL] Estimado socio(a) sus datos no se encuentran actualizados. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                    sMensajeError = mensajeErrorFirma;
                    sTipoError = "Datos Firma Digital: " + ex;

                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    return;
                }

                sNumPaso = "4";

                /*
                * Pagare
                */
                sProceso = "Proceso " + sNumPaso + "";
                #region Pagare

                PosicionFirma posicionesFirma1 = new PosicionFirma
                {
                    Posx = "",
                    Posy = "",
                    NumPag = "2",
                    posxPagare ="",
                    posyPagare = "",
                    numPagPagare = "",
                    PosxEmp = "",
                    PosyEmp = "",
                    NumPagEmp = "",
                    NomEtiqueta = "FirmaDigital1",
                    NomEtiqueta2 = "FirmaDigital2",
                    NomEtiquetaEmp = ""
                };

                sNombreArchivo = sNombrePagarePDF + ".pdf";

                var payloadFirma1 = new PayloadFirmaDoc
                {
                    Cedula = sCedula,
                    Nombre = sNombre,
                    CodDactilar = sCodigoDactilar,
                    Ap1 = sApellido1,
                    Ap2 = sApellido2,
                    Direccion = sDireccion,
                    Telefono = sTelefono,
                    Provincia = sProvincia,
                    Ciudad = sCiudad,
                    Pais = sPais,
                    Email = sEmail,
                    Nom = sNombreArchivo,
                    Usuario = sUsuario,
                    Password = sPassword,
                    ComprobanteBase64 = Convert.ToBase64String(picArray1),
                    GeneraFirma = "1",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = sCorreoFirma,
                    EmailEmpresaCopia = sCopiaCorreoFirma,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "0",
                    Identificador = sNumCredito,
                    Firmante = "pagare",
                    Posiciones = posicionesFirma1
                };
                //Define la versión de la firma
                sVersion = "5";
                //
                sUrlEnviada = sDireccionIP;
                string body1 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma1, sVersion);
                string documentoFirmado1 = "";
                string jsonRequestPag;
                string jsonResponsePag;
                clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma1, sVersion, out jsonRequestPag, out jsonResponsePag, out documentoFirmado1, out sMensajeError);
                sRespuestaSecurityData = documentoFirmado1;
                if (sMensajeError.Length != 0)
                {
                    //log.Info("Pagare Request Json: " + jsonRequestPag);
                    //log.Info("Pagare Response Json: " + jsonResponsePag);
                    sTipoError = "ERROR : FIRMA PAGARE APP";
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                }
                else {
                    if (!clsUtilitariosFirma.IsDocSigned(sDireccionIP, documentoFirmado1, out sMensajeError))
                    {
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. 1";
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;

                        log.Error("Pagare Request Json: " + jsonRequestPag);
                        log.Error("Pagare Response Json: " + jsonResponsePag);

                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }
                }

                string sNomFirma = "";
                string sPass = "";

                try
                {
                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado1);
                    sRespuestaPagare = entity.resp;
                    sNomFirma = entity.nomFirma;
                    sPass = entity.pass;
                    sRespuestaS = sRespuestaPagare;
                }
                catch (Exception ex)
                {
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);
                    int linea = frame.GetFileLineNumber();
                    mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                    sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + jsonRequestPag + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                    sMensajeError = mensajeErrorFirma;
                    
                    log.Error("Pagare Request Json: " + jsonRequestPag);
                    log.Error("Pagare Response Json: " + jsonResponsePag);

                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }



                #endregion Pagare


                sNumPaso = "5";
                #region Instructivo
                {



                    /*
                   * Instructivo
                   * No se envia cuando es con garantía de DPF 0 - 04 y Certificados de Aportación 2 - 05
                   * 
                   */
                    sProceso = "Proceso " + sNumPaso + "";

                    if ((sCodGarantia == "0" && sTipoGarantia == "04") || (sCodGarantia == "2" && sTipoGarantia == "05"))
                    {
                        log.Info("Socio: " + sCodSocio + " Proceso " + sNumPaso + ": No neceista enviar instructivo CRED: " + sTipoGarantia + " - " + sCodGarantia);
                    } 
                    else
                    {
                        PosicionFirma posicionesFirma0 = new PosicionFirma
                        {
                            Posx = "",
                            Posy = "",
                            NumPag = "6",
                            posxPagare = "",
                            posyPagare = "",
                            numPagPagare = "",
                            PosxEmp = "",
                            PosyEmp = "",
                            NumPagEmp = "",
                            NomEtiqueta = "",
                            NomEtiqueta2 = "",
                            NomEtiquetaEmp = ""
                        };
                        sNombreArchivo = "Instructivo.pdf";

                        var payloadFirma0 = new PayloadFirmaDoc
                        {
                            Cedula = sCedula,
                            Nombre = sNombre,
                            CodDactilar = sCodigoDactilar,
                            Ap1 = sApellido1,
                            Ap2 = sApellido2,
                            Direccion = sDireccion,
                            Telefono = sTelefono,
                            Provincia = sProvincia,
                            Ciudad = sCiudad,
                            Pais = sPais,
                            Email = sEmail,
                            Nom = sNombreArchivo,
                            Usuario = sUsuario,
                            Password = sPassword,
                            ComprobanteBase64 = Convert.ToBase64String(picArray0),
                            GeneraFirma = "3",
                            NomFirma = "",
                            Pass = "",
                            EmailEmpresa = sCorreoFirma,
                            EmailEmpresaCopia = sCopiaCorreoFirma,
                            IdFirmanteEmpresa = "",
                            EnvioMail = "0",
                            Identificador = sNumCredito,
                            Firmante = "instructivo",
                            Posiciones = posicionesFirma0
                        };

                        sUrlEnviada = sDireccionIP;

                        string body0 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma0, sVersion);
                        string documentoFirmado0 = "";
                        //clsCertificadoElectronico.subirDocumentoConPosicionFirmas(sDireccionIP, payloadFirma1, out documentoFirmado1, out sMensajeError);
                        string jsonRequestIns;
                        string jsonResponseIns;
                        clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma0, sVersion, out jsonRequestIns, out jsonResponseIns, out documentoFirmado0, out sMensajeError);
                        if (sMensajeError.Length != 0)
                        {
                            //log.Info("Pagare Request Json: " + jsonRequestPag);
                            //log.Info("Pagare Response Json: " + jsonResponsePag);
                            sTipoError = "ERROR : INSTRUCTIVO CREDITO APP";
                            log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        }
                        else
                        {
                            if (!clsUtilitariosFirma.IsDocLoad(sDireccionIP, documentoFirmado1, out sMensajeError))
                            {
                                mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                                Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                                sTipoError = sMensajeError;
                                sMensajeError = mensajeErrorFirma;

                                log.Error("Instructivo Request Json: " + jsonRequestPag);
                                log.Error("Instructivo Response Json: " + jsonResponsePag);

                                log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                                return;
                            }
                        }
                    }

                    sNumPaso = "6";

                }
                
                #endregion Instructivo

                //sParametros += "SNomFirma: " + sNomFirma + " sPass: " + sPass + sParametroCorreo;
                /*
                 * Solicitud credito
                 */

                sProceso = "Proceso " + sNumPaso + "";
                #region Solicitud

                PosicionFirma posicionesFirma2 = new PosicionFirma
                {
                    Posx = "",
                    Posy = "",
                    NumPag = "",
                    posxPagare = "",
                    posyPagare = "",
                    numPagPagare = "",
                    PosxEmp = "",
                    PosyEmp = "",
                    NumPagEmp = "",
                    NomEtiqueta = "FirmaDigital1",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };
                sNombreArchivo = sNombreSolicitudPDF + ".pdf";

                var payloadFirma2 = new PayloadFirmaDoc
                {
                    Cedula = sCedula,
                    Nombre = sNombre,
                    CodDactilar = sCodigoDactilar,
                    Ap1 = sApellido1,
                    Ap2 = sApellido2,
                    Direccion = sDireccion,
                    Telefono = sTelefono,
                    Provincia = sProvincia,
                    Ciudad = sCiudad,
                    Pais = sPais,
                    Email = sEmail,
                    Nom = sNombreArchivo,
                    Usuario = sUsuario,
                    Password = sPassword,
                    ComprobanteBase64 = Convert.ToBase64String(picArray2),
                    GeneraFirma = "0",
                    NomFirma = sNomFirma,
                    Pass = sPass,
                    EmailEmpresa = sCorreoFirma,
                    EmailEmpresaCopia = sCopiaCorreoFirma,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "0",
                    Identificador = sNumCredito,
                    Firmante = "",
                    Posiciones = posicionesFirma2
                };

                sUrlEnviada = sDireccionIP;

                string body2 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma2, sVersion);
                string documentoFirmado2 = "";
                //clsCertificadoElectronico.subirDocumentoConPosicionFirmas(sDireccionIP, payloadFirma2, out documentoFirmado2, out sMensajeError);
                string jsonRequestSol;
                string jsonResponseSol;
                clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma2, sVersion, out jsonRequestSol, out jsonResponseSol, out documentoFirmado2, out sMensajeError);
                sRespuestaSecurityData = documentoFirmado2;
                if (sMensajeError.Length != 0)
                {
                    //log.Info("Solicitud Request Json: " + jsonRequestSol);
                    //log.Info("Solicitud Response Json: " + jsonResponseSol);
                    sTipoError = "ERROR : FIRMA SOLICITUD APP";
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                }
                else
                {
                    if (!clsUtilitariosFirma.IsDocSigned(sDireccionIP, documentoFirmado2, out sMensajeError))
                    {
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Solicitud Request Json: " + jsonRequestSol);
                        log.Error("Solicitud Response Json: " + jsonResponseSol);
                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }
                }

                try
                {
                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado2);
                    sRespuestaSOli = entity.resp;
                }
                catch (Exception ex)
                {
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);
                    int linea = frame.GetFileLineNumber();
                    mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                    sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + jsonRequestSol + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                    sMensajeError = mensajeErrorFirma;
                    sMensajeError = mensajeErrorFirma;
                    log.Error("Solicitud Request Json: " + jsonRequestSol);
                    log.Error("Solicitud Response Json: " + jsonResponseSol);
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                #endregion Solicitud

                sNumPaso = "7";
                /*
                 * Tabla amortizacion
                 */
                sProceso = "Proceso " + sNumPaso + "";

                #region Tabla
                PosicionFirma posicionesFirma3 = new PosicionFirma
                {
                    Posx = "",
                    Posy = "",
                    NumPag = "",
                    posxPagare = "",
                    posyPagare = "",
                    numPagPagare = "",
                    PosxEmp = "",
                    PosyEmp = "",
                    NumPagEmp = "",
                    NomEtiqueta = "FirmaDigital1",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };
                sNombreArchivo = sNombreTablaPDF + ".pdf";

                var payloadFirma3 = new PayloadFirmaDoc
                {
                    Cedula = sCedula,
                    Nombre = sNombre,
                    CodDactilar = sCodigoDactilar,
                    Ap1 = sApellido1,
                    Ap2 = sApellido2,
                    Direccion = sDireccion,
                    Telefono = sTelefono,
                    Provincia = sProvincia,
                    Ciudad = sCiudad,
                    Pais = sPais,
                    Email = sEmail,
                    Nom = sNombreArchivo,
                    Usuario = sUsuario,
                    Password = sPassword,
                    ComprobanteBase64 = Convert.ToBase64String(picArray3),
                    GeneraFirma = "0",
                    NomFirma = sNomFirma,
                    Pass = sPass,
                    EmailEmpresa = sCorreoFirma,
                    EmailEmpresaCopia = sCopiaCorreoFirma,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "0",
                    Identificador = sNumCredito,
                    Firmante = "",
                    Posiciones = posicionesFirma3
                };

                sUrlEnviada = sDireccionIP;

                string body3 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma3, sVersion);
                string documentoFirmado3 = "";

                //clsCertificadoElectronico.subirDocumentoConPosicionFirmas(sDireccionIP, payloadFirma3, out documentoFirmado3, out sMensajeError);
                string jsonRequestTab;
                string jsonResponseTab;
                clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma3, sVersion, out jsonRequestTab, out jsonResponseTab, out documentoFirmado3, out sMensajeError);

                sRespuestaSecurityData = documentoFirmado3;
                if (sMensajeError.Length != 0)
                {
                    //log.Info("Tabla Amortizacion Request Json: " + jsonRequestTab);
                    //log.Info("Tabla Amortizacion Response Json: " + jsonResponseTab);
                    sTipoError = "ERROR : FIRMA TABLA AMORTIZACION APP";
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                }
                else
                {
                    if (!clsUtilitariosFirma.IsDocSigned(sDireccionIP, documentoFirmado3, out sMensajeError))
                    {
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Info("Tabla Amortizacion Request Json: " + jsonRequestTab);
                        log.Info("Tabla Amortizacion Response Json: " + jsonResponseTab);
                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }
                }

                try
                {
                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado3);
                    sRespuestaTabla = entity.resp;
                }
                catch (Exception ex)
                {
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);
                    int linea = frame.GetFileLineNumber();
                    mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. 3";
                    sTipoError = "Error al generar el credito. " + " Proceso: " + sNumPaso + " PARAMETROS: " + jsonRequestTab + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                    sMensajeError = mensajeErrorFirma;
                    log.Info("Tabla Amortizacion Request Json: " + jsonRequestTab);
                    log.Info("Tabla Amortizacion Response Json: " + jsonResponseTab);
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }
                #endregion Tabla

                sNumPaso = "8";
                /*
                 * Autorizacion Credito en Linea
                 */
                sProceso = "Proceso " + sNumPaso + "";

                #region Autorizacion
                PosicionFirma posicionesFirma4 = new PosicionFirma
                {
                    Posx = "",
                    Posy = "",
                    NumPag = "",
                    posxPagare = "",
                    posyPagare = "",
                    numPagPagare = "",
                    PosxEmp = "",
                    PosyEmp = "",
                    NumPagEmp = "",
                    NomEtiqueta = "FirmaDigital1",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };
                sNombreArchivo = sNombreAutorizacionPDF + ".pdf";

                string enviar, firmar;
                if (_esSocioEmpleado == 1)
                {
                    firmar = "0";
                }
                else
                {
                    firmar = "2";
                }

                var payloadFirma4 = new PayloadFirmaDoc
                {
                    Cedula = sCedula,
                    Nombre = sNombre,
                    CodDactilar = sCodigoDactilar,
                    Ap1 = sApellido1,
                    Ap2 = sApellido2,
                    Direccion = sDireccion,
                    Telefono = sTelefono,
                    Provincia = sProvincia,
                    Ciudad = sCiudad,
                    Pais = sPais,
                    Email = sEmail,
                    Nom = sNombreArchivo,
                    Usuario = sUsuario,
                    Password = sPassword,
                    ComprobanteBase64 = Convert.ToBase64String(picArray4),
                    GeneraFirma = firmar,
                    NomFirma = sNomFirma,
                    Pass = sPass,
                    EmailEmpresa = sCorreoFirma,
                    EmailEmpresaCopia = sCopiaCorreoFirma,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "0",
                    Identificador = sNumCredito,
                    Firmante = "",
                    Posiciones = posicionesFirma4
                };
                sUrlEnviada = sDireccionIP;

                string body4 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma4, sVersion);
                string documentoFirmado4 = "";
                //clsCertificadoElectronico.subirDocumentoConPosicionFirmas(sDireccionIP, payloadFirma4, out documentoFirmado4, out sMensajeError);
                string jsonRequestAut;
                string jsonResponseAut;
                clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma4, sVersion, out jsonRequestAut, out jsonResponseAut, out documentoFirmado4, out sMensajeError);

                sRespuestaSecurityData = documentoFirmado4;
                if (sMensajeError.Length != 0)
                {
                    //log.Info("Autorizacion Request Json: " + jsonRequestAut);
                    //log.Info("Autorizacion Response Json: " + jsonResponseAut);
                    sTipoError = "ERROR : FIRMA AUTORIZACION APP";
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                }
                else
                {
                    if (!clsUtilitariosFirma.IsDocSigned(sDireccionIP, documentoFirmado4, out sMensajeError))
                    {
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Info("Autorizacion Request Json: " + jsonRequestAut);
                        log.Info("Autorizacion Response Json: " + jsonResponseAut);
                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }
                }

                try
                {
                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado4);
                    sRespuestaAutorizacion = entity.resp;
                }
                catch (Exception ex)
                {
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);
                    int linea = frame.GetFileLineNumber();
                    mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                    sTipoError = "Error al generar el credito. " + " Proceso: " + sNumPaso + " PARAMETROS: " + jsonRequestAut + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                    sMensajeError = mensajeErrorFirma;
                    log.Info("Autorizacion Request Json: " + jsonRequestAut);
                    log.Info("Autorizacion Response Json: " + jsonResponseAut);
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }
                #endregion Autorizacion

                sNumPaso = "9";
                /*
                 * ADEMDUM CESANTIA
                 * SI el socio es empleado de crea
                 */

                string documentoFirmado5 = "";
                if (_esSocioEmpleado == 1)
                {
                    sProceso = "Proceso 9";
                    #region Adendum   
                    
                    byte[] picArray5 = File.ReadAllBytes(sRutaAdemdum);

                    PosicionFirma posicionesFirma5 = new PosicionFirma
                    {
                        Posx = "",
                        Posy = "",
                        NumPag = "",
                        posxPagare = "",
                        posyPagare = "",
                        numPagPagare = "",
                        PosxEmp = "",
                        PosyEmp = "",
                        NumPagEmp = "",
                        NomEtiqueta = "FirmaDigital1",
                        NomEtiqueta2 = "",
                        NomEtiquetaEmp = ""
                    };
                    sNombreArchivo = sNombreAdemdumPDF + ".pdf";

                    var payloadFirma5 = new PayloadFirmaDoc
                    {
                        Cedula = sCedula,
                        Nombre = sNombre,
                        CodDactilar = sCodigoDactilar,
                        Ap1 = sApellido1,
                        Ap2 = sApellido2,
                        Direccion = sDireccion,
                        Telefono = sTelefono,
                        Provincia = sProvincia,
                        Ciudad = sCiudad,
                        Pais = sPais,
                        Email = sEmail,
                        Nom = sNombreArchivo,
                        Usuario = sUsuario,
                        Password = sPassword,
                        ComprobanteBase64 = Convert.ToBase64String(picArray5),
                        GeneraFirma = "2",
                        NomFirma = sNomFirma,
                        Pass = sPass,
                        EmailEmpresa = sCorreoFirma,
                        EmailEmpresaCopia = sCopiaCorreoFirma,
                        IdFirmanteEmpresa = "",
                        EnvioMail = "0",
                        Identificador = sNumCredito,
                        Firmante = "",
                        Posiciones = posicionesFirma4
                    };
                    sUrlEnviada = sDireccionIP;

                    string body5 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma5, sVersion);
                    
                    //clsCertificadoElectronico.subirDocumentoConPosicionFirmas(sDireccionIP, payloadFirma5, out documentoFirmado5, out sMensajeError);
                    string jsonRequestCes;
                    string jsonResponseCes;
                    clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma5, sVersion, out jsonRequestCes, out jsonResponseCes, out documentoFirmado5, out sMensajeError);
                    sRespuestaSecurityData = documentoFirmado5;
                    if (sMensajeError.Length != 0)
                    {
                        //log.Info("Adendum Cesantia Request Json: " + jsonRequestCes);
                        //log.Info("Adendum Cesantia Response Json: " + jsonResponseCes);
                        sTipoError = "ERROR : FIRMA ADEMDUM APP";
                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    }
                    else
                    {
                        if (!clsUtilitariosFirma.IsDocSigned(sDireccionIP, documentoFirmado4, out sMensajeError))
                        {
                            mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                            sTipoError = sMensajeError;
                            sMensajeError = mensajeErrorFirma;
                            log.Info("Adendum Cesantia Request Json: " + jsonRequestCes);
                            log.Info("Adendum Cesantia Response Json: " + jsonResponseCes);
                            log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                            return;
                        }
                    }

                    try
                    {
                        var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado5);
                        sRespuestaAdemdum = entity.resp;
                    }
                    catch (Exception ex)
                    {
                        StackTrace st = new StackTrace(ex, true);
                        StackFrame frame = st.GetFrame(st.FrameCount - 1);
                        int linea = frame.GetFileLineNumber();
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. Proceso " + sNumPaso + "";
                        sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + jsonRequestCes + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                        sMensajeError = mensajeErrorFirma;
                        log.Info("Adendum Cesantia Request Json: " + jsonRequestCes);
                        log.Info("Adendum Cesantia Response Json: " + jsonResponseCes);
                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                    #endregion Adendum
                }

                //sRespuestaS

                bool grabarDocs = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                    .GrabarDocumentosFirmadosCredLinea(sNumCredito, sRespuestaPagare, sRespuestaSOli, sRespuestaTabla, sRespuestaAutorizacion, sRespuestaAdemdum, out sPVError, out sError);

                if (_esSocioEmpleado == 1)
                {
                    sProceso = "Proceso 10";
                }
                else
                {
                    sProceso = "Proceso 9";
                }
                
                if (sError.Length != 0)
                {
                    sMensajeError = sError;
                    sTipoError = "ERROR : GUARDAR DOCUMENTOS FIRMADOS";
                    log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                if (sPVError.Length != 0)
                {
                    sMensajeError = sPVError;
                    sTipoError = "MENSAJE BD : GUARDAR DOCUMENTOS FIRMADOS";
                    log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sMensajeError = mensajeErrorFirma;
                sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
            }
        }

        private void FirmarDocSolV2(string sNombreSolicitudPDF, string sRutaSolicitud,
    string sNumCredito, string sNombreSocio, string sCedula, string sCodSocio, out string sMensajeError, out string sTipoError, out string sRespuestaS)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            sMensajeError = ""; sTipoError = "";
            sRespuestaS = "";
            string sVersion;
            string sRespuestaTabla = "", sRespuestaSOli = "", sRespuestaAutorizacion = "", sRespuestaAdemdum = "", sUrlEnviada = "", sRespuestaSecurityData = "", sRespuestaPagare = "";
            string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar el crédito en línea. 
                                            Por favor comunicarse a cualquier oficina de la institución.";
            string sProceso = "";
            string sParametros = @"sNombreTablaPDF: " + sNombreSolicitudPDF
                + "  sRutaTabla: " + sRutaSolicitud
                + ", sNumCredito: " + sNumCredito
                + "  sNombreSocio: " + sNombreSocio + ", sCedula: " + sCedula + ", sCodSocio: " + sCodSocio;

            try
            {
                string sPVError, sError;

                sProceso = "Proceso 1";
                DataSet ds = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSociosFirmaDigital(sCodSocio, "1", out sPVError, out sError); // CodigoProducto: 1 - servicios2.securitydata.net.ec V3, 2 - 1 - servicios2.securitydata.net.ec V4
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sPVError = sPVError.Replace("\"", "-");
                        sPVError = sPVError.Replace("/", "-");
                        sPVError = sPVError.Replace("\n", "-");

                        sMensajeError = sPVError;
                        sTipoError = "MENSAJE BD : OBTENER LOS DATOS PARA LA FIRMA";

                        log.Error("Proceso 1: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    }
                }
                else
                {
                    sError = sError.Replace("\"", "-");
                    sError = sError.Replace("/", "-");
                    sError = sError.Replace("\n", "-");

                    sMensajeError = sError;
                    sTipoError = "ERROR : OBTENER LOS DATOS PARA LA FIRMA";
                    log.Error("Proceso 1: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                string sDireccionIP, sNumeroCedula, sEmail, sNombre, sApellido1, sApellido2, sDireccion, sTelefono, sCiudad, sPais, sNombreArchivo, sUsuario, sPassword, sProvincia,
                    sCorreoFirma, sCopiaCorreoFirma;

                sProceso = "Proceso 2";
                byte[] picArray2 = File.ReadAllBytes(sRutaSolicitud);

                log.Error("Proceso 2: OK - # " + sCodSocio.ToString());

                sProceso = "Proceso 3";
                try
                {
                    sDireccionIP = ds.Tables[0].Rows[0]["URL"].ToString();
                    sNumeroCedula = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    sEmail = ds.Tables[0].Rows[0]["email"].ToString();
                    sNombre = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    sApellido1 = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    sApellido2 = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    sDireccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    sTelefono = ds.Tables[0].Rows[0]["numero"].ToString();
                    sCiudad = ds.Tables[0].Rows[0]["ciudad"].ToString();
                    sPais = ds.Tables[0].Rows[0]["pais"].ToString();
                    sNombreArchivo = sNombreSolicitudPDF + ".pdf";
                    sUsuario = ds.Tables[0].Rows[0]["usuario"].ToString();
                    sPassword = ds.Tables[0].Rows[0]["password"].ToString();
                    sProvincia = ds.Tables[0].Rows[0]["provincia"].ToString();
                    sCorreoFirma = ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString();
                    sCopiaCorreoFirma = ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString();

                    log.Error("Proceso 3: OK - # " + sCodSocio.ToString());

                }
                catch (Exception ex)
                {
                    mensajeErrorFirma = @"[FIRMA DIGITAL] Estimado socio(a) sus datos no se encuentran actualizados. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                    sMensajeError = mensajeErrorFirma;
                    sTipoError = "Datos Firma Digital: " + ex;

                    log.Error("Proceso 3: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    return;
                }


                /*
                * Solicitud credito
                */

                sProceso = "Proceso 5";
                #region Solicitud

                PosicionFirma posicionesFirma2 = new PosicionFirma
                {
                    Posx = "",
                    Posy = "",
                    NumPag = "",
                    PosxEmp = "",
                    PosyEmp = "",
                    NumPagEmp = "",
                    NomEtiqueta = "FirmaDigital1",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };
                sNombreArchivo = sNombreSolicitudPDF + ".pdf";

                var payloadFirma2 = new PayloadFirmaDoc
                {
                    Cedula = sCedula,
                    Nombre = sNombre,
                    Ap1 = sApellido1,
                    Ap2 = sApellido2,
                    Direccion = sDireccion,
                    Telefono = sTelefono,
                    Provincia = sProvincia,
                    Ciudad = sCiudad,
                    Pais = sPais,
                    Email = sEmail,
                    Nom = sNombreArchivo,
                    Usuario = sUsuario,
                    Password = sPassword,
                    ComprobanteBase64 = Convert.ToBase64String(picArray2),
                    GeneraFirma = "1",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = sCorreoFirma,
                    EmailEmpresaCopia = sCopiaCorreoFirma,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "0",
                    Identificador = "Solicitud_" + sNumCredito,
                    Firmante = "",
                    Posiciones = posicionesFirma2
                };

                sUrlEnviada = sDireccionIP;
                sVersion = "5";
                string body2 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma2, sVersion);
                string documentoFirmado2 = "";
                //clsCertificadoElectronico.subirDocumentoConPosicionFirmas(sDireccionIP, payloadFirma2, sVersion, out documentoFirmado2, out sMensajeError);
                string jsonRequestSol;
                string jsonResponseSol;
                clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma2, sVersion, out jsonRequestSol, out jsonResponseSol, out documentoFirmado2, out sMensajeError);
                sRespuestaSecurityData = documentoFirmado2;
                if (sMensajeError.Length != 0)
                {
                    //log.Info("Solicitud Request Json: " + jsonRequestSol);
                    //log.Info("Solicitud Response Json: " + jsonResponseSol);
                    sTipoError = "ERROR : FIRMA SOLICITUD APP";
                    log.Error("Proceso 5: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                }
                else
                {
                    if (!clsUtilitariosFirma.IsDocSigned(sDireccionIP, documentoFirmado2, out sMensajeError))
                    {
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. 2";
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Error("Solicitud Request Json: " + jsonRequestSol);
                        log.Error("Solicitud Response Json: " + jsonResponseSol);
                        log.Error("Proceso 5: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }
                }

                try
                {
                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado2);
                    sRespuestaSOli = entity.resp;
                }
                catch (Exception ex)
                {
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);
                    int linea = frame.GetFileLineNumber();
                    mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. 2";
                    sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + jsonRequestSol + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                    sMensajeError = mensajeErrorFirma;
                    sMensajeError = mensajeErrorFirma;
                    log.Error("Solicitud Request Json: " + jsonRequestSol);
                    log.Error("Solicitud Response Json: " + jsonResponseSol);
                    log.Error("Proceso 5: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                #endregion Solicitud


                //sRespuestaS

                bool grabarDocs = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                    .GrabarDocSolFirmadosCredLinea(sNumCredito, sRespuestaSOli, out sPVError, out sError);

                if (_esSocioEmpleado == 1)
                {
                    sProceso = "Proceso 9";
                }
                else
                {
                    sProceso = "Proceso 8";
                }

                if (sError.Length != 0)
                {
                    sMensajeError = sError;
                    sTipoError = "ERROR : GUARDAR SOLICITUD DOCUMENTOS FIRMADOS";
                    log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                if (sPVError.Length != 0)
                {
                    sMensajeError = sPVError;
                    sTipoError = "MENSAJE BD : GUARDAR SOLICITUD DOCUMENTOS FIRMADOS";
                    log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sMensajeError = mensajeErrorFirma;
                sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
            }
        }

        private void FirmarDocTablaV2(string sNombreTablaPDF, string sRutaTabla,
            string sNumCredito, string sNombreSocio, string sCedula, string sCodSocio, out string sMensajeError, out string sTipoError, out string sRespuestaS)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            sMensajeError = ""; sTipoError = "";
            sRespuestaS = "";
            string sVersion;
            string sRespuestaTabla = "", sRespuestaSOli = "", sRespuestaAutorizacion = "", sRespuestaAdemdum = "", sUrlEnviada = "", sRespuestaSecurityData = "", sRespuestaPagare = "";
            string mensajeErrorFirma = @"Estimado socio(a) existe inconvenientes al generar el crédito en línea. 
                                            Por favor comunicarse a cualquier oficina de la institución.";
            string sProceso = "";
            string sParametros = @"sNombreTablaPDF: " + sNombreTablaPDF
                + "  sRutaTabla: " + sRutaTabla
                + ", sNumCredito: " + sNumCredito
                + "  sNombreSocio: " + sNombreSocio + ", sCedula: " + sCedula + ", sCodSocio: " + sCodSocio;

            try
            {
                string sPVError, sError;

                sProceso = "Proceso 1";
                DataSet ds = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSociosFirmaDigital(sCodSocio, "1", out sPVError, out sError); // CodigoProducto: 1 - servicios2.securitydata.net.ec V3, 2 - 1 - servicios2.securitydata.net.ec V4
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sPVError = sPVError.Replace("\"", "-");
                        sPVError = sPVError.Replace("/", "-");
                        sPVError = sPVError.Replace("\n", "-");

                        sMensajeError = sPVError;
                        sTipoError = "MENSAJE BD : OBTENER LOS DATOS PARA LA FIRMA";

                        log.Error("Proceso 1: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    }
                }
                else
                {
                    sError = sError.Replace("\"", "-");
                    sError = sError.Replace("/", "-");
                    sError = sError.Replace("\n", "-");

                    sMensajeError = sError;
                    sTipoError = "ERROR : OBTENER LOS DATOS PARA LA FIRMA";
                    log.Error("Proceso 1: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                string sDireccionIP, sNumeroCedula, sEmail, sNombre, sApellido1, sApellido2, sDireccion, sTelefono, sCiudad, sPais, sNombreArchivo, sUsuario, sPassword, sProvincia,
                    sCorreoFirma, sCopiaCorreoFirma;

                sProceso = "Proceso 2";
                byte[] picArray3 = File.ReadAllBytes(sRutaTabla);

                log.Error("Proceso 2: OK - # " + sCodSocio.ToString());

                sProceso = "Proceso 3";
                try
                {
                    sDireccionIP = ds.Tables[0].Rows[0]["URL"].ToString();
                    sNumeroCedula = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    sEmail = ds.Tables[0].Rows[0]["email"].ToString();
                    sNombre = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    sApellido1 = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    sApellido2 = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    sDireccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    sTelefono = ds.Tables[0].Rows[0]["numero"].ToString();
                    sCiudad = ds.Tables[0].Rows[0]["ciudad"].ToString();
                    sPais = ds.Tables[0].Rows[0]["pais"].ToString();
                    sNombreArchivo = sNombreTablaPDF + ".pdf";
                    sUsuario = ds.Tables[0].Rows[0]["usuario"].ToString();
                    sPassword = ds.Tables[0].Rows[0]["password"].ToString();
                    sProvincia = ds.Tables[0].Rows[0]["provincia"].ToString();
                    sCorreoFirma = ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString();
                    sCopiaCorreoFirma = ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString();

                    log.Error("Proceso 3: OK - # " + sCodSocio.ToString());

                }
                catch (Exception ex)
                {
                    mensajeErrorFirma = @"[FIRMA DIGITAL] Estimado socio(a) sus datos no se encuentran actualizados. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                    sMensajeError = mensajeErrorFirma;
                    sTipoError = "Datos Firma Digital: " + ex;

                    log.Error("Proceso 3: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    return;
                }

                /*
                 * Tabla amortizacion
                 */

                sProceso = "Proceso 6";

                #region Tabla
                PosicionFirma posicionesFirma3 = new PosicionFirma
                {
                    Posx = "",
                    Posy = "",
                    NumPag = "",
                    PosxEmp = "",
                    PosyEmp = "",
                    NumPagEmp = "",
                    NomEtiqueta = "FirmaDigital1",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };
                sNombreArchivo = sNombreTablaPDF + ".pdf";

                var payloadFirma3 = new PayloadFirmaDoc
                {
                    Cedula = sCedula,
                    Nombre = sNombre,
                    Ap1 = sApellido1,
                    Ap2 = sApellido2,
                    Direccion = sDireccion,
                    Telefono = sTelefono,
                    Provincia = sProvincia,
                    Ciudad = sCiudad,
                    Pais = sPais,
                    Email = sEmail,
                    Nom = sNombreArchivo,
                    Usuario = sUsuario,
                    Password = sPassword,
                    ComprobanteBase64 = Convert.ToBase64String(picArray3),
                    GeneraFirma = "1",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = sCorreoFirma,
                    EmailEmpresaCopia = sCopiaCorreoFirma,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "1",
                    Identificador = "TablaAmortizacion_" + sNumCredito,
                    Firmante = "",
                    Posiciones = posicionesFirma3
                };

                sUrlEnviada = sDireccionIP;
                sVersion = "5";
                string body3 = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma3, sVersion);
                string documentoFirmado3 = "";

                //clsCertificadoElectronico.subirDocumentoConPosicionFirmas(sDireccionIP, payloadFirma3, out documentoFirmado3, out sMensajeError);
                string jsonRequestTab;
                string jsonResponseTab;
                clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma3, sVersion, out jsonRequestTab, out jsonResponseTab, out documentoFirmado3, out sMensajeError);

                sRespuestaSecurityData = documentoFirmado3;
                if (sMensajeError.Length != 0)
                {
                    //log.Info("Tabla Amortizacion Request Json: " + jsonRequestTab);
                    //log.Info("Tabla Amortizacion Response Json: " + jsonResponseTab);
                    sTipoError = "ERROR : FIRMA TABLA AMORTIZACION APP";
                    log.Error("Proceso 6: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                }
                else
                {
                    if (!clsUtilitariosFirma.IsDocSigned(sDireccionIP, documentoFirmado3, out sMensajeError))
                    {
                        mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. 3";
                        sTipoError = sMensajeError;
                        sMensajeError = mensajeErrorFirma;
                        log.Info("Tabla Amortizacion Request Json: " + jsonRequestTab);
                        log.Info("Tabla Amortizacion Response Json: " + jsonResponseTab);
                        log.Error("Proceso 6: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        return;
                    }
                }

                try
                {
                    var entity = new JavaScriptSerializer().Deserialize<clsVariablesJson>(documentoFirmado3);
                    sRespuestaTabla = entity.resp;
                }
                catch (Exception ex)
                {
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);
                    int linea = frame.GetFileLineNumber();
                    mensajeErrorFirma = @"Estimado(a) socio(a), ha ocurrido un problema con el proceso de firma electronica.
                                            Por favor comunicarse con cualquiera de nuestros asesores. 3";
                    sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + jsonRequestTab + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                    sMensajeError = mensajeErrorFirma;
                    log.Info("Tabla Amortizacion Request Json: " + jsonRequestTab);
                    log.Info("Tabla Amortizacion Response Json: " + jsonResponseTab);
                    log.Error("Proceso 5: " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }
                #endregion Tabla

                //sRespuestaS

                bool grabarDocs = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]))
                    .GrabarDocTablaFirmadosCredLinea(sNumCredito, sRespuestaTabla, out sPVError, out sError);

                if (_esSocioEmpleado == 1)
                {
                    sProceso = "Proceso 9";
                }
                else
                {
                    sProceso = "Proceso 8";
                }

                if (sError.Length != 0)
                {
                    sMensajeError = sError;
                    sTipoError = "ERROR : GUARDAR TABLA DOCUMENTOS FIRMADOS";
                    log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

                if (sPVError.Length != 0)
                {
                    sMensajeError = sPVError;
                    sTipoError = "MENSAJE BD : GUARDAR TABLA DOCUMENTOS FIRMADOS";
                    log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    return;
                }

            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sMensajeError = mensajeErrorFirma;
                sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
            }
        }

        public clsRespuestasJSON NotificarSocio(string sNumCredito, string sCodProducto, string sCodProdGarantia, string sTipoGarantia, string sCodGarantia, string sCodSocio)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            String sMensajeError = "", sTipoError = "", sCodigoDactilar="";
            string sParametros="";
            string sVersion;

            String sNumPaso = "11";
            clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };

            string sUrlEnviada = "", sRespuestaSecurityData = "";
            string mensajeErrorEnvio = @"Estimado socio(a) existe inconvenientes al enviar la notificación del crédito smart. 
                                            Por favor comunicarse a cualquier oficina de la institución. Proceso " + sNumPaso;
            string sProceso = "";

            try
            {
                string sPVError, sError;

                sProceso = "Proceso " + sNumPaso;
                DataSet ds = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosSociosFirmaDigital(sCodSocio, "1", out sPVError, out sError); // CodigoProducto: 1 - servicios2.securitydata.net.ec V3, 2 - 1 - servicios2.securitydata.net.ec V4
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sPVError = sPVError.Replace("\"", "-");
                        sPVError = sPVError.Replace("/", "-");
                        sPVError = sPVError.Replace("\n", "-");

                        sMensajeError = sPVError;
                        sTipoError = "MENSAJE BD : OBTENER LOS DATOS PARA LA FIRMA";

                        log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                        respuesta.CodigoError = "1";
                        respuesta.DescripcionError = sMensajeError;
                        return respuesta;
                    }
                }
                else
                {
                    sError = sError.Replace("\"", "-");
                    sError = sError.Replace("/", "-");
                    sError = sError.Replace("\n", "-");

                    sMensajeError = sError;
                    sTipoError = "ERROR : OBTENER LOS DATOS PARA LA FIRMA";
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }

                string sDireccionIP, sNumeroCedula, sEmail, sNombre, sApellido1, sApellido2, sDireccion, sTelefono, sCiudad, sPais, sNombreArchivo, sUsuario, sPassword, sProvincia,
                    sCorreoFirma, sCopiaCorreoFirma;


                sProceso = "Proceso " + sNumPaso;
                log.Error("Proceso " + sNumPaso + ": OK - # " + sCodSocio.ToString());
                try
                {
                    sDireccionIP = ds.Tables[0].Rows[0]["URL"].ToString();
                    sNumeroCedula = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString().Trim();
                    sEmail = ds.Tables[0].Rows[0]["email"].ToString().Trim();
                    sNombre = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    sApellido1 = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    sApellido2 = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    sDireccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                                 ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    sDireccion = sDireccion.Trim(); // Quitar los espacios en blanco iniciales y finales
                    sTelefono = ds.Tables[0].Rows[0]["numero"].ToString().Trim();
                    sCiudad = ds.Tables[0].Rows[0]["ciudad"].ToString();
                    sPais = ds.Tables[0].Rows[0]["pais"].ToString();
                    sNombreArchivo = "";
                    sUsuario = ds.Tables[0].Rows[0]["usuario"].ToString();
                    sPassword = ds.Tables[0].Rows[0]["password"].ToString();
                    sProvincia = ds.Tables[0].Rows[0]["provincia"].ToString();
                    sCorreoFirma = ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString();
                    sCopiaCorreoFirma = ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString();
                    sCodigoDactilar = ds.Tables[0].Rows[0]["codigo_dactilar"].ToString();

                    log.Error("Proceso " + sNumPaso + ": OK - # " + sCodSocio.ToString());

                }
                catch (Exception ex)
                {
                    mensajeErrorEnvio = @"[NOTIFICAR SOCIO] Estimado socio(a) sus datos no se encuentran actualizados. 
                                        Por favor acercarse a cualquier oficina de la institución para solucionar el inconveniente.";
                    sMensajeError = mensajeErrorEnvio;
                    sTipoError = "Datos notificación socio: " + ex;

                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }

                sParametros = "sNumCredito: " + sNumCredito
                + "  sNombreSocio: " + sApellido1 + " " + sApellido2 + " " + sNombre + ", sCedula: " + sNumeroCedula + ", sCodSocio: " + sCodSocio;

                sNumPaso = "12";

                /*
                * Notificar
                */
                sProceso = "Proceso " + sNumPaso + " - Notificar Socio";
                #region Notificar

                PosicionFirma posicionesFirma = new PosicionFirma
                {
                    Posx = "",
                    Posy = "",
                    NumPag = "",
                    posxPagare = "",
                    posyPagare = "",
                    numPagPagare = "",
                    PosxEmp = "",
                    PosyEmp = "",
                    NumPagEmp = "",
                    NomEtiqueta = "",
                    NomEtiqueta2 = "",
                    NomEtiquetaEmp = ""
                };


                var payloadFirma = new PayloadFirmaDoc
                {
                    Cedula = sNumeroCedula,
                    Nombre = sNombre,
                    CodDactilar = sCodigoDactilar,
                    Ap1 = sApellido1,
                    Ap2 = sApellido2,
                    Direccion = sDireccion,
                    Telefono = sTelefono,
                    Provincia = sProvincia,
                    Ciudad = sCiudad,
                    Pais = sPais,
                    Email = sEmail,
                    Nom = sNombreArchivo,
                    Usuario = sUsuario,
                    Password = sPassword,
                    ComprobanteBase64 = "",
                    GeneraFirma = "4",
                    NomFirma = "",
                    Pass = "",
                    EmailEmpresa = sCorreoFirma,
                    EmailEmpresaCopia = sCopiaCorreoFirma,
                    IdFirmanteEmpresa = "",
                    EnvioMail = "1",
                    Identificador = sNumCredito,
                    Firmante = "",
                    Posiciones = posicionesFirma
                };

                sUrlEnviada = sDireccionIP;
                sVersion = "5";
                string body = clsCertificadoElectronico.ConvertPayloadToJSON(payloadFirma, sVersion);
                string documentoFirmado = "";
                string jsonRequestPag;
                string jsonResponsePag;
                clsCertificadoElectronico.subirDocConPosFirmasLog(sDireccionIP, payloadFirma, sVersion, out jsonRequestPag, out jsonResponsePag, out documentoFirmado, out sMensajeError);
                sRespuestaSecurityData = documentoFirmado;
                if (sMensajeError.Length != 0)
                {
                    //log.Info("Pagare Request Json: " + jsonRequestPag);
                    //log.Info("Pagare Response Json: " + jsonResponsePag);
                    sTipoError = "ERROR : NOTIFICAR SOCIO APP";
                    log.Error("Pagare Request Json: " + jsonRequestPag);
                    log.Error("Pagare Response Json: " + jsonResponsePag);
                    log.Error("Proceso " + sNumPaso + ": " + sMensajeError + sTipoError + "# " + sCodSocio.ToString());
                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = sMensajeError;
                    return respuesta;
                }
                #endregion Notificar
                return respuesta;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sMensajeError = mensajeErrorEnvio;
                sTipoError = "Error al generar el credito. " + " Proceso: " + sProceso + " PARAMETROS: " + sParametros + " " + ex.Message + " en la linea: " + linea + " Url Enviada: " + sUrlEnviada + " Respuesta:" + sRespuestaSecurityData;
                log.Error(sProceso + sMensajeError + sTipoError + "# " + sCodSocio.ToString());

                respuesta.CodigoError = "1";
                respuesta.DescripcionError = sMensajeError;
                return respuesta;
            }
        }


        public void GenerarDocumentos(string sDesctinoEconomicoDescripcion,
                                      string sNombreSocio,
                                      string sCedula,
                                      string sCodSocio,
                                      string sNumCredito,
                                      string sCodProducto,
                                      string sCodSucursal,
                                      string sNumMeses,
                                      string sTasaInteres,
                                      string sTipoGarantia,
                                      string sCodProdGarantia,
                                      out string sPagareFirmado,
                                      out clsRespuestasJSON sRespuesta)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            sPagareFirmado = "";
            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";
            string sError = "";
            string sNombrePagarePDF = "", sNombreSOliPDF = "", sNombreTablaPDF = "", sNombreAutorizacionPDF = "", sNombreAdemdum = "";
            string sRutaPagare = "", sRutaSolicitud = "", sRutaTabla = "", sRutaAutorizacion = "", sRutaAdemdum = "";

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                DataSet ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from sifv_sucursales  WHERE codigo_sucursal=" + sCodSucursal, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Sucursales: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreSucursal = ds.Tables[0].Rows[0]["descripcion"].ToString();

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from Cred_Web_Param_Productos  WHERE codigo_producto=" + sCodProducto, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Parametros Credito Smart: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreProducto = ds.Tables[0].Rows[0]["descripcion"].ToString();

                //GenerarPDF("", sNombreSocio, sCedula, sNumCredito, sCodSocio, out sNombrePagarePDF, out sRutaPagare,
                //           out sRespuesta, out sPagareFirmado);
               
                ImpPagarePDF(sNombreSocio, sCedula, sNumCredito, sCodProducto, sCodSocio, sTipoGarantia, sCodProdGarantia, out sNombrePagarePDF, out sRutaPagare,
                            out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO PAGARÉ";
                    log.Error("ImprimirPagarePDF: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }

                //impSolicitudCredito(sTasaInteres, sNumMeses, sCodProducto, sNombreProducto, sNumCredito, sCodProducto, sNombreSucursal, sCodSocio, out sNombreSOliPDF, out sRutaSolicitud, out sRespuesta);
                impSolicitudCredito2(sTasaInteres, sNumMeses, sCodProducto, sNombreProducto, sNumCredito, sCodProducto, sNombreSucursal, sCodSocio, sTipoGarantia, sCodProdGarantia, out sNombreSOliPDF, out sRutaSolicitud, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO SOLICITUD DE CRÉDITO";
                    log.Error("impSolicitudCredito2: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }

                //ImprimeTablaAmortizaconPDF(sNombreSocio, sNumCredito, sCodSocio, out sRutaTabla, out sNombreTablaPDF, out sRespuesta);
                ImprimeTablaCreditoPDF(sDesctinoEconomicoDescripcion, sNombreSocio, sNumCredito, sCodProducto, sCodSocio, sTipoGarantia, sCodProdGarantia, out sRutaTabla, out sNombreTablaPDF, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO TABLA DE AMORTIZACIÓN";
                    log.Error("ImprimeTablaCreditoPDF: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }

                ImprimeAutorizacion(sNumCredito, sCodSocio, sCedula, sCodProducto, sTipoGarantia, sCodProdGarantia, out sRutaAutorizacion, out sNombreAutorizacionPDF, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO AUTORIZACIÓN";
                    log.Error("ImprimeAutorizacion: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }

                _esSocioEmpleado = EsEmpleadoCrea(sCodSocio);
                if(_esSocioEmpleado == -1)
                {
                    sRespuesta = new clsRespuestasJSON
                    {
                        CodigoError = "1",
                        DescripcionError = "Hubo un problema al verificar si el socio es empleado de la cooperativa.",
                        TipoError = "Hubo un problema al verificar si el socio es empleado de la cooperativa."
                    };
                    log.Error("EsEmpleadoCREA: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                } 
                else if(_esSocioEmpleado == 1)
                {
                    ImprimirAdemdumCesantia(sNumCredito, sNombreSocio, sCedula, out sNombreAdemdum, out sRutaAdemdum, out sRespuesta);
                    if(sRespuesta.CodigoError != "0")
                    {
                        sRespuesta.TipoError = "DOCUMENTO ADEMDUM CESANTIA";
                        log.Error("Cesantía: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                }                

                string sMensajeError = "", sTipoError = "";
                FirmarDocumento(sNombrePagarePDF, sNombreSOliPDF, sNombreTablaPDF, sNombreAutorizacionPDF, sNombreAdemdum, sRutaPagare, sRutaSolicitud, sRutaTabla, sRutaAutorizacion, sRutaAdemdum, sNumCredito,
                                sNombreSocio, sCedula, sCodSocio, out sMensajeError, out sTipoError, out sPagareFirmado);
                if (sMensajeError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sMensajeError;
                    sRespuesta.TipoError = sTipoError;
                    log.Error("FirmarDocumentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                }
                else
                {
                    sRespuesta.CodigoError = "0";
                    sRespuesta.DescripcionError = "";
                    sRespuesta.TipoError = "";
                    log.Error("FirmarDocumentos: OK " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                }
            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "ERROR DE WEBSERVICE";
                sRespuesta.DescripcionError = "" + ex.Message;
                log.Error("Genera Documentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
            }
        }

        public void GenerarDocumentosV2(string sDesctinoEconomicoDescripcion,
                                      string sNombreSocio,
                                      string sCedula,
                                      string sCodSocio,
                                      string sNumCredito,
                                      string sCodProducto,
                                      string sCodSucursal,
                                      string sNumMeses,
                                      string sTipoGarantia,
                                      string scodProdGarantia,
                                      out string sPagareFirmado,
                                      out clsRespuestasJSON sRespuesta,
                                      Boolean sinFirmas)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            sPagareFirmado = "";
            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";
            string sError = "";
            string sNombrePagarePDF = "", sNombreSOliPDF = "", sNombreTablaPDF = "", sNombreAutorizacionPDF = "", sNombreAdemdum = "";
            string sRutaPagare = "", sRutaSolicitud = "", sRutaTabla = "", sRutaAutorizacion = "", sRutaAdemdum = "";

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                DataSet ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from sifv_sucursales  WHERE codigo_sucursal=" + sCodSucursal, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Sucursales: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreSucursal = ds.Tables[0].Rows[0]["descripcion"].ToString();

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from Cred_Web_Param_Productos  WHERE codigo_producto=" + sCodProducto, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Parametros Credito Smart: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreProducto = ds.Tables[0].Rows[0]["descripcion"].ToString();

                // Obtener tasa de interes cambios PV commit: 53027b56

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select tasa_interes from cred_creditos  WHERE numero_credito=" + sNumCredito, out sError));
                string sTasaInteres = ds.Tables[0].Rows[0]["tasa_interes"].ToString();
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Parametros Credito Smart: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }

                // Fin cambio PV 

                //GenerarPDF("", sNombreSocio, sCedula, sNumCredito, sCodSocio, out sNombrePagarePDF, out sRutaPagare,
                //           out sRespuesta, out sPagareFirmado);
                ImpPagarePDF(sNombreSocio, sCedula, sNumCredito, sCodProducto, sCodSocio, sTipoGarantia, scodProdGarantia, out sNombrePagarePDF, out sRutaPagare,
                            out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO PAGARÉ";
                    log.Error("ImprimirPagarePDF: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }


                //impSolicitudCredito(sTasaInteres, sNumMeses, sCodProducto, sNombreProducto, sNumCredito, sCodProducto, sNombreSucursal, sCodSocio, out sNombreSOliPDF, out sRutaSolicitud, out sRespuesta);
                impSolicitudCredito2(sTasaInteres, sNumMeses, sCodProducto, sNombreProducto, sNumCredito, sCodProducto, sNombreSucursal, sCodSocio, sTipoGarantia, scodProdGarantia, out sNombreSOliPDF, out sRutaSolicitud, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO SOLICITUD DE CRÉDITO";
                    log.Error("impSolicitudCredito2: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }


                //ImprimeTablaAmortizaconPDF(sNombreSocio, sNumCredito, sCodSocio, out sRutaTabla, out sNombreTablaPDF, out sRespuesta);
                ImprimeTablaCreditoPDF(sDesctinoEconomicoDescripcion, sNombreSocio, sNumCredito, sCodProducto, sCodSocio, sTipoGarantia, scodProdGarantia, out sRutaTabla, out sNombreTablaPDF, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO TABLA DE AMORTIZACIÓN";
                    log.Error("ImprimeTablaCreditoPDF: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }


                ImprimeAutorizacion(sNumCredito, sCodSocio, sCodProducto, sCedula, sTipoGarantia, scodProdGarantia, out sRutaAutorizacion, out sNombreAutorizacionPDF, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO AUTORIZACIÓN";
                    log.Error("ImprimeAutorizacion: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }


                _esSocioEmpleado = EsEmpleadoCrea(sCodSocio);
                if (_esSocioEmpleado == -1)
                {
                    sRespuesta = new clsRespuestasJSON
                    {
                        CodigoError = "1",
                        DescripcionError = "Hubo un problema al verificar si el socio es empleado de la cooperativa.",
                        TipoError = "Hubo un problema al verificar si el socio es empleado de la cooperativa."
                    };
                    log.Error("EsEmpleadoCREA: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                else if (_esSocioEmpleado == 1)
                {
                    ImprimirAdemdumCesantia(sNumCredito, sNombreSocio, sCedula, out sNombreAdemdum, out sRutaAdemdum, out sRespuesta);
                    if (sRespuesta.CodigoError != "0")
                    {
                        sRespuesta.TipoError = "DOCUMENTO ADEMDUM CESANTIA";
                        log.Error("Cesantía: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                }

                //Obtiene la ruta del Instructivo
                string sUnidad = "C:\\";
                string sNombreDirectorio = "Images\\creditosSmart";

                string sNombreArchivo = "Instructivo";
                string sRutaPrincipal = sUnidad + @"temp\\" + sNombreDirectorio;

                string pathInstr = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";
                




                string sMensajeError = "", sTipoError = "";

                if (!sinFirmas)
                {
                    FirmarDocumentoV2(pathInstr, sNombrePagarePDF, sNombreSOliPDF, sNombreTablaPDF, sNombreAutorizacionPDF, sNombreAdemdum, sRutaPagare, sRutaSolicitud, sRutaTabla, sRutaAutorizacion, sRutaAdemdum, sNumCredito,
                                    sCodProducto, sTipoGarantia, scodProdGarantia,
                                    sNombreSocio, sCedula, sCodSocio, out sMensajeError, out sTipoError, out sPagareFirmado);
                    if (sMensajeError.Length != 0)
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sMensajeError;
                        sRespuesta.TipoError = sTipoError;
                        log.Error("FirmarDocumentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                }

                sRespuesta.CodigoError = "0";
                sRespuesta.DescripcionError = "";
                sRespuesta.TipoError = "";
                log.Error("FirmarDocumentos: OK " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                return;
            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "ERROR DE WEBSERVICE";
                sRespuesta.DescripcionError = "" + ex.Message;
                log.Error("Genera Documentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
            }
        }

        public void GenerarDocSolV2(string sDesctinoEconomicoDescripcion,
                                      string sNombreSocio,
                                      string sCedula,
                                      string sCodSocio,
                                      string sNumCredito,
                                      string sCodProducto,
                                      string sCodSucursal,
                                      string sNumMeses,
                                      string sTasaInteres,
                                      string sTipoGarantia,
                                      string scodProdGarantia,
                                      out string sPagareFirmado,
                                      out clsRespuestasJSON sRespuesta,
                                      Boolean sinFirmas)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            sPagareFirmado = "";
            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";
            string sError = "";
            string sNombrePagarePDF = "", sNombreSOliPDF = "", sNombreTablaPDF = "", sNombreAutorizacionPDF = "", sNombreAdemdum = "";
            string sRutaPagare = "", sRutaSolicitud = "", sRutaTabla = "", sRutaAutorizacion = "", sRutaAdemdum = "";

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                DataSet ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from sifv_sucursales  WHERE codigo_sucursal=" + sCodSucursal, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Sucursales: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreSucursal = ds.Tables[0].Rows[0]["descripcion"].ToString();

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from Cred_Web_Param_Productos  WHERE codigo_producto=" + sCodProducto, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Parametros Credito Smart: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreProducto = ds.Tables[0].Rows[0]["descripcion"].ToString();

                //GenerarPDF("", sNombreSocio, sCedula, sNumCredito, sCodSocio, out sNombrePagarePDF, out sRutaPagare,
                //           out sRespuesta, out sPagareFirmado);

                //impSolicitudCredito(sTasaInteres, sNumMeses, sCodProducto, sNombreProducto, sNumCredito, sCodProducto, sNombreSucursal, sCodSocio, out sNombreSOliPDF, out sRutaSolicitud, out sRespuesta);
                impSolicitudCredito2(sTasaInteres, sNumMeses, sCodProducto, sNombreProducto, sNumCredito, sCodProducto, sNombreSucursal, sCodSocio, sTipoGarantia, scodProdGarantia, out sNombreSOliPDF, out sRutaSolicitud, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO SOLICITUD DE CRÉDITO";
                    log.Error("impSolicitudCredito2: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }

                string sMensajeError = "", sTipoError = "";

                if (!sinFirmas)
                {
                    FirmarDocSolV2(sNombreSOliPDF, sRutaSolicitud, sNumCredito,
                                    sNombreSocio, sCedula, sCodSocio, out sMensajeError, out sTipoError, out sPagareFirmado);
                    if (sMensajeError.Length != 0)
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sMensajeError;
                        sRespuesta.TipoError = sTipoError;
                        log.Error("FirmarSolDocumentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                }

                sRespuesta.CodigoError = "0";
                sRespuesta.DescripcionError = "";
                sRespuesta.TipoError = "";
                log.Error("FirmarSolDocumentos: OK " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());

            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "ERROR DE WEBSERVICE";
                sRespuesta.DescripcionError = "" + ex.Message;
                log.Error("Genera Solicitud Documentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
            }
        }

        public void GenerarDocTablaV2(string sDesctinoEconomicoDescripcion,
                                      string sNombreSocio,
                                      string sCedula,
                                      string sCodSocio,
                                      string sNumCredito,
                                      string sCodProducto,
                                      string sCodSucursal,
                                      string sNumMeses,
                                      string sTasaInteres,
                                      string sTipoGarantia,
                                      string scodProdGarantia,
                                      out string sPagareFirmado,
                                      out clsRespuestasJSON sRespuesta,
                                      Boolean sinFirmas)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            sPagareFirmado = "";
            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";
            string sError = "";
            string sNombrePagarePDF = "", sNombreSOliPDF = "", sNombreTablaPDF = "", sNombreAutorizacionPDF = "", sNombreAdemdum = "";
            string sRutaPagare = "", sRutaSolicitud = "", sRutaTabla = "", sRutaAutorizacion = "", sRutaAdemdum = "";

            try
            {
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                DataSet ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from sifv_sucursales  WHERE codigo_sucursal=" + sCodSucursal, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Sucursales: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreSucursal = ds.Tables[0].Rows[0]["descripcion"].ToString();

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                ds = ((new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select descripcion from Cred_Web_Param_Productos  WHERE codigo_producto=" + sCodProducto, out sError));
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE BASE DE DATOS";
                    sRespuesta.DescripcionError = sError;
                    log.Error("Parametros Credito Smart: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }
                string sNombreProducto = ds.Tables[0].Rows[0]["descripcion"].ToString();

                //GenerarPDF("", sNombreSocio, sCedula, sNumCredito, sCodSocio, out sNombrePagarePDF, out sRutaPagare,
                //           out sRespuesta, out sPagareFirmado);

                //ImprimeTablaAmortizaconPDF(sNombreSocio, sNumCredito, sCodSocio, out sRutaTabla, out sNombreTablaPDF, out sRespuesta);
                ImprimeTablaCreditoPDF(sDesctinoEconomicoDescripcion, sNombreSocio, sNumCredito, sCodProducto, sCodSocio, sTipoGarantia, scodProdGarantia, out sRutaTabla, out sNombreTablaPDF, out sRespuesta);
                if (sRespuesta.CodigoError != "0")
                {
                    sRespuesta.TipoError = "DOCUMENTO TABLA DE AMORTIZACIÓN";
                    log.Error("ImprimeTablaCreditoPDF: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                    return;
                }

                string sMensajeError = "", sTipoError = "";

                if (!sinFirmas)
                {
                    FirmarDocTablaV2(sNombreTablaPDF, sRutaTabla, sNumCredito,
                                    sNombreSocio, sCedula, sCodSocio, out sMensajeError, out sTipoError, out sPagareFirmado);
                    if (sMensajeError.Length != 0)
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sMensajeError;
                        sRespuesta.TipoError = sTipoError;
                        log.Error("FirmarTablaDocumentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
                        return;
                    }
                }

                sRespuesta.CodigoError = "0";
                sRespuesta.DescripcionError = "";
                sRespuesta.TipoError = "";
                log.Error("FirmarTablaDocumentos: OK " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());

            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "ERROR DE WEBSERVICE";
                sRespuesta.DescripcionError = "" + ex.Message;
                log.Error("Genera Tabla Documentos: " + sRespuesta.DescripcionError + sRespuesta.TipoError + "# " + sCodSocio.ToString());
            }
        }





        private void impSolicitudCredito2(string sTasaInteres, string sNumMeses, string sCodigoTipoCred, string sNombreTipoCred, string sNumCreditox, string sCodigoProducto, string sNombreAgencia, string sNroSociox, string sTipoGarantia, string sCodProdGarantia, out string sOUTNombreSolicitud, out string sRutaSolicitud, out clsRespuestasJSON sRespuesta)
        {
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            clsInformacionCredito clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string sPVError = "", sError = "";
            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";

            sRutaSolicitud = "";

            sOUTNombreSolicitud = "";
            string sTipoIdentificacion;

            try
            {
                bool sFirmaConyuge = false;

                string sPatrimonio = null;
                string sUnidad = "C";
                string sNombreDirectorio = "SolicitudesCreditoLinea";

                string sNombreArchivo = "Solicitud_" + sNumCreditox;
                sOUTNombreSolicitud = sNombreArchivo;
                string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;

                string fic = sRutaPrincipal + @"\" + sOUTNombreSolicitud + ".pdf";
                //string fic = r.pathTemp + @"temp\" + sNombreArchivo + ".pdf";

                Directory.CreateDirectory(sRutaPrincipal);
                File.Delete(fic);

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtDatos = clsSoliCred.CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + sNroSociox, out sError);
                sTipoIdentificacion = dtDatos.Tables[0].Rows[0]["codigo_identificacion"].ToString().Trim();
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CARGAR DATOS SOCIOS";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtDatosVinculados = clsSoliCred.CargarDatosSql("select * from V_socios_vinculados WHERE CODIGO_SOCIO=" + sNroSociox, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CARGAR DATOS SOCIOS VINCULADOS";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtDatosCredito = clsSoliCred.CargarDatosSql("select * from v_creditos where CCREDITO=" + sNumCreditox, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CARGAR DATOS CREDITO";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //DataSet dtRefPersonales = clsSoliCred.CargarDatosSql("SELECT * FROM  SOCIOS_REFERENCIAS_PERSONALES where codigo_socio=" + sNroSociox, out sError);
                DataSet dtRefPersonales = clsSoliCred.CargarDatosSql("select vs.codigo_socio, vs.nombre_rp as rper_nombre, vs.direccion_rp as rper_direccion, telefono_rp as rper_telefono, num_reg_rf as num_registro from  v_datos_socios vs where codigo_socio=" + sNroSociox, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CARGAR REFERENCIAS PERSONALES";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //DataSet dtRefComerciales = clsSoliCred.CargarDatosSql("SELECT * from socios_referencias_comerciales where codigo_socio=" + sNroSociox, out sError);
                DataSet dtRefComerciales = clsSoliCred.CargarDatosSql("select vs.codigo_socio, establecimiento_rc reco_estableci, valor_credito_rc as reco_deuda, plazo_rc as reco_plazo, plazo_peiodo_rc as reco_per_plazo, telef_estab_rc as reco_telefono, num_registro_rc as num_registro from v_datos_socios vs where codigo_socio=" + sNroSociox, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CARGAR REFERENCIAS COMEERCIALES";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //---OJO REVISAR
                DataSet dt1 = clsSoliCred.P_REPORTES_CREDITO("1", sNumCreditox, sNroSociox, sCodigoProducto, "1", out sPatrimonio, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CARGAR DATOS SOLICITUD CREDITO";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //DataSet d1 = clsSoliCred.CargarDatosSql(" select "
                //                                                  + "(select ciudad from sifv_sucursales where codigo_sucursal=c.codigo_sucursal) as ciudad"
                //                                                  + " from cred_creditos c where rownum=1 and numero_credito=" + sNumCreditox, out sError);   


                /*                DataSet d1 = clsSoliCred.CargarDatosSql(" select "
                                                                                  + "(select (select descripcion from vimacoop.sifv_ciudades \r\n        " +
                                                                                              "where codigo_pais||codigo_provincia||codigo_ciudad = ag.codigo_pais||ag.codigo_provincia||ag.codigo_ciudad) \r\n" +
                                                                                              "from VIMACOOP.sifv_agencias ag where codigo_agencia=c.codigo_sucursal) as ciudad"
                                                                                  + " from cred_creditos c where rownum=1 and numero_credito=" + sNumCreditox, out sError);*/

                DataSet d1 = clsSoliCred.CargarDatosSql(String.Format(@"SELECT
                                                                        (
                                                                            SELECT
                                                                                (
                                                                                    SELECT
                                                                                        descripcion
                                                                                    FROM
                                                                                        vimacoop.sifv_ciudades
                                                                                    WHERE
                                                                                            codigo_pais = ag.codigo_pais
                                                                                        AND codigo_provincia = ag.codigo_provincia
                                                                                        AND codigo_ciudad = ag.codigo_ciudad
                                                                                )
                                                                            FROM
                                                                                vimacoop.sifv_agencias ag
                                                                            WHERE
                                                                                ag.codigo_agencia = c.codigo_sucursal
                                                                        ) AS ciudad
                                                                    FROM
                                                                        cred_creditos c
                                                                    WHERE
                                                                            ROWNUM = 1
                                                                        AND numero_credito = {0}", sNumCreditox), out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CARGAR DATOS CIUDAD";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                
                DataSet dtJefeAge = clsSoliCred.CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo "
                                                                    + "from sifv_usuarios_sistema where codigo_sucursal = " + "1"
                                                                    + "and trim(usu_cargo)like '%Jefe de Agencia%' and estado = 'A'", out sError);

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //----DATOS SOCIOS PAGARE--
                DataSet dti = clsSoliCred.DatosSocioImpPag(sNroSociox, sNumCreditox, "1", out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : DATOS SOCIOS PAGARE";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS SOCIO PAGARE";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //-----DATOS GARANTES PAGARE---
                DataSet dsGar = clsSoliCred.DatosGarantesImpPag("1", sNumCreditox, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : DATOS GARANTES PAGARE";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS GARANTES PAGARE";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //****TABLA DE AMORTIZACION***
                DataSet dsCS = clsSoliCred.DatosCuentasSocios("1", sNumCreditox, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : CUENTAS";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : CUENTAS";
                    return;
                }


                if (dti.Tables[0].Rows.Count != 0)
                {
                    if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                        sFirmaConyuge = true;
                }

                //// Verificacion seguroDesgravamen
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                bool tieneSeguroDesgravamen = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).TieneSeguroDesgravamen(sNroSociox, out sError);
                if (!string.IsNullOrWhiteSpace(sError))
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : SEGURO DESGRAVAMEN";
                    sRespuesta.DescripcionError = "No se pudo verificar seguro desgravamen: " + sError;
                    return;
                }

                Document Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Ricardo Velastegui");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
                //Doc.SetMargins(30.0f, 30.0f, 50f, 30f);
                //Doc.SetMargins(20.0f, 20.0f, 80.0f, 70f);
                Doc.SetMargins(72.0f, 72.0f, 105.0f, 60.0f);

                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
                PDFFooter pdf = new PDFFooter();
                
                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
                //pdf.sRutaEncabezado = @"\Images\creditosSmart\cabecera.png";
                //pdf.sRutaPiePagina = @"\Images\creditosSmart\footer.png";

                pdf.sRutaEncabezado = @"\Images\creditosSmart\headersolicitud1.png";
                pdf.sRutaPiePagina = @"\Images\creditosSmart\footerdocumento1.png";

                writer.PageEvent = pdf;

                Doc.Open();

                string fontDefault = BaseFont.TIMES_ROMAN;
                int sizeDefaultTitleGen = 16;
                int sizeDefaultTitle = 12;
                int sizeDefault = 10;
                BaseColor FontColourTitle = new BaseColor(31, 73, 125);

                //Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, sizeDefault, Font.BOLDITALIC);
                Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, sizeDefault, Font.BOLDITALIC);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, sizeDefault, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, sizeDefault, Font.BOLD);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, sizeDefault, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, sizeDefaultTitle, Font.NORMAL);
                Font letraNegrita = FontFactory.GetFont(FontFactory.TIMES, sizeDefault, Font.BOLD, BaseColor.BLACK);

                PdfPTable tcab = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tcab.WidthPercentage = 90;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tcab.TotalWidth = page.Width - 144.0f;                 //Le damos el tamaño de la tabla
                tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tcab.HorizontalAlignment = 0;
                float[] widthsCab = new float[] { .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tcab.SetWidths(widthsCab);                            //Agregamos los anchos a nuestra tabla
                tcab.SpacingBefore = 10f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tDatCred = new PdfPTable(2);
                tDatCred.WidthPercentage = 100;
                tDatCred.TotalWidth = page.Width - 144.0f;
                tDatCred.LockedWidth = true;
                tDatCred.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, };
                tDatCred.SetWidths(widthstDatCred);
                tDatCred.SpacingBefore = 10f;

                PdfPTable tDatPer = new PdfPTable(2);
                tDatPer.WidthPercentage = 90;
                tDatPer.TotalWidth = page.Width - 144.0f;
                tDatPer.LockedWidth = true;
                tDatPer.HorizontalAlignment = 0;
                float[] widthstDatPer = new float[] { .1f, .1f, };
                tDatPer.SetWidths(widthstDatPer);
                tDatPer.SpacingBefore = 10f;

                PdfPTable tDatCony = new PdfPTable(2);
                tDatCony.WidthPercentage = 100;
                tDatCony.TotalWidth = page.Width - 144.0f;
                tDatCony.LockedWidth = true;
                tDatCony.HorizontalAlignment = 0;
                float[] widthstDatCony = new float[] { .1f, .1f };
                tDatCony.SetWidths(widthstDatCony);
                tDatCony.SpacingBefore = 10f;

                PdfPTable tDatActEco = new PdfPTable(2);
                tDatActEco.WidthPercentage = 100;
                tDatActEco.TotalWidth = page.Width - 144.0f;
                tDatActEco.LockedWidth = true;
                tDatActEco.HorizontalAlignment = 0;
                float[] widthstDatActEco = new float[] { .1f, .1f, };
                tDatActEco.SetWidths(widthstDatActEco);
                tDatActEco.SpacingBefore = 10f;

                PdfPTable tDatActEcoPJ = new PdfPTable(2);
                tDatActEcoPJ.WidthPercentage = 100;
                tDatActEcoPJ.TotalWidth = page.Width - 144.0f;
                tDatActEcoPJ.LockedWidth = true;
                tDatActEcoPJ.HorizontalAlignment = 0;
                float[] widthsttDatActEcoPJ = new float[] { .1f, .1f, };
                tDatActEcoPJ.SetWidths(widthsttDatActEcoPJ);
                tDatActEcoPJ.SpacingBefore = 10f;

                PdfPTable tDatActEcoCony = new PdfPTable(2);
                tDatActEcoCony.WidthPercentage = 100;
                tDatActEcoCony.TotalWidth = page.Width - 144.0f;
                tDatActEcoCony.LockedWidth = true;
                tDatActEcoCony.HorizontalAlignment = 0;
                float[] widthsttDatActEcoCony = new float[] { .1f, .1f, };
                tDatActEcoCony.SetWidths(widthsttDatActEcoCony);
                tDatActEcoCony.SpacingBefore = 10f;

                PdfPTable tDat = new PdfPTable(1);
                tDat.WidthPercentage = 100;
                tDat.TotalWidth = page.Width - 144.0f;
                //tDat.LockedWidth = true;
                tDat.HorizontalAlignment = 0;
                float[] widthsttDat = new float[] { .1f };
                tDat.SetWidths(widthsttDat);
                tDat.SpacingBefore = 10f;

                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                clsTexto t = new clsTexto();

                PdfPTable tDatCell1 = new PdfPTable(1);
                tDatCell1.WidthPercentage = 100;
                tDatCell1.TotalWidth = page.Width - 144.0f;
                tDatCell1.HorizontalAlignment = 0;
                float[] widthsttDatCell1 = new float[] { .1f };
                tDat.SetWidths(widthsttDatCell1);
                tDat.SpacingBefore = 10f;

                PdfPTable tDatTitulo = new PdfPTable(1);
                tDatTitulo.WidthPercentage = 100;
                tDatTitulo.TotalWidth = page.Width - 144.0f;
                tDatTitulo.HorizontalAlignment = 0;
                float[] widthsttDatTitulo = new float[] { .1f };
                tDatTitulo.SetWidths(widthsttDatCell1);
                tDatTitulo.SpacingBefore = 10f;

                iTextSharp.text.Chunk title = new iTextSharp.text.Chunk
                (""
                  + "\n", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefaultTitleGen, Font.BOLD, FontColourTitle));

                Chunk c = new Chunk
                ("Nº " + sNumCreditox+"\n", FontFactory.GetFont(fontDefault, sizeDefaultTitle, Font.BOLD));
                Paragraph p = new Paragraph();
                p.Alignment = Element.ALIGN_CENTER;
                p.Add(title);
                p.Add(c);
                BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
                //        Font times = new Font(bfTimes, 12, iTextSharp.text.Font.ITALIC, Color.RED);
                //       Font times2 = new Font(bfTimes, 12, iTextSharp.text.Font.NORMAL, Color.BLACK);
                Doc.Add(p);

                Font letraTituloBlanco = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD, BaseColor.WHITE);

                try
                {
                    //***********************INFORMACION DEL SOLICITANTE**************************
                    //DateTime fecha2 = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy"));
                    DateTime fecha2 = Convert.ToDateTime(dtDatosCredito.Tables[0].Rows[0]["FECHA"].ToString());
                    string FechaValida = fecha2.AddDays(+int.Parse("10")).ToString("dd/MM/yyyy");

                    PdfPCell celd1bb = new PdfPCell(new Phrase("INFORMACIÓN DEL SOLICITANTE ", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 2;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tcab.AddCell(celd1bb);

                  
                    Rectangle pagePiePagina = Doc.PageSize;
                    PdfPTable Footer = new PdfPTable(1);
                    Footer.TotalWidth = pagePiePagina.Width;
                    r2d2 rRuta = new r2d2();
                    /*PdfPCell image = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\Images\creditosSmart\botonSolicitud.png"), true);
                    image.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celda1 = new PdfPCell((image));
                    celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celda1.PaddingLeft = 190f;
                    celda1.PaddingRight = 190f;
                    image.Border = Rectangle.NO_BORDER;
                    */
                    Footer.HorizontalAlignment = Element.ALIGN_CENTER;
                    //Footer.AddCell(celda1);//--image
                    Footer.WriteSelectedRows(0, 10, 10, 760, writer.DirectContent);

                    PdfPCell celd1 = new PdfPCell(new Phrase("Fecha Creación Solicitud", letravalor));
                    celd1.BorderColor = BaseColor.BLACK;
                    celd1.Border = Rectangle.BOX;
                    celd1.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd1.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd1.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(dt1.Tables[2].Rows[0]["FECHA_SOLICITUD"].ToString(), letravalor));
                    celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd2.BorderColor = BaseColor.BLACK;
                    celd2.Border = Rectangle.BOX;
                    celd2.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd2.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab.AddCell(celd2);

                    PdfPCell celd7 = new PdfPCell(new Phrase("Agencia", letravalor));
                    celd7.BorderColor = BaseColor.BLACK;
                    celd7.Border = Rectangle.BOX;
                    celd7.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd7.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd7.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(sNombreAgencia, letravalor));
                    celd8.BorderColor = BaseColor.BLACK;
                    celd8.Border = Rectangle.BOX;
                    celd8.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd8.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd8.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("CREA Móvil", letravalor));
                    celd9.BorderColor = BaseColor.BLACK;
                    celd9.Border = Rectangle.BOX;
                    celd9.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd9.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase("PROCESOS AUTOMATICOS", letravalor));
                    celd10.BorderColor = BaseColor.BLACK;
                    celd10.Border = Rectangle.BOX;
                    celd10.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd10.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab.AddCell(celd10);

                    //***********************FIN INFORMACION DEL SOLICITANTE**************************
                    Doc.Add(tcab);
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : INFORMACION DEL SOLICITANTE";
                    return;
                }

                try
                {
                    //***********************DATOS DEL CREDITO**************************


                    PdfPCell celd1bb = new PdfPCell(new Phrase("DATOS DEL CRÉDITO ", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 2;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDatCred.AddCell(celd1bb);

                    PdfPCell celd15 = new PdfPCell(new Phrase("Monto", letravalor));
                    celd15.BorderColor = BaseColor.BLACK;
                    celd15.Border = Rectangle.BOX;
                    celd15.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd15.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd15.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase(Convert.ToDecimal(dtDatosCredito.Tables[0].Rows[0]["MONTO"].ToString()).ToString("###,###.00"), letravalor));
                    celd16.BorderColor = BaseColor.BLACK;
                    celd16.Border = Rectangle.BOX;
                    celd16.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd16.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd16.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase("Plazo", letravalor));
                    celd17.BorderColor = BaseColor.BLACK;
                    celd17.Border = Rectangle.BOX;
                    celd17.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd17.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd17.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd17.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase(sNumMeses, letravalor));
                    celd18.BorderColor = BaseColor.BLACK;
                    celd18.Border = Rectangle.BOX;
                    celd18.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd18.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd18.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd18);

                    PdfPCell celd19 = new PdfPCell(new Phrase("Cuota", letravalor));
                    celd19.BorderColor = BaseColor.BLACK;
                    celd19.Border = Rectangle.BOX;
                    celd19.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd19.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd19.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd19);

                    decimal cuota, rubro, resultado;

                    //---validar poliza
                    if (dsCS.Tables[0].Rows.Count == 1)
                    {
                        cuota = Convert.ToDecimal(dsCS.Tables[1].Rows[0]["PAGO"].ToString());
                        rubro = Convert.ToDecimal(dsCS.Tables[1].Rows[0]["RUBROS"].ToString());
                        resultado = cuota + rubro;
                    }
                    else
                    {
                        cuota = Convert.ToDecimal(dsCS.Tables[1].Rows[1]["PAGO"].ToString());
                        rubro = Convert.ToDecimal(dsCS.Tables[1].Rows[1]["RUBROS"].ToString());
                        resultado = cuota + rubro;
                    }

                    PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDecimal(resultado).ToString("###,##0.00"), letravalor));
                    celd20.BorderColor = BaseColor.BLACK;
                    celd20.Border = Rectangle.BOX;
                    celd20.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd20.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd20.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd20);

                    PdfPCell celd21 = new PdfPCell(new Phrase("Tasa de Interés", letravalor));
                    celd21.BorderColor = BaseColor.BLACK;
                    celd21.Border = Rectangle.BOX;
                    celd21.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd21.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd21.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd21);

                    PdfPCell celd22 = new PdfPCell(new Phrase(sTasaInteres + "%", letravalor));
                    celd22.BorderColor = BaseColor.BLACK;
                    celd22.Border = Rectangle.BOX;
                    celd22.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd22.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd22.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd22);

                    PdfPCell celd11 = new PdfPCell(new Phrase("Tipo de crédito", letravalor));
                    celd11.BorderColor = BaseColor.BLACK;
                    celd11.Border = Rectangle.BOX;
                    celd11.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd11.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd11.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(sNombreTipoCred + " - Original", letravalor));
                    celd12.BorderColor = BaseColor.BLACK;
                    celd12.Border = Rectangle.BOX;
                    celd12.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd12.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd12.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase("Destino", letravalor));
                    celd13.BorderColor = BaseColor.BLACK;
                    celd13.Border = Rectangle.BOX;
                    celd13.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd13.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd13);

                    PdfPCell celd14 = new PdfPCell(new Phrase("CONSUMO", letravalor));
                    celd14.BorderColor = BaseColor.BLACK;
                    celd14.Border = Rectangle.BOX;
                    celd14.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd14.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCred.AddCell(celd14);
                    //***********************FIN DATOS DEL CREDITO**************************

                    Doc.Add(tDatCred);
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : DATOS DEL CREDITO";
                    return;
                }

                try
                {

                    //***********************DATOS DEL SOLICITANTE**************************

                    PdfPCell celd1bb = new PdfPCell(new Phrase("DATOS DEL SOLICITANTE", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 2;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDatPer.AddCell(celd1bb);

                    PdfPCell celd23 = new PdfPCell(new Phrase("Cta. No.", letravalor));
                    celd23.BorderColor = BaseColor.BLACK;
                    celd23.Border = Rectangle.BOX;
                    celd23.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd23.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd23.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd23.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd23);

                    PdfPCell celd24 = new PdfPCell(new Phrase(dtDatosCredito.Tables[0].Rows[0]["CUENTA_CREDITO"].ToString().Length == 0 ? "0" : dtDatosCredito.Tables[0].Rows[0]["CUENTA_CREDITO"].ToString(), letravalor));
                    celd24.BorderColor = BaseColor.BLACK;
                    celd24.Border = Rectangle.BOX;
                    celd24.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd24.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd24.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd24);

                    PdfPCell celd25 = new PdfPCell(new Phrase("Nombre", letravalor));
                    celd25.BorderColor = BaseColor.BLACK;
                    celd25.Border = Rectangle.BOX;
                    celd25.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd25.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd25.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd25);

                    PdfPCell celdNom = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letravalor));
                    celdNom.BorderColor = BaseColor.BLACK;
                    celdNom.Border = Rectangle.BOX;
                    celdNom.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdNom.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdNom.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdNom.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celdNom);

                    PdfPCell celd26 = new PdfPCell(new Phrase("Tipo de documento", letravalor));
                    celd26.BorderColor = BaseColor.BLACK;
                    celd26.Border = Rectangle.BOX;
                    celd26.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd26.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd26.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd26);

                    PdfPCell celd27 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["DOC_IDENDIFICA"].ToString(), letravalor));
                    celd27.BorderColor = BaseColor.BLACK;
                    celd27.Border = Rectangle.BOX;
                    celd27.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd27.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd27.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd27);

                    PdfPCell celd28 = new PdfPCell(new Phrase("No. Documento", letravalor));
                    celd28.BorderColor = BaseColor.BLACK;
                    celd28.Border = Rectangle.BOX;
                    celd28.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd28.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd28.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd28);

                    PdfPCell celd29 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                    celd29.BorderColor = BaseColor.BLACK;
                    celd29.Border = Rectangle.BOX;
                    celd29.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd29.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd29.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd29);

                    if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "1")
                    {
                        PdfPCell celd30 = new PdfPCell(new Phrase("Fecha de Nacimiento", letravalor));
                        celd30.BorderColor = BaseColor.BLACK;
                        celd30.Border = Rectangle.BOX;
                        celd30.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd30.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd30.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatPer.AddCell(celd30);


                        PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToString("dd") + " de " + Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToString("yyyy"), letravalor));
                        celd31.BorderColor = BaseColor.BLACK;
                        celd31.Border = Rectangle.BOX;
                        celd31.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd31.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd31.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatPer.AddCell(celd31);
                    }
                    else
                    {
                        PdfPCell celd30 = new PdfPCell(new Phrase("Fecha de Constitución", letravalor));
                        celd30.BorderColor = BaseColor.BLACK;
                        celd30.Border = Rectangle.BOX;
                        celd30.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd30.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd30.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatPer.AddCell(celd30);


                        PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["FECHA_CONSTITUCION"].ToString()).ToString("dd") + " de " + Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["FECHA_CONSTITUCION"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["FECHA_CONSTITUCION"].ToString()).ToString("yyyy"), letravalor));
                        celd31.BorderColor = BaseColor.BLACK;
                        celd31.Border = Rectangle.BOX;
                        celd31.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd31.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd31.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatPer.AddCell(celd31);
                    }

                    PdfPCell celd32 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
                    celd32.BorderColor = BaseColor.BLACK;
                    celd32.Border = Rectangle.BOX;
                    celd32.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd32.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd32.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd32.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd32);

                    PdfPCell celd33 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NACIONALIDAD_SOCIO"].ToString(), letravalor));
                    celd33.BorderColor = BaseColor.BLACK;
                    celd33.Border = Rectangle.BOX;
                    celd33.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd33.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd33.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd33);

                    PdfPCell celd34 = new PdfPCell(new Phrase("Género", letravalor));
                    celd34.BorderColor = BaseColor.BLACK;
                    celd34.Border = Rectangle.BOX;
                    celd34.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd34.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd34.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd34);

                    PdfPCell celd35 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_SEXO"].ToString(), letravalor));
                    celd35.BorderColor = BaseColor.BLACK;
                    celd35.Border = Rectangle.BOX;
                    celd35.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd35.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd35.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd35);

                    PdfPCell celd36 = new PdfPCell(new Phrase("Estado Civil", letravalor));
                    celd36.BorderColor = BaseColor.BLACK;
                    celd36.Border = Rectangle.BOX;
                    celd36.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd36.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd36.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd36);

                    PdfPCell celd37 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["ESTADO_CIVIL"].ToString(), letravalor));
                    celd37.BorderColor = BaseColor.BLACK;
                    celd37.Border = Rectangle.BOX;
                    celd37.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd37.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd37.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd37);

                    PdfPCell celd38 = new PdfPCell(new Phrase("Cargas Familiares", letravalor));
                    celd38.BorderColor = BaseColor.BLACK;
                    celd38.Border = Rectangle.BOX;
                    celd38.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd38.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd38.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd38);

                    PdfPCell celd39 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_CARGAS_FAMI"].ToString(), letravalor));
                    celd39.BorderColor = BaseColor.BLACK;
                    celd39.Border = Rectangle.BOX;
                    celd39.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd39.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd39.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd39);

                    PdfPCell celd40 = new PdfPCell(new Phrase("Profesión", letravalor));
                    celd40.BorderColor = BaseColor.BLACK;
                    celd40.Border = Rectangle.BOX;
                    celd40.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd40.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd40.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd40);

                    PdfPCell celd41 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRE_PROFESION"].ToString(), letravalor));
                    celd41.BorderColor = BaseColor.BLACK;
                    celd41.Border = Rectangle.BOX;
                    celd41.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd41.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd41.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd41);

                    PdfPCell celd42 = new PdfPCell(new Phrase("Relación de afinidad o consanguinidad", letravalor));
                    celd42.BorderColor = BaseColor.BLACK;
                    celd42.Border = Rectangle.BOX;
                    celd42.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd42.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd42.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd42);

                    PdfPCell celd43 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["SOCIO_SI_NO_RED_RELA"].ToString(), letravalor));
                    celd43.BorderColor = BaseColor.BLACK;
                    celd43.Border = Rectangle.BOX;
                    celd43.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd43.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd43.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd43.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd43);

                    /*PdfPCell celd44 = new PdfPCell(new Phrase("Nombre del vinculante", letravalor));
                    celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd44.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatPer.AddCell(celd44);

                    PdfPCell celd45 = new PdfPCell(new Phrase("", letravalor));
                    celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd45.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatPer.AddCell(celd45);

                    PdfPCell celd46 = new PdfPCell(new Phrase("Relación con el vinculante", letravalor));
                    celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd46.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatPer.AddCell(celd46);

                    PdfPCell celd47 = new PdfPCell(new Phrase("", letravalor));
                    celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd47.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatPer.AddCell(celd47);*/

                    PdfPCell celd48 = new PdfPCell(new Phrase("Teléfono", letravalor));
                    celd48.BorderColor = BaseColor.BLACK;
                    celd48.Border = Rectangle.BOX;
                    celd48.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd48.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd48.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd48);

                    PdfPCell celd49 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_TELEF_DIR"].ToString(), letravalor));
                    celd49.BorderColor = BaseColor.BLACK;
                    celd49.Border = Rectangle.BOX;
                    celd49.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd49.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd49.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd49.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd49);

                    PdfPCell celd50 = new PdfPCell(new Phrase("Celular", letravalor));
                    celd50.BorderColor = BaseColor.BLACK;
                    celd50.Border = Rectangle.BOX;
                    celd50.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd50.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd50.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd50);

                    PdfPCell celd51 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NUMERO_CELULAR_SOCIO"].ToString(), letravalor));
                    celd51.BorderColor = BaseColor.BLACK;
                    celd51.Border = Rectangle.BOX;
                    celd51.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd51.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celd51.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd51.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd51);

                    PdfPCell celd52 = new PdfPCell(new Phrase("Correo Electrónico", letravalor));
                    celd52.BorderColor = BaseColor.BLACK;
                    celd52.Border = Rectangle.BOX;
                    celd52.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd52.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celd52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd52);

                    PdfPCell celd53 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                    celd53.BorderColor = BaseColor.BLACK;
                    celd53.Border = Rectangle.BOX;
                    celd53.DisableBorderSide(Rectangle.TOP_BORDER);
                    celd53.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celd53.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatPer.AddCell(celd53);

                    //***********************FIN DATOS DEL SOLICITANTE**************************

                    Doc.Add(tDatPer);

                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : DATOS DEL SOLICITANTE";
                    return;
                }


                try
                {                

                    PdfPTable tDatDD = new PdfPTable(2);
                    tDatDD.WidthPercentage = 100;
                    tDatDD.TotalWidth = page.Width - 144.0f;
                    tDatDD.LockedWidth = true;
                    tDatDD.HorizontalAlignment = 0;
                    float[] widthstDD = new float[] { .1f, .1f, };
                    tDatDD.SetWidths(widthstDD);
                    tDatDD.SpacingBefore = 10f;

                    PdfPCell celd1bb = new PdfPCell(new Phrase("DIRECCIÓN DEL SOLICITANTE", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 2;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDatDD.AddCell(celd1bb);

                    PdfPCell celdDD7 = new PdfPCell(new Phrase("Barrio", letravalor));
                    celdDD7.BorderColor = BaseColor.BLACK;
                    celdDD7.Border = Rectangle.BOX;
                    celdDD7.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD7.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD7.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD7);

                    PdfPCell celdDD8 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_BARRIO_DIR"].ToString(), letravalor));
                    celdDD8.BorderColor = BaseColor.BLACK;
                    celdDD8.Border = Rectangle.BOX;
                    celdDD8.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD8.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD8.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD8);


                    PdfPCell celdDD11 = new PdfPCell(new Phrase("Calle Principal", letravalor));
                    celdDD11.BorderColor = BaseColor.BLACK;
                    celdDD11.Border = Rectangle.BOX;
                    celdDD11.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD11.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD11.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD11);

                    PdfPCell celdDD12 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_CALLE_PRIN"].ToString(), letravalor));
                    celdDD12.BorderColor = BaseColor.BLACK;
                    celdDD12.Border = Rectangle.BOX;
                    celdDD12.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD12.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD12.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD12);

                    PdfPCell celdDD13 = new PdfPCell(new Phrase("Número", letravalor));
                    celdDD13.BorderColor = BaseColor.BLACK;
                    celdDD13.Border = Rectangle.BOX;
                    celdDD13.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD13.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD13.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD13);

                    PdfPCell celdDD14 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_NUMEROCASA"].ToString(), letravalor));
                    celdDD14.BorderColor = BaseColor.BLACK;
                    celdDD14.Border = Rectangle.BOX;
                    celdDD14.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD14.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD14.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD14);

                    PdfPCell celdDD15 = new PdfPCell(new Phrase("Intersección", letravalor));
                    celdDD15.BorderColor = BaseColor.BLACK;
                    celdDD15.Border = Rectangle.BOX;
                    celdDD15.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD15.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD15.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD15);

                    PdfPCell celdDD16 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_CALLE_SECU"].ToString(), letravalor));
                    celdDD16.BorderColor = BaseColor.BLACK;
                    celdDD16.Border = Rectangle.BOX;
                    celdDD16.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD16.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD16.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD16);

                    PdfPCell celdDD17 = new PdfPCell(new Phrase("Zona", letravalor));
                    celdDD17.BorderColor = BaseColor.BLACK;
                    celdDD17.Border = Rectangle.BOX;
                    celdDD17.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD17.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD17.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD17.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD17);
                    string zona = null;
                    if (dtDatos.Tables[0].Rows[0]["TIPO_SECTOR_DIR"].ToString().Length != 0)
                    {
                        if (dtDatos.Tables[0].Rows[0]["TIPO_SECTOR_DIR"].ToString() == "U")
                        {
                            zona = "Urbana";
                        }
                        else
                        {
                            if (dtDatos.Tables[0].Rows[0]["TIPO_SECTOR_DIR"].ToString() == "R")
                            {
                                zona = "Rural";
                            }
                            else
                            {
                                zona = "Marginal";
                            }
                        }
                    }
                    PdfPCell celdDD18 = new PdfPCell(new Phrase(zona, letravalor));
                    celdDD18.BorderColor = BaseColor.BLACK;
                    celdDD18.Border = Rectangle.BOX;
                    celdDD18.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD18.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD18.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD18);

                    PdfPCell celdDD25 = new PdfPCell(new Phrase("Punto Georeferencial", letravalor));
                    celdDD25.BorderColor = BaseColor.BLACK;
                    celdDD25.Border = Rectangle.BOX;
                    celdDD25.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD25.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD25.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD25);

                    var Lat = dtDatos.Tables[0].Rows[0]["MCLI_LAT_DIR"].ToString();
                    var Longi = dtDatos.Tables[0].Rows[0]["MCLI_LONG_DIR"].ToString();

                    if (Lat == "") { Lat = "0"; }
                    if (Longi == "") { Longi = "0"; }

                    PdfPCell celdDD26 = new PdfPCell(new Phrase("Latitud: " + Lat + " , Longitud:  " + Longi, letravalor));
                    celdDD26.BorderColor = BaseColor.BLACK;
                    celdDD26.Border = Rectangle.BOX;
                    celdDD26.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD26.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD26.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD26);


                    PdfPCell celdDD29 = new PdfPCell(new Phrase("Tipo de Vivienda", letravalor));
                    celdDD29.BorderColor = BaseColor.BLACK;
                    celdDD29.Border = Rectangle.BOX;
                    celdDD29.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD29.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD29.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD29);

                    PdfPCell celdDD30 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRE_RESID_DIR"].ToString(), letravalor));
                    celdDD30.BorderColor = BaseColor.BLACK;
                    celdDD30.Border = Rectangle.BOX;
                    celdDD30.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD30.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD30.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD30);

                    PdfPCell celdDD33 = new PdfPCell(new Phrase("Tiempo de Residencia", letravalor));
                    celdDD33.BorderColor = BaseColor.BLACK;
                    celdDD33.Border = Rectangle.BOX;
                    celdDD33.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD33.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD33.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD33);

                    PdfPCell celdDD34 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["TIEMPO_RESID_DIR"].ToString() + " " + dtDatos.Tables[0].Rows[0]["NOMTIPO_TIEMPO_DIR"].ToString().Replace("?", "ñ"), letravalor));
                    celdDD34.BorderColor = BaseColor.BLACK;
                    celdDD34.Border = Rectangle.BOX;
                    celdDD34.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD34.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdDD34.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD34);

                    PdfPCell celdDD35 = new PdfPCell(new Phrase("Cód. Planilla Serv. Básico", letravalor));
                    celdDD35.BorderColor = BaseColor.BLACK;
                    celdDD35.Border = Rectangle.BOX;
                    celdDD35.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD35.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdDD35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD35);

                    PdfPCell celdDD36 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NUM_SERVICIO_BASICO"].ToString() + " " + dtDatos.Tables[0].Rows[0]["DESC_SERVICIO_BASICO"].ToString(), letravalor));
                    celdDD36.BorderColor = BaseColor.BLACK;
                    celdDD36.Border = Rectangle.BOX;
                    celdDD36.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdDD36.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdDD36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatDD.AddCell(celdDD36);

                    Doc.Add(tDatDD);

                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception: DIRECCION DEL SOLICITANTE";
                    return;
                }

                //Doc.NewPage();
                try
                {
                    if (dtDatosVinculados.Tables[0].Rows.Count != 0)
                    {

                        PdfPTable tDatSV = new PdfPTable(2);
                        tDatSV.WidthPercentage = 100;
                        tDatSV.TotalWidth = page.Width - 144.0f;
                        tDatSV.LockedWidth = true;
                        tDatSV.HorizontalAlignment = 0;
                        float[] widthstSV = new float[] { .1f, .1f, };
                        tDatSV.SetWidths(widthstSV);
                        tDatSV.SpacingBefore = 10f;

                        PdfPTable tDatSVTitulo = new PdfPTable(2);
                        tDatSVTitulo.WidthPercentage = 100;
                        tDatSVTitulo.TotalWidth = page.Width - 90;
                        tDatSVTitulo.LockedWidth = true;
                        tDatSVTitulo.HorizontalAlignment = 0;
                        float[] widthstSVT = new float[] { .1f, .1f, };
                        tDatSVTitulo.SetWidths(widthstSVT);
                        tDatSVTitulo.SpacingBefore = 10f;


                        PdfPCell celd1bb = new PdfPCell(new Phrase("SOCIOS VINCULADOS", letraTituloBlanco));
                        celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd1bb.Colspan = 2;
                        celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                        celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatSVTitulo.AddCell(celd1bb);

                        PdfPCell celdSVT1 = new PdfPCell(new Phrase("Nombre del vinculante", letravalor));
                        celdSVT1.BorderColor = BaseColor.BLACK;
                        celdSVT1.Border = Rectangle.BOX;
                        celdSVT1.DisableBorderSide(Rectangle.TOP_BORDER);
                        celdSVT1.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celdSVT1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatSVTitulo.AddCell(celdSVT1);

                        PdfPCell celdSVT2 = new PdfPCell(new Phrase("Relación con el vinculante", letravalor));
                        celdSVT2.BorderColor = BaseColor.BLACK;
                        celdSVT2.Border = Rectangle.BOX;
                        celdSVT2.DisableBorderSide(Rectangle.TOP_BORDER);
                        celdSVT2.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celdSVT2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatSVTitulo.AddCell(celdSVT2);

                        Doc.Add(tDatSVTitulo);

                        for (int i = 0; i < dtDatosVinculados.Tables[0].Rows.Count; i++)
                        {
                            PdfPCell celdSV1 = new PdfPCell(new Phrase(dtDatosVinculados.Tables[0].Rows[i]["NOMBRE_SOCIO_VINCULA"].ToString(), letravalor));
                            celdSV1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdSV1.BorderColor = BaseColor.WHITE;
                            celdSV1.Border = Rectangle.BOX;
                            celdSV1.DisableBorderSide(Rectangle.TOP_BORDER);
                            celdSV1.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celdSV1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatSV.AddCell(celdSV1);

                            PdfPCell celdSV2 = new PdfPCell(new Phrase(dtDatosVinculados.Tables[0].Rows[i]["NOMBRE_PARENTESCO"].ToString(), letravalor));
                            celdSV2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdSV2.BorderColor = BaseColor.WHITE;
                            celdSV2.Border = Rectangle.BOX;
                            celdSV2.DisableBorderSide(Rectangle.TOP_BORDER);
                            celdSV2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celdSV2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatSV.AddCell(celdSV2);
                        }
                        Doc.Add(tDatSV);
                    }
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : SOCIOS VINCULADOS";
                    return;
                }


                if (dtDatos.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString() == "1" || dtDatos.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString() == "5")
                {

                    try
                    {
                        //***********************DATOS DEL CONYUGE**************************

                        PdfPCell celd1bb = new PdfPCell(new Phrase("DATOS DE CONYUGE", letraTituloBlanco));
                        celd1bb.BorderColor = BaseColor.BLACK;
                        celd1bb.Colspan = 2;
                        celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                        celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatCony.AddCell(celd1bb);

                        PdfPCell celd54 = new PdfPCell(new Phrase("Nombre", letravalor));
                        celd54.BorderColor = BaseColor.BLACK;
                        celd54.Border = Rectangle.BOX;
                        celd54.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd54.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd54.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd54);

                        PdfPCell celd55 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["APELLIDOS_CONY"].ToString() + "  " + dtDatos.Tables[0].Rows[0]["NOMBRE_CONY"].ToString(), letravalor));
                        celd55.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd55.BorderColor = BaseColor.BLACK;
                        celd55.Border = Rectangle.BOX;
                        celd55.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd55.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd55.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd55);

                        PdfPCell celd56 = new PdfPCell(new Phrase("Tipo de documento", letravalor));
                        celd56.BorderColor = BaseColor.BLACK;
                        celd56.Border = Rectangle.BOX;
                        celd56.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd56.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd56.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd56);

                        PdfPCell celd57 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRE_IDENTIFICA_CONY"].ToString(), letravalor));
                        celd57.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd57.BorderColor = BaseColor.BLACK;
                        celd57.Border = Rectangle.BOX;
                        celd57.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd57.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd57.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd57.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd57);

                        PdfPCell celd58 = new PdfPCell(new Phrase("No. Documento", letravalor));
                        celd58.BorderColor = BaseColor.BLACK;
                        celd58.Border = Rectangle.BOX;
                        celd58.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd58.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd58.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd58);

                        PdfPCell celd59 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NUM_IDENTIFICA_CONY"].ToString(), letravalor));
                        celd59.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd59.BorderColor = BaseColor.BLACK;
                        celd59.Border = Rectangle.BOX;
                        celd59.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd59.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd59.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd59.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd59);

                        PdfPCell celd60 = new PdfPCell(new Phrase("Fecha de Nacimiento", letravalor));
                        celd60.BorderColor = BaseColor.BLACK;
                        celd60.Border = Rectangle.BOX;
                        celd60.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd60.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd60.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd60);

                        if (dtDatos.Tables[0].Rows[0]["FEC_NACI_CONY"].ToString().Length != 0)
                        {
                            PdfPCell celd61 = new PdfPCell(new Phrase(Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["FEC_NACI_CONY"].ToString()).ToString("dd") + " de " + Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["FEC_NACI_CONY"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtDatos.Tables[0].Rows[0]["FEC_NACI_CONY"].ToString()).ToString("yyyy"), letravalor));
                            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd61.BorderColor = BaseColor.BLACK;
                            celd61.Border = Rectangle.BOX;
                            celd61.DisableBorderSide(Rectangle.TOP_BORDER);
                            celd61.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celd61.DisableBorderSide(Rectangle.LEFT_BORDER);
                            celd61.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatCony.AddCell(celd61);
                        }
                        else
                        {
                            PdfPCell celd61 = new PdfPCell(new Phrase("", letravalor));
                            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd61.BorderColor = BaseColor.BLACK;
                            celd61.Border = Rectangle.BOX;
                            celd61.DisableBorderSide(Rectangle.TOP_BORDER);
                            celd61.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celd61.DisableBorderSide(Rectangle.LEFT_BORDER);
                            celd61.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatCony.AddCell(celd61);
                        }

                        PdfPCell celd62 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
                        celd62.BorderColor = BaseColor.BLACK;
                        celd62.Border = Rectangle.BOX;
                        celd62.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd62.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd62.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd62);

                        PdfPCell celd63 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NACIONALIDAD_CONY"].ToString(), letravalor));
                        celd63.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd63.BorderColor = BaseColor.BLACK;
                        celd63.Border = Rectangle.BOX;
                        celd63.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd63.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd63.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd63.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd63);

                        PdfPCell celd64 = new PdfPCell(new Phrase("Género", letravalor));
                        celd64.BorderColor = BaseColor.BLACK;
                        celd64.Border = Rectangle.BOX;
                        celd64.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd64.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd64.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd64);

                        PdfPCell celd65 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["GENERO_CONY"].ToString(), letravalor));
                        celd65.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd65.BorderColor = BaseColor.BLACK;
                        celd65.Border = Rectangle.BOX;
                        celd65.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd65.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd65.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd65.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd65);

                        PdfPCell celd67 = new PdfPCell(new Phrase("Profesión", letravalor));
                        celd67.BorderColor = BaseColor.BLACK;
                        celd67.Border = Rectangle.BOX;
                        celd67.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd67.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd67.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd67.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd67);

                        PdfPCell celd68 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRE_PROFESION_CONY"].ToString(), letravalor));
                        celd68.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd68.BorderColor = BaseColor.BLACK;
                        celd68.Border = Rectangle.BOX;
                        celd68.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd68.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd68.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd68);

                        PdfPCell celd69 = new PdfPCell(new Phrase("Telefono", letravalor));
                        celd69.BorderColor = BaseColor.BLACK;
                        celd69.Border = Rectangle.BOX;
                        celd69.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd69.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd69.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd69);

                        PdfPCell celd70 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_TELEF_DIR_CONY"].ToString(), letravalor));
                        celd70.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd70.BorderColor = BaseColor.BLACK;
                        celd70.Border = Rectangle.BOX;
                        celd70.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd70.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatCony.AddCell(celd70);

                        //***********************FIN DATOS DEL CONYUGE**************************
                        Doc.Add(tDatCony);
                    }
                    catch (Exception ex)
                    {
                        sRespuesta.CodigoError = "3";
                        sRespuesta.DescripcionError = ex + "";
                        sRespuesta.TipoError = "Exception : DATOS DEL CONYUGUE";
                        return;
                    }
                }
                //Doc.NewPage();

                try
                {
                    if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "1")
                    {
                        //***********************ACTIVIDAD ECONOMICA DEL DEUDOR PERSONA NATURAL**************************

                        PdfPCell celd1bb = new PdfPCell(new Phrase("ACTIVIDAD ECONÓMICA DEL DEUDOR", letraTituloBlanco));
                        celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd1bb.Colspan = 2;
                        celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                        celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDatActEco.AddCell(celd1bb);

                        PdfPCell celd73 = new PdfPCell(new Phrase("Empleado", letravalor));
                        celd73.BorderColor = BaseColor.BLACK;
                        celd73.Border = Rectangle.BOX;
                        celd73.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd73.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd73.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd73.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd73);

                        PdfPCell celd74 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRE_SECTOR_TRAB"].ToString(), letravalor));
                        celd74.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd74.BorderColor = BaseColor.BLACK;
                        celd74.Border = Rectangle.BOX;
                        celd74.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd74.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd74.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd74.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd74);

                        PdfPCell celd75 = new PdfPCell(new Phrase("Nombre de la Empresa", letravalor));
                        celd75.BorderColor = BaseColor.BLACK;
                        celd75.Border = Rectangle.BOX;
                        celd75.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd75.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd75.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd75);

                        PdfPCell celd76 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["RAZON_SOCIAL_TRAB"].ToString(), letravalor));
                        celd76.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd76.BorderColor = BaseColor.BLACK;
                        celd76.Border = Rectangle.BOX;
                        celd76.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd76.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd76.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd76);

                        PdfPCell celd79 = new PdfPCell(new Phrase("Cargo", letravalor));
                        celd79.BorderColor = BaseColor.BLACK;
                        celd79.Border = Rectangle.BOX;
                        celd79.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd79.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd79.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd79.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd79);

                        PdfPCell celd80 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["CARGO_TRAB"].ToString(), letravalor));
                        celd80.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd80.BorderColor = BaseColor.BLACK;
                        celd80.Border = Rectangle.BOX;
                        celd80.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd80.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd80.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd80);

                        PdfPCell celd81 = new PdfPCell(new Phrase("Tiempo de Trabajo", letravalor));
                        celd81.BorderColor = BaseColor.BLACK;
                        celd81.Border = Rectangle.BOX;
                        celd81.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd81.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd81.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd81.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd81);

                        PdfPCell celd82 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["TIEMPO_ACT_PRINCIPAL_TRAB"].ToString() + " " + dtDatos.Tables[0].Rows[0]["NOMTIPO_TIEMPO_TRAB"].ToString().Replace("?", "ñ"), letravalor));
                        celd82.BorderColor = BaseColor.BLACK;
                        celd82.Border = Rectangle.BOX;
                        celd82.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd82.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd82.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd82.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd82);

                        PdfPCell celd83 = new PdfPCell(new Phrase("Dirección de Empresa/Negocio", letravalor));
                        celd83.BorderColor = BaseColor.BLACK;
                        celd83.Border = Rectangle.BOX;
                        celd83.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd83.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd83.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd83.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd83);

                        PdfPCell celd84 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["DIRECCION_TRAB"].ToString(), letravalor));
                        celd84.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd84.BorderColor = BaseColor.BLACK;
                        celd84.Border = Rectangle.BOX;
                        celd84.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd84.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd84.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd84.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd84);

                        PdfPCell celd89 = new PdfPCell(new Phrase("Teléfono", letravalor));
                        celd89.BorderColor = BaseColor.BLACK;
                        celd89.Border = Rectangle.BOX;
                        celd89.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd89.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd89.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd89);

                        PdfPCell celd90 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["TELEFONO_TRAB"].ToString(), letravalor));
                        celd90.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd90.BorderColor = BaseColor.BLACK;
                        celd90.Border = Rectangle.BOX;
                        celd90.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd90.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd90.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEco.AddCell(celd90);

                        Doc.Add(tDatActEco);
                        
                    }

                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : ACTIVIDAD ECONOMICA DEL DEUDOR PERSONA NATURAL";
                    return;
                }
                //***********************FIN ACTIVIDAD ECONOMICA DEL DEUDOR PERSONA NATURAL**************************


                //***********************ACTIVIDAD ECONOMICA DEL DEUDOR PERSONA JURIDICA**************************

                try
                {
                    if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                    {
                        PdfPCell celd93 = new PdfPCell(new Phrase("Empleado", letravalor));
                        celd93.BorderColor = BaseColor.BLACK;
                        celd93.Border = Rectangle.BOX;
                        celd93.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd93.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd93.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd93.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd93);

                        PdfPCell celd94 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRE_SECTOR_TRAB"].ToString(), letravalor));
                        celd94.BorderColor = BaseColor.BLACK;
                        celd94.Border = Rectangle.BOX;
                        celd94.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd94.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd94.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd94.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd94);

                        PdfPCell celd95 = new PdfPCell(new Phrase("RUC", letravalor));
                        celd95.BorderColor = BaseColor.BLACK;
                        celd95.Border = Rectangle.BOX;
                        celd95.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd95.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd95.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd95.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd95);

                        PdfPCell celd96 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                        celd96.BorderColor = BaseColor.BLACK;
                        celd96.Border = Rectangle.BOX;
                        celd96.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd96.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd96.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd96.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd96);

                        PdfPCell celd97 = new PdfPCell(new Phrase("Nombre de la Empresa", letravalor));
                        celd97.BorderColor = BaseColor.BLACK;
                        celd97.Border = Rectangle.BOX;
                        celd97.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd97.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd97.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd97.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd97);

                        PdfPCell celd98 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["RAZON_SOCIAL_TRAB"].ToString(), letravalor));
                        celd98.BorderColor = BaseColor.BLACK;
                        celd98.Border = Rectangle.BOX;
                        celd98.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd98.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd98.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd98.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd98);

                        PdfPCell celd101 = new PdfPCell(new Phrase("Cargo", letravalor));
                        celd101.BorderColor = BaseColor.BLACK;
                        celd101.Border = Rectangle.BOX;
                        celd101.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd101.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd101.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd101.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd101);

                        PdfPCell celd102 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["CARGO_TRAB"].ToString(), letravalor));
                        celd102.BorderColor = BaseColor.BLACK;
                        celd102.Border = Rectangle.BOX;
                        celd102.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd102.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd102.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd102.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd102);

                        PdfPCell celd103 = new PdfPCell(new Phrase("Tiempo de Trabajo", letravalor));
                        celd103.BorderColor = BaseColor.BLACK;
                        celd103.Border = Rectangle.BOX;
                        celd103.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd103.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd103.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd103.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd103);

                        PdfPCell celd104 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["TIEMPO_ACT_PRINCIPAL_TRAB"].ToString() + " " + dtDatos.Tables[0].Rows[0]["NOMTIPO_TIEMPO_TRAB"].ToString(), letravalor));
                        celd104.BorderColor = BaseColor.BLACK;
                        celd104.Border = Rectangle.BOX;
                        celd104.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd104.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd104.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd104.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd102);
                        tDatActEcoPJ.AddCell(celd104);

                        PdfPCell celd105 = new PdfPCell(new Phrase("Dirección de Empresa/Negocio", letravalor));
                        celd105.BorderColor = BaseColor.BLACK;
                        celd105.Border = Rectangle.BOX;
                        celd105.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd105.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd105.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd105);

                        PdfPCell celd106 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["DIRECCION_TRAB"].ToString(), letravalor));
                        celd106.BorderColor = BaseColor.BLACK;
                        celd106.Border = Rectangle.BOX;
                        celd106.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd106.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd106.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd106.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd102);
                        tDatActEcoPJ.AddCell(celd106);

                        PdfPCell celd111 = new PdfPCell(new Phrase("Teléfono", letravalor));
                        celd111.BorderColor = BaseColor.BLACK;
                        celd111.Border = Rectangle.BOX;
                        celd111.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd111.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd111);

                        PdfPCell celd112 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["TELEFONO_TRAB"].ToString(), letravalor));
                        celd112.BorderColor = BaseColor.BLACK;
                        celd112.Border = Rectangle.BOX;
                        celd112.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd112.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd112.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoPJ.AddCell(celd102);
                        tDatActEcoPJ.AddCell(celd112);

                        //***********************FIN ACTIVIDAD ECONOMICA DEL DEUDOR PERSONA JURIDICA**************************

                        Doc.Add(tDatActEcoPJ);
                    }
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : ACTIVIDAD ECONOMICA DEL DEUDOR PERSONA JURIDICA";
                    return;
                }

                if (dtDatos.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString() == "1" || dtDatos.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString() == "5")
                {
                    Chunk c10 = new Chunk
                    ("------------------------------------------------------------------------------------------------------------------------------------------------------" + "\n"
                    , FontFactory.GetFont("Verdana", 9, Font.BOLD));
                    Paragraph p10 = new Paragraph();
                    p10.Alignment = Element.ALIGN_LEFT;
                    p10.Add(c10);
                    Doc.Add(p10);

                   /* Chunk c10 = new Chunk
                   ("ACTIVIDAD ECONÓMICA DEL CÓNYUGE"
                   , FontFactory.GetFont("Verdana", 9, Font.BOLD));
                    Paragraph p10 = new Paragraph();
                    p10.Alignment = Element.ALIGN_LEFT;
                    p10.Add(c10);
                    Doc.Add(p10);*/

                    PdfPCell celd2bb = new PdfPCell(new Phrase("ACTIVIDAD ECONÓMICA DEL CÓNYUGE", letraTituloBlanco));
                    celd2bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2bb.Colspan = 2;
                    celd2bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd2bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDatActEcoCony.AddCell(celd2bb);


                    try
                    {
                        //***********************ACTIVIDAD ECONOMICA DEL CONYUGE**************************

                        PdfPCell celd115 = new PdfPCell(new Phrase("Empleado", letravalor));
                        celd115.BorderColor = BaseColor.BLACK;
                        celd115.Border = Rectangle.BOX;
                        celd115.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd115.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd115.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd115.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd115);

                        PdfPCell celd116 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMBRE_OCUPACION_CONY"].ToString(), letravalor));
                        celd116.BorderColor = BaseColor.BLACK;
                        celd116.Border = Rectangle.BOX;
                        celd116.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd116.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd116.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd116.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd116);

                        PdfPCell celd117 = new PdfPCell(new Phrase("Nombre de la Empresa", letravalor));
                        celd117.BorderColor = BaseColor.BLACK;
                        celd117.Border = Rectangle.BOX;
                        celd117.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd117.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd117.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd117.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd117);

                        PdfPCell celd118 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["LUGAR_TRAB_CONY"].ToString(), letravalor));
                        celd118.BorderColor = BaseColor.BLACK;
                        celd118.Border = Rectangle.BOX;
                        celd118.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd118.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd118.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd118.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd118);

                        PdfPCell celd121 = new PdfPCell(new Phrase("Cargo", letravalor));
                        celd121.BorderColor = BaseColor.BLACK;
                        celd121.Border = Rectangle.BOX;
                        celd121.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd121.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd121.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd121.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd121);

                        PdfPCell celd122 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["NOMB_DET_ACTIV_ECO_CONY"].ToString(), letravalor));
                        celd122.BorderColor = BaseColor.BLACK;
                        celd122.Border = Rectangle.BOX;
                        celd122.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd122.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd122.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd122.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd122);

                        PdfPCell celd123 = new PdfPCell(new Phrase("Tiempo de Trabajo", letravalor));
                        celd123.BorderColor = BaseColor.BLACK;
                        celd123.Border = Rectangle.BOX;
                        celd123.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd123.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd123.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd123.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd123);

                        PdfPCell celd124 = new PdfPCell(new Phrase("", letravalor));
                        celd124.BorderColor = BaseColor.BLACK;
                        celd124.Border = Rectangle.BOX;
                        celd124.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd124.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd124.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celd124.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd124);

                        PdfPCell celd125 = new PdfPCell(new Phrase("Dirección de Empresa/Negocio", letravalor));
                        celd125.BorderColor = BaseColor.BLACK;
                        celd125.Border = Rectangle.BOX;
                        celd125.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd125.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celd125.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd125);

                        PdfPCell celd126 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["LUGAR_TRAB_CONY"].ToString(), letravalor));
                        celd126.BorderColor = BaseColor.BLACK;
                        celd126.Border = Rectangle.BOX;
                        celd126.DisableBorderSide(Rectangle.TOP_BORDER);
                        celd126.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celd126.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatActEcoCony.AddCell(celd126);

                        //***********************FIN ACTIVIDAD ECONOMICA DEL CONYUGE **************************
                        Doc.Add(tDatActEcoCony);
                    }
                    catch (Exception ex)
                    {
                        sRespuesta.CodigoError = "3";
                        sRespuesta.DescripcionError = ex + "";
                        sRespuesta.TipoError = "Exception : ACTIVIDAD ECONOMICA DEL CONYUGE";
                        return;
                    }
                }


                #region INFORMACION FINANCIERA SOCIO

                try
                {
                    //*****************ACTIVOS PASIVOS**********************

                    Chunk cg = new Chunk
                     ("\n", FontFactory.GetFont("Verdana", 12, Font.BOLD));
                    Paragraph pg = new Paragraph();
                    pg.Alignment = Element.ALIGN_CENTER;
                    pg.Add(cg);                   
                    Doc.Add(pg);


                  

                    PdfPTable tfinfACT = new PdfPTable(2);
                    tfinfACT.WidthPercentage = 100;
                    tfinfACT.TotalWidth = page.Width - 144.0f;
                    tfinfACT.HorizontalAlignment = 0;
                    float[] widthstfinfACT = new float[] { .1f, .1f };
                    tfinfACT.SetWidths(widthstfinfACT);


                    PdfPCell celd1bb = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 2;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tfinfACT.AddCell(celd1bb);

                    PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTituloBlanco));
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.BorderColor = iTextSharp.text.BaseColor.BLACK;
                   cell.BackgroundColor = new BaseColor(36, 113, 163);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letraTituloBlanco));
                    cell1.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                   cell1.BackgroundColor = new BaseColor(36, 113, 163);
                    cell1.HorizontalAlignment = Element.ALIGN_CENTER;

                    tfinfACT.AddCell(cell);
                    tfinfACT.AddCell(cell1);

                    //Doc.Add(tfinfACT);

                    PdfPTable tfinf = new PdfPTable(2);
                    tfinf.WidthPercentage = 20;
                    //tfinf.TotalWidth = page.Width - 370;
                    //tfinf.LockedWidth = true;
                    tfinf.HorizontalAlignment = 0;
                    float[] widths = new float[] { .2f, .1f };
                    tfinf.SetWidths(widths);
                    //tfinf.SpacingBefore = 20f;
                    //tfinf.SpacingAfter = 30f;

                    PdfPTable tfinf1 = new PdfPTable(2);
                    tfinf1.WidthPercentage = 20;
                    tfinf1.HorizontalAlignment = 1;
                    float[] widths1 = new float[] { .2f, .1f };
                    tfinf1.SetWidths(widths1);

                    PdfPTable tfinf8 = new PdfPTable(2);
                    tfinf8.WidthPercentage = 100;
                    tfinf8.TotalWidth = page.Width - 144.0f;
                    tfinf8.HorizontalAlignment = 0;
                    float[] widthstfinf8 = new float[] { .1f, .1f };
                    tfinf8.SetWidths(widthstfinf8);

                    PdfPTable tfinf4 = new PdfPTable(2);
                    tfinf4.WidthPercentage = 100;
                    tfinf4.TotalWidth = page.Width - 144.0f;
                    //tfinf3.LockedWidth = true;
                    tfinf4.HorizontalAlignment = 1;
                    float[] widths4 = new float[] { .3f, .3f };
                    tfinf4.SetWidths(widths4);
                    tfinf4.SpacingAfter = 20f;

                    Decimal sTotalPatrimonio = 0, sSumaActivos = 0, sSumaPasivos = 0;

                    for (int i = 0; i < dt1.Tables[9].Rows.Count; i++)//---Suma Activos
                        sSumaActivos += Convert.ToDecimal(dt1.Tables[9].Rows[i]["VALOR"].ToString());

                    for (int i = 0; i < dt1.Tables[10].Rows.Count; i++)//---Suma Pasivos
                        sSumaPasivos += Convert.ToDecimal(dt1.Tables[10].Rows[i]["VALOR"].ToString());


                    sTotalPatrimonio = sSumaActivos - sSumaPasivos;

                    //Activos

                    PdfPCell cellDes = new PdfPCell(new Phrase("Descripción", letraTabla));
                    cellDes.BorderColor = BaseColor.BLACK;
                    cellDes.Border = Rectangle.BOX;
                    cellDes.DisableBorderSide(Rectangle.TOP_BORDER);
                    cellDes.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    cellDes.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    cellDes.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                    PdfPCell cellVal = new PdfPCell(new Paragraph("Valor", letraTabla));
                    cellVal.BorderColor = BaseColor.BLACK;
                    cellVal.Border = Rectangle.BOX;
                    cellVal.DisableBorderSide(Rectangle.TOP_BORDER);
                    cellVal.DisableBorderSide(Rectangle.LEFT_BORDER);
                    cellVal.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    cellVal.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                    PdfPCell cellTotA = new PdfPCell(new Phrase("Total   " + "$ " + Convert.ToDecimal(sSumaActivos).ToString("###,##0.00") + "       ", letravalorTot));
                    cellTotA.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellTotA.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell cellTotP = new PdfPCell(new Phrase("Total   " + "$ " + Convert.ToDecimal(sSumaPasivos).ToString("###,##0.00") + "       ", letravalorTot));
                    cellTotP.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;

                    //PATRIMONIO
                    PdfPCell cellPat = new PdfPCell(new Paragraph("\n PATRIMONIO ", letravalorPat));
                    cellPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellPat.HorizontalAlignment = Element.ALIGN_LEFT;
                    //--lblTotalPatrimonio.Text
                    PdfPCell cellPatVal = new PdfPCell(new Paragraph("\n$ " + Convert.ToDecimal(sTotalPatrimonio).ToString("###,##0.00"), letravalorPat));
                    cellPatVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellPatVal.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO ", letravalorPat));
                    cellPasPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellPasPat.HorizontalAlignment = Element.ALIGN_LEFT;
                    //--lblTotalPasivos.Text   +   lblTotalPatrimonio.Text
                    PdfPCell cellPasPatVal = new PdfPCell(new Paragraph("$ " + Convert.ToDecimal(Convert.ToDecimal(sSumaPasivos) + Convert.ToDecimal(sTotalPatrimonio)).ToString("###,##0.00"), letravalorPat));
                    cellPasPatVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellPasPatVal.HorizontalAlignment = Element.ALIGN_LEFT;
                    //

                    //ACTIVO
                    tfinf.AddCell(cellDes);
                    tfinf.AddCell(cellVal);
                    //PASIVO
                    tfinf1.AddCell(cellDes);
                    tfinf1.AddCell(cellVal);

                    //*****TOTAL ACTIVOS PASIVOS******

                    PdfPCell celda2 = new PdfPCell((cellTotA));
                    celda2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celda2.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celda2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celda2.DisableBorderSide(Rectangle.LEFT_BORDER);
                    tfinf8.AddCell(celda2);

                    PdfPCell celda3 = new PdfPCell((cellTotP));
                    celda3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celda3.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celda3.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celda3.DisableBorderSide(Rectangle.LEFT_BORDER);
                    tfinf8.AddCell(celda3);

                    //****PATRIMONIO******
                    tfinf4.AddCell(cellPat);
                    tfinf4.AddCell(cellPatVal);
                    tfinf4.AddCell(cellPasPat);
                    tfinf4.AddCell(cellPasPatVal);

                    //ACTIVOS
                    foreach (DataRow fila in dt1.Tables[9].Rows)
                    {
                        //tfinf.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                        //tfinf.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor)));
                        //tfinf.AddCell(new PdfPCell(new Paragraph("$ " + fila[2].ToString(), letravalor)));

                        PdfPCell celDetA = new PdfPCell(new Paragraph(fila[1].ToString(), letravalor));
                        celDetA.BorderColor = BaseColor.BLACK;
                        celDetA.Border = Rectangle.BOX;
                        celDetA.DisableBorderSide(Rectangle.TOP_BORDER);
                        celDetA.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celDetA.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celDetA.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tfinf.AddCell(celDetA);

                        PdfPCell celValA = new PdfPCell(new Paragraph("$ " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor));
                        celValA.BorderColor = BaseColor.BLACK;
                        celValA.Border = Rectangle.BOX;
                        celValA.DisableBorderSide(Rectangle.TOP_BORDER);
                        celValA.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celValA.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celValA.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tfinf.AddCell(celValA);

                    }
                    //************************FIN ACTIVOS*****************************

                    //***********************PASIVOS *********************************
                    foreach (DataRow fila in dt1.Tables[10].Rows)
                    {
                        //tfinf1.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                        //tfinf1.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor)));
                        //tfinf1.AddCell(new PdfPCell(new Paragraph("$ " + fila[2].ToString(), letravalor)));

                        PdfPCell celDetP = new PdfPCell(new Paragraph(fila[1].ToString(), letravalor));
                        celDetP.BorderColor = BaseColor.BLACK;
                        celDetP.Border = Rectangle.BOX;
                        celDetP.DisableBorderSide(Rectangle.TOP_BORDER);
                        celDetP.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        celDetP.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celDetP.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tfinf1.AddCell(celDetP);

                        PdfPCell celValP = new PdfPCell(new Paragraph("$ " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor));
                        celValP.BorderColor = BaseColor.BLACK;
                        celValP.Border = Rectangle.BOX;
                        celValP.DisableBorderSide(Rectangle.TOP_BORDER);
                        celValP.DisableBorderSide(Rectangle.LEFT_BORDER);
                        celValP.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        celValP.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tfinf1.AddCell(celValP);
                    }

                    PdfPCell celda = new PdfPCell((tfinf));
                    celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinfACT.AddCell(celda);

                    PdfPCell celda1 = new PdfPCell((tfinf1));
                    celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinfACT.AddCell(celda1);

                    Doc.Add(tfinfACT);
                    Doc.Add(tfinf8);
                    Doc.Add(tfinf4);
                    //***************************FIN PASIVOS*****************************************++
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : INFORMACION FINANCIERA **ACTIVOS**  **PASIVOS**";
                    return;
                }

                #endregion

                #region INFOMACION ECONOMICA

                try
                {
                    
                    PdfPTable tfinfACT = new PdfPTable(2);
                    tfinfACT.WidthPercentage = 100;
                    tfinfACT.TotalWidth = page.Width - -144.0f;
                    tfinfACT.HorizontalAlignment = 0;
                    float[] widthstfinfACT = new float[] { .1f, .1f };
                    tfinfACT.SetWidths(widthstfinfACT);

                    PdfPCell celd1bb = new PdfPCell(new Phrase("INFORMACIÓN ECONÓMICA", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 2;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tfinfACT.AddCell(celd1bb);

                    PdfPCell cell = new PdfPCell(new Phrase("INGRESOS", letraTituloBlanco));
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cell.BackgroundColor = new BaseColor(36, 113, 163);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell cell1 = new PdfPCell(new Phrase("GASTOS", letraTituloBlanco));
                    cell1.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cell1.BackgroundColor = new BaseColor(36, 113, 163);
                    cell1.HorizontalAlignment = Element.ALIGN_CENTER; ;

                    tfinfACT.AddCell(cell);
                    tfinfACT.AddCell(cell1);

                    //Doc.Add(tfinfACT);

                    PdfPTable tfinf = new PdfPTable(2);
                    tfinf.WidthPercentage = 20;
                    //tfinf.TotalWidth = page.Width - 370;
                    //tfinf.LockedWidth = true;
                    tfinf.HorizontalAlignment = 0;
                    float[] widths = new float[] { .2f, .1f, };
                    tfinf.SetWidths(widths);
                    //tfinf.SpacingBefore = 20f;
                    //tfinf.SpacingAfter = 30f;

                    PdfPTable tfinf1 = new PdfPTable(2);
                    tfinf1.WidthPercentage = 20;
                    tfinf1.HorizontalAlignment = 1;
                    float[] widths1 = new float[] { .2f, .1f, };
                    tfinf1.SetWidths(widths1);


                    PdfPTable tfinf8 = new PdfPTable(2);
                    tfinf8.WidthPercentage = 100;
                    tfinf8.TotalWidth = page.Width - -144.0f;
                    tfinf8.HorizontalAlignment = 0;
                    float[] widthstfinf8 = new float[] { .1f, .1f };
                    tfinf8.SetWidths(widthstfinf8);

                    PdfPTable tfinf4 = new PdfPTable(2);
                    tfinf4.WidthPercentage = 100;
                    tfinf4.TotalWidth = page.Width - -144.0f;
                    //tfinf3.LockedWidth = true;
                    tfinf4.HorizontalAlignment = 1;
                    float[] widths4 = new float[] { .2f, .3f };
                    tfinf4.SetWidths(widths4);
                    tfinf4.SpacingAfter = 20f;

                    //11 12

                    Decimal sSumaIngresos = 0, sSumaEgresos = 0, sSaldoNeto = 0;

                    for (int i = 0; i < dt1.Tables[11].Rows.Count; i++)//---Suma Ingresos
                        sSumaIngresos += Convert.ToDecimal(dt1.Tables[11].Rows[i]["VALOR_INGRESO"].ToString());


                    for (int i = 0; i < dt1.Tables[12].Rows.Count; i++)//---Suma Egresos
                        sSumaEgresos += Convert.ToDecimal(dt1.Tables[12].Rows[i]["VALOR_EGRESO"].ToString());


                    sSaldoNeto = sSumaIngresos - sSumaEgresos;
                    //Activos

                    PdfPCell cellDes = new PdfPCell(new Phrase("Descripción", letraTabla));
                    cellDes.BorderColor = BaseColor.BLACK;
                    cellDes.Border = Rectangle.BOX;
                    cellDes.DisableBorderSide(Rectangle.TOP_BORDER);
                    cellDes.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    cellDes.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    cellDes.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                    PdfPCell cellVal = new PdfPCell(new Phrase("Valor", letraTabla));
                    cellVal.BorderColor = BaseColor.BLACK;
                    cellVal.Border = Rectangle.BOX;
                    cellVal.DisableBorderSide(Rectangle.TOP_BORDER);
                    cellVal.DisableBorderSide(Rectangle.LEFT_BORDER);
                    cellVal.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    cellVal.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                    PdfPCell cellTotA = new PdfPCell(new Paragraph("Total   " + "$ " + Convert.ToDecimal(sSumaIngresos).ToString("###,##0.00") + "       ", letravalorTot));
                    cellTotA.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellTotA.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell cellTotP = new PdfPCell(new Paragraph("Total   " + "$ " + Convert.ToDecimal(sSumaEgresos).ToString("###,##0.00") + "       ", letravalorTot));
                    cellTotP.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;


                    //PATRIMONIO
                    PdfPCell cellPat = new PdfPCell(new Paragraph("\n DISPONIBLE ", letravalorPat));
                    cellPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellPat.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellPatVal = new PdfPCell(new Paragraph("\n$ " + Convert.ToDecimal(sSaldoNeto).ToString("###,##0.00"), letravalorPat));
                    cellPatVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellPatVal.HorizontalAlignment = Element.ALIGN_LEFT;

                    //PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO ", letravalorPat));
                    //cellPasPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //cellPasPat.HorizontalAlignment = Element.ALIGN_LEFT;

                    //PdfPCell cellPasPatVal = new PdfPCell(new Paragraph("$ " + Convert.ToDecimal(Convert.ToDecimal(lblTotalPasivos.Text) + Convert.ToDecimal(lblTotalPatrimonio.Text)).ToString("###,##0.00"), letravalorPat));
                    //cellPasPatVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //cellPasPatVal.HorizontalAlignment = Element.ALIGN_LEFT;
                    //

                    //ACTIVO
                    tfinf.AddCell(cellDes);
                    tfinf.AddCell(cellVal);
                    //PASIVO
                    tfinf1.AddCell(cellDes);
                    tfinf1.AddCell(cellVal);

                    //*****TOTAL ACTIVOS PASIVOS******
                    PdfPCell celda2 = new PdfPCell((cellTotA));
                    celda2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celda2.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celda2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celda2.DisableBorderSide(Rectangle.LEFT_BORDER);
                    tfinf8.AddCell(celda2);

                    PdfPCell celda3 = new PdfPCell((cellTotP));
                    celda3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celda3.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celda3.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celda3.DisableBorderSide(Rectangle.LEFT_BORDER);
                    tfinf8.AddCell(celda3);

                    //****DISPONIBLE******
                    tfinf4.AddCell(cellPat);
                    tfinf4.AddCell(cellPatVal);
                    //tfinf4.AddCell(cellPasPat);
                    //tfinf4.AddCell(cellPasPatVal);

                    //***********************INGRESOS************************************
                    //INGRESOS
                    foreach (DataRow fila in dt1.Tables[11].Rows)
                    {
                        PdfPCell cellDesDet = new PdfPCell(new Phrase(fila[1].ToString(), letravalor));
                        cellDesDet.BorderColor = BaseColor.BLACK;
                        cellDesDet.Border = Rectangle.BOX;
                        cellDesDet.DisableBorderSide(Rectangle.TOP_BORDER);
                        cellDesDet.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        cellDesDet.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        cellDesDet.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tfinf.AddCell(cellDesDet);

                        PdfPCell cellValDet = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor));
                        cellValDet.BorderColor = BaseColor.BLACK;
                        cellValDet.Border = Rectangle.BOX;
                        cellValDet.DisableBorderSide(Rectangle.TOP_BORDER);
                        cellValDet.DisableBorderSide(Rectangle.LEFT_BORDER);
                        cellValDet.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        cellValDet.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tfinf.AddCell(cellValDet);
                    }

                    //***********************FIN INGRESOS************************************


                    //***********************GASTOS*******************************
                    foreach (DataRow fila in dt1.Tables[12].Rows)
                    {
                        PdfPCell cellDesGas = new PdfPCell(new Phrase(fila[1].ToString(), letravalor));
                        cellDesGas.BorderColor = BaseColor.BLACK;
                        cellDesGas.Border = Rectangle.BOX;
                        cellDesGas.DisableBorderSide(Rectangle.TOP_BORDER);
                        cellDesGas.DisableBorderSide(Rectangle.RIGHT_BORDER);
                        cellDesGas.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        cellDesGas.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tfinf1.AddCell(cellDesGas);

                        PdfPCell cellValGas = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor));
                        cellValGas.BorderColor = BaseColor.BLACK;
                        cellValGas.Border = Rectangle.BOX;
                        cellValGas.DisableBorderSide(Rectangle.TOP_BORDER);
                        cellValGas.DisableBorderSide(Rectangle.LEFT_BORDER);
                        cellValGas.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                        cellValGas.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tfinf1.AddCell(cellValGas);
                    }

                    PdfPCell celda = new PdfPCell((tfinf));
                    celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinfACT.AddCell(celda);

                    PdfPCell celda1 = new PdfPCell((tfinf1));
                    celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinfACT.AddCell(celda1);

                    Doc.Add(tfinfACT);
                    Doc.Add(tfinf8);
                    Doc.Add(tfinf4);

                    //**********************FIN GASTOS********************************++
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : INFORMACIÓN ECONÓMICA **INGRESOS**  **GASTOS**";
                    return;
                }

                #endregion



                if (dtRefPersonales.Tables[0].Rows.Count != 0)
                {

                    PdfPTable tDatRP = new PdfPTable(1);
                    tDatRP.WidthPercentage = 100;
                    tDatRP.TotalWidth = page.Width - 144.0f;
                    tDatRP.LockedWidth = true;
                    tDatRP.HorizontalAlignment = 0;
                    float[] widthstRP = new float[] { .1f };
                    tDatRP.SetWidths(widthstRP);

                    PdfPTable tDatRPCAB = new PdfPTable(3);
                    tDatRPCAB.WidthPercentage = 100;
                    tDatRPCAB.TotalWidth = page.Width - 144.0f;
                    tDatRPCAB.LockedWidth = true;
                    tDatRPCAB.HorizontalAlignment = 0;
                    float[] widthstRPCAB = new float[] { .2f, .2f, .1f };
                    tDatRPCAB.SetWidths(widthstRPCAB);
                    //tDatRPCAB.SpacingBefore = 10f;

                    PdfPTable tDatRPDET = new PdfPTable(3);
                    tDatRPDET.WidthPercentage = 100;
                    tDatRPDET.TotalWidth = page.Width - 144.0f;
                    tDatRPDET.LockedWidth = true;
                    tDatRPDET.HorizontalAlignment = 0;
                    float[] widthstRPDET = new float[] { .2f, .2f, .1f };
                    tDatRPDET.SetWidths(widthstRPDET);
                    //tDatRPDET.SpacingBefore = 10f;

                    
                    Chunk cA = new Chunk
                     ("\n\n", FontFactory.GetFont("Verdana", 12, Font.BOLD));
                    Paragraph pA = new Paragraph();
                    pA.Alignment = Element.ALIGN_CENTER;
                    pA.Add(cA);
                    Doc.Add(pA);
                    


                    PdfPCell celd1bb = new PdfPCell(new Phrase("REFERENCIAS PERSONALES", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 3;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDatRPCAB.AddCell(celd1bb);

                    PdfPCell celdRPCAB1 = new PdfPCell(new Phrase("Nombre", letravalor));
                    celdRPCAB1.BorderColor = BaseColor.BLACK;
                    celdRPCAB1.Border = Rectangle.BOX;
                    celdRPCAB1.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdRPCAB1.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdRPCAB1.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdRPCAB1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatRPCAB.AddCell(celdRPCAB1);

                    PdfPCell celdRPCAB2 = new PdfPCell(new Phrase("Dirección", letravalor));
                    celdRPCAB2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdRPCAB2.Border = Rectangle.BOX;
                    celdRPCAB2.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdRPCAB2.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdRPCAB2.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdRPCAB2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdRPCAB2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatRPCAB.AddCell(celdRPCAB2);

                    PdfPCell celdRPCAB3 = new PdfPCell(new Phrase("Teléfono", letravalor));
                    celdRPCAB3.BorderColor = BaseColor.BLACK;
                    celdRPCAB3.Border = Rectangle.BOX;
                    celdRPCAB3.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdRPCAB3.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdRPCAB3.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdRPCAB3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatRPCAB.AddCell(celdRPCAB3);

                    try
                    {
                        for (int i = 0; i < dtRefPersonales.Tables[0].Rows.Count; i++)
                        {
                            //****************************REFERENCIAS PERSONALES******************************++

                            PdfPCell celdRP2 = new PdfPCell(new Phrase(dtRefPersonales.Tables[0].Rows[i]["RPER_NOMBRE"].ToString(), letravalor));
                            celdRP2.BorderColor = BaseColor.BLACK;
                            celdRP2.Border = Rectangle.BOX;
                            celdRP2.DisableBorderSide(Rectangle.TOP_BORDER);
                            celdRP2.DisableBorderSide(Rectangle.RIGHT_BORDER);
                            celdRP2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celdRP2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatRPDET.AddCell(celdRP2);

                            PdfPCell celdRP6 = new PdfPCell(new Phrase(dtRefPersonales.Tables[0].Rows[i]["RPER_DIRECCION"].ToString(), letravalor));
                            celdRP6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdRP6.DisableBorderSide(Rectangle.TOP_BORDER);
                            celdRP6.DisableBorderSide(Rectangle.LEFT_BORDER);
                            celdRP6.DisableBorderSide(Rectangle.RIGHT_BORDER);
                            celdRP6.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celdRP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatRPDET.AddCell(celdRP6);

                            PdfPCell celdRP10 = new PdfPCell(new Phrase(dtRefPersonales.Tables[0].Rows[i]["RPER_TELEFONO"].ToString(), letravalor));
                            celdRP10.BorderColor = BaseColor.BLACK;
                            celdRP10.Border = Rectangle.BOX;
                            celdRP10.DisableBorderSide(Rectangle.TOP_BORDER);
                            celdRP10.DisableBorderSide(Rectangle.LEFT_BORDER);
                            celdRP10.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celdRP10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatRPDET.AddCell(celdRP10);
                        }

                        PdfPCell cellCAB = new PdfPCell((tDatRPCAB));
                        PdfPCell cellDET = new PdfPCell((tDatRPDET));
                        tDatRP.AddCell(cellCAB);
                        tDatRP.AddCell(cellDET);
                        Doc.Add(tDatRP);

                        //**************************FIN REFERENCIAS PERSONALES********************+
                    }
                    catch (Exception ex)
                    {
                        sRespuesta.CodigoError = "3";
                        sRespuesta.DescripcionError = ex + "";
                        sRespuesta.TipoError = "Exception : REFERENCIAS PERSONALES";
                        return;
                    }
                }

                if (dtRefComerciales.Tables[0].Rows.Count != 0)
                {

                    PdfPTable tDatRCCab = new PdfPTable(2);
                    tDatRCCab.WidthPercentage = 100;
                    tDatRCCab.TotalWidth = page.Width - 90;
                    tDatRCCab.LockedWidth = true;
                    tDatRCCab.HorizontalAlignment = 0;
                    float[] widthstRCCab = new float[] { .1f, .1f, };
                    tDatRCCab.SetWidths(widthstRCCab);
                    tDatRCCab.SpacingBefore = 10f;

                    PdfPTable tDatRC = new PdfPTable(2);
                    tDatRC.WidthPercentage = 100;
                    tDatRC.TotalWidth = page.Width - 90;
                    tDatRC.LockedWidth = true;
                    tDatRC.HorizontalAlignment = 0;
                    float[] widthstRC = new float[] { .1f, .1f, };
                    tDatRC.SetWidths(widthstRC);
                    tDatRC.SpacingBefore = 10f;

                    PdfPCell celd1bb = new PdfPCell(new Phrase("REFERENCIAS COMERCIALES", letraTituloBlanco));
                    celd1bb.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1bb.Colspan = 3;
                    celd1bb.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1bb.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDatRCCab.AddCell(celd1bb);

                    PdfPCell celdRCCAB1 = new PdfPCell(new Phrase("Nombre", letravalor));
                    celdRCCAB1.BorderColor = BaseColor.BLACK;
                    celdRCCAB1.Border = Rectangle.BOX;
                    celdRCCAB1.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdRCCAB1.DisableBorderSide(Rectangle.RIGHT_BORDER);
                    celdRCCAB1.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdRCCAB1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatRCCab.AddCell(celdRCCAB1);

                    PdfPCell celdRCCAB2 = new PdfPCell(new Phrase("Teléfono", letravalor));
                    celdRCCAB2.BorderColor = BaseColor.BLACK;
                    celdRCCAB2.Border = Rectangle.BOX;
                    celdRCCAB2.DisableBorderSide(Rectangle.TOP_BORDER);
                    celdRCCAB2.DisableBorderSide(Rectangle.LEFT_BORDER);
                    celdRCCAB2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                    celdRCCAB2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatRCCab.AddCell(celdRCCAB2);

                    Doc.Add(tDatRCCab);
                    try
                    {
                        for (int i = 0; i < dtRefComerciales.Tables[0].Rows.Count; i++)
                        {
                            //******************************REFERENCIAS COMERCIALES**********************************

                            PdfPCell celdRC2 = new PdfPCell(new Phrase(dtRefComerciales.Tables[0].Rows[i]["RECO_ESTABLECI"].ToString(), letravalor));
                            celdRC2.BorderColor = BaseColor.BLACK;
                            celdRC2.Border = Rectangle.BOX;
                            celdRC2.DisableBorderSide(Rectangle.TOP_BORDER);
                            celdRC2.DisableBorderSide(Rectangle.RIGHT_BORDER);
                            celdRC2.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celdRC2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatRC.AddCell(celdRC2);

                            PdfPCell celdRC10 = new PdfPCell(new Phrase(dtRefComerciales.Tables[0].Rows[i]["RECO_TELEFONO"].ToString(), letravalor));
                            celdRC10.BorderColor = BaseColor.BLACK;
                            celdRC10.Border = Rectangle.BOX;
                            celdRC10.DisableBorderSide(Rectangle.TOP_BORDER);
                            celdRC10.DisableBorderSide(Rectangle.LEFT_BORDER);
                            celdRC10.DisableBorderSide(Rectangle.BOTTOM_BORDER);
                            celdRC10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                            tDatRC.AddCell(celdRC10);
                        }
                        Doc.Add(tDatRC);
                        //********************************FIN REFERENCIAS COMERNCIALES********************************
                    }
                    catch (Exception ex)
                    {
                        sRespuesta.CodigoError = "3";
                        sRespuesta.DescripcionError = ex + "";
                        sRespuesta.TipoError = "Exception : REFERENCIAS COMERCIALES";
                        return;
                    }
                }

                Chunk cTitDeclara = new Chunk
                ("\nDECLARACIONES Y AUTORIZACIONES\n", FontFactory.GetFont(fontDefault, sizeDefaultTitle, Font.BOLD));
                Paragraph pTitDecla = new Paragraph();
                pTitDecla.Alignment = Element.ALIGN_CENTER;
                pTitDecla.Add(cTitDeclara);
                Doc.Add(pTitDecla);

                Chunk c20 = new Chunk
                ("Declaro(amos)  que conozco que esta operación de crédito mantiene una tasa efectiva anual de " + dsCS.Tables[2].Rows[0]["TEA"].ToString() + " %.\n\n" +

                  "Declaro(amos) que la información que he(mos) suministrado es verídica y doy mi consentimiento expreso e irrevocable para que la "
                 + "COOPERATIVA DE AHORRO Y CREDITO CREA o quien sea en el futuro acreedor pueda: \n\n"

                 + "a) Consultar en los buros de créditos autorizados, toda la información crediticia para: conocer mi desempeño como deudor, mi "
                 + "capacidad de pago y para valorar el riesgo futuro de concederme un crédito; autorizo reportar a los buros de créditos toda la "
                 + "información de mis obligaciones crediticias.\n\n"

                 + "b) Suministrar a los burós de créditos autorizados mi información sobre las relaciones socioeconómicas que yo haya entregado o "
                 + "que consten en registros, documentos, y base de datos públicos.\n\n"

                 + "c) En caso de ser necesario ejerceré mi derecho a corroborar en cualquier momento que la información proporcionada sea la correcta.\n\n"

                 + "\nDeclaro(amos) haber leído la autorización y solicitud, además de haber comprendido su alcance e implicación.\n\n"
               , FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                Paragraph p20 = new Paragraph();
                p20.Alignment = Element.ALIGN_JUSTIFIED;
                p20.Add(c20);
                Doc.Add(p20);

                Chunk c20a = new Chunk("" + "Conocedor de las penas de perjurio, declaro que el origen de los fondos entregados por la Cooperativa CREA " +
                "provienen de actividades lícitas y que de ninguna manera están relacionados con actividades ilegales vinculadas con el lavado de activos "
                + "y financiamiento de otros delitos. Además, también declaro que los recursos a recibir de la Cooperativa CREA "
                + "serán utilizados de forma lícita; y que la información consignada es verdadera, autorizando a la Cooperativa CREA "
                + "a realizar cualquier verificación sobre los datos aquí consignados y entregar los datos señalados a autoridades competentes de ser el caso.\n\n", FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                Paragraph p20a = new Paragraph();
                p20a.Alignment = Element.ALIGN_JUSTIFIED;
                p20a.Add(c20a);
                Doc.Add(p20a);

                if (sTipoGarantia.Trim() == "" || sCodProdGarantia=="7")
                {
                    Chunk cTitDeclara1 = new Chunk
                    ("SOLICITUD DE SEGURO Y AUTORIZACIÓN DE DEBITO\n\n", FontFactory.GetFont(fontDefault, sizeDefaultTitle, Font.BOLD));
                    Paragraph pTitDecla1 = new Paragraph();
                    pTitDecla1.Alignment = Element.ALIGN_CENTER;
                    pTitDecla1.Add(cTitDeclara1);
                    Doc.Add(pTitDecla1);

                    string textoSeguroDesgravamen = "";

                    if (tieneSeguroDesgravamen)
                    {
                        textoSeguroDesgravamen = "Solicito (mos) a la Compañía de Seguros contratada, la adhesión de forma expresa, libre y voluntariamente a la póliza de seguros "
                        + "vigente a la fecha de mi (nuestra) solicitud de ingreso al seguro de vida desgravamen; y, designo a E&A Brokers Cía. Ltda. - Agencia "
                        + "Asesora Productora de Seguros, como mí (nuestro) Asesor de Seguros.\n\n"

                        + "Además, de acuerdo a los requisitos de asegurabilidad expresados en la Póliza de Seguros contratada, me (nos) comprometo (mos) "
                        + "a declarar objetivamente mí (nuestro) estado de salud a la fecha de solicitud del seguro, so pena de nulidad relativa por declaración "
                        + "inexacta o reticente según reza el articulo 14 del Decreto Supremo 1147, del Registro Oficial Nro. 123 del 7 de diciembre de 1963 "
                        + "del Código de Comercio que regula el Contrato del Seguro.\n\n"

                        + "Autorizo (mos) a la Compañía de Seguros, a realizar (nos) los chequeos y exámenes médicos necesarios para evaluar mi (nuestro) "
                        + "estado de salud, por lo tanto, acepto que la Compañía y luego de analizar la declaración de salud, los resultados de los chequeos y "
                        + "exámenes médicos, esta se reserve el derecho de aceptar o rechazar mi (nuestra) solicitud de adhesión al seguro o extraprimar la "
                        + "tasa de riesgo pactada en el contrato de seguros.\n\n"

                        + "Declaro que he sido informado y acepto que puede existir un ajuste de tasa en caso de alta siniestralidad del grupo asegurado, cambio "
                        + "de aseguradora o condiciones de la póliza; tasa que será ajustada en función de los porcentajes y condiciones de la póliza de seguros.\n"
                        + "Por tanto, autorizo que las variaciones de las condiciones de la póliza y/o tasa sean reajustadas y que surtan los efectos y "
                        + "modificaciones pertinentes en la tabla de amortización.\n\n";
                    }
                    else
                    {
                        textoSeguroDesgravamen = "Solicito (mos) a la Compañía de Seguros contratada, la adhesión de forma expresa, libre y voluntariamente a la póliza de seguros "
                        + "vigente a la fecha de mi (nuestra) solicitud de ingreso al seguro de vida desgravamen; y, designo a E&A Brokers Cía. Ltda. - Agencia "
                        + "Asesora Productora de Seguros, como mí (nuestro) Asesor de Seguros.\n\n"

                        + "Además, de acuerdo a los requisitos de asegurabilidad expresados en la Póliza de Seguros contratada, me (nos) comprometo (mos) "
                        + "a declarar objetivamente mí (nuestro) estado de salud a la fecha de solicitud del seguro, so pena de nulidad relativa por declaración "
                        + "inexacta o reticente según reza el articulo 14 del Decreto Supremo 1147, del Registro Oficial Nro. 123 del 7 de diciembre de 1963 "
                        + "del Código de Comercio que regula el Contrato del Seguro.\n\n"

                        + "Autorizo (mos) a la Compañía de Seguros, a realizar (nos) los chequeos y exámenes médicos necesarios para evaluar mi (nuestro) "
                        + "estado de salud, por lo tanto, acepto que la Compañía y luego de analizar la declaración de salud, los resultados de los chequeos y "
                        + "exámenes médicos, esta se reserve el derecho de aceptar o rechazar mi (nuestra) solicitud de adhesión al seguro o extraprimar la "
                        + "tasa de riesgo pactada en el contrato de seguros.\n\n"

                        + "Finalmente, de ser el caso, aceptamos el ajuste de primas en caso de alta siniestralidad del grupo asegurado, prima que será "
                        + "ajustada en función de los porcentajes pactados en la póliza de seguros.\n\n";
                    }                    

                    Chunk c20b = new Chunk(textoSeguroDesgravamen, FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                    Paragraph p20b = new Paragraph();
                    p20b.Alignment = Element.ALIGN_JUSTIFIED;
                    p20b.Add(c20b);
                    Doc.Add(p20b);

                    Chunk cTitDeclara2 = new Chunk
                    ("CONOCIMIENTO DE BENEFICIOS Y EXCLUSIONES DE SEGUROS\n\n", FontFactory.GetFont(fontDefault, sizeDefaultTitle, Font.BOLD));
                    Paragraph pTitDecla2 = new Paragraph();
                    pTitDecla2.Alignment = Element.ALIGN_CENTER;
                    pTitDecla2.Add(cTitDeclara2);
                    Doc.Add(pTitDecla2);


                    string textoDeclaraSeguro = "Declaro (mos) que, conozco (mos) los beneficios y exclusiones del Contrato de Seguros al que me (nos) estoy (estamos) adhiriendo, "
                    + "que he (mos) recibido información precisa y que, tengo (mos) derecho en cualquier momento a solicitar una copia del contrato de "
                    + "seguros y sus anexos.\n\n";

                    if(tieneSeguroDesgravamen)
                    {
                        textoDeclaraSeguro = "Declaro (mos) que, conozco (mos) los beneficios y exclusiones del Contrato de Seguros al que me (nos) estoy (estamos) adhiriendo, "
                        + "que he(mos) recibida información precisa y que, tengo(mos) derecho en cualquier momento a solicitar una copia del contrato de "
                        + "seguros y sus anexos.\n\n"

                        + "Conozco y acepto que las condiciones del seguro de desgravamen pueden ser modificadas por la aseguradora, por tanto, declaro "
                        + "que me sujetaré al instructivo o condiciones que a la fecha del reclamo se encuentre vigente y en virtud de que he sido informado y "
                        + " he otorgado mi consentimiento renuncio a reclamo alguno por esta causa.\n\n"

                        + "Conozco y acepto las condiciones de la Aseguradora, así́ como autorizo a la Cooperativa de Ahorro y Crédito CREA LTDA. el "
                        + "débito por el seguro de desgravamen.\n\n"

                        + "Conozco que la Cooperativa CREA mantiene dos alternativas para la contratación de la Póliza de Seguro de Vida Colectiva "
                        + "Desgravamen siendo estas Seguros Interoceánica y Seguros Mapfre; así mismo, conozco que la Entidad ha realizado un análisis "
                        + "sobre la mejor elección en cuanto a las condiciones particulares, exclusiones, reclamos y tasa; siendo ésta Seguros Interoceánica; "
                        + "por tanto, autorizo y acepto la contratación de la póliza referida con la Aseguradora seleccionada como mejor opción por la "
                        + "Cooperativa para los socios.En caso de que a futuro la Cooperativa CREA, considere una mejor alternativa para la cobertura de la "
                        + "Póliza de Seguro de Vida Colectiva Desgravamen, autorizo para que se proceda a contratar con dicha opción.\n\n"

                        + "“Los datos de carácter personal, así como financieros de los socios que reposan en esta Entidad, están protegidos y sujetos a sigilo "
                        + "conforme lo dispuesto en el Código Orgánico Monetario y Financiero y las demás normas previstas en la ley.”\n\n"

                        + "Los datos personales no serán tratados o comunicados para un fin distinto para el cual fueron recogidos, a menos que concurra una "
                        + "de las causales que habiliten un nuevo tratamiento conforme la ley.Con este antecedente, el socio autoriza el tratamiento de sus "
                        + "datos personales, conforme la política establecida por la Cooperativa la cual declara conocer.\n\n"

                        + "Toda la documentación que forman parte del crédito será de custodio de la Cooperativa.\n\n"

                        + "La documentación entregada al socio será de su responsabilidad y custodio.\n\n";
                    }

                    Chunk c20c = new Chunk(textoDeclaraSeguro, FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                    Paragraph p20c = new Paragraph();
                    p20c.Alignment = Element.ALIGN_JUSTIFIED;
                    p20c.Add(c20c);
                    Doc.Add(p20c);

                    Chunk cTitDeclara3 = new Chunk
                    ("\nDESIGNACIÓN DE BENEFICIARIO\n", FontFactory.GetFont(fontDefault, sizeDefaultTitle, Font.BOLD));
                    Paragraph pTitDecla3 = new Paragraph();
                    pTitDecla3.Alignment = Element.ALIGN_CENTER;
                    pTitDecla3.Add(cTitDeclara3);
                    Doc.Add(pTitDecla3);

                    Chunk c20d = new Chunk("Designamos a la Cooperativa de Ahorro y Crédito como beneficiario acreedor del capital asegurado en caso de siniestro.\n"
                    + "Para constancia de lo anterior, suscribo (mos) el presente documento, en " + d1.Tables[0].Rows[0]["CIUDAD"].ToString() + ", " + System.DateTime.Now.ToString("dd") + " de " + System.DateTime.Now.ToString("MMMM") + " del " + System.DateTime.Now.ToString("yyyy") + ".  " + System.DateTime.Now.ToString("hh:mm") + "\n\n", FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                    Paragraph p20d = new Paragraph();
                    p20d.Alignment = Element.ALIGN_JUSTIFIED;
                    p20d.Add(c20d);
                    Doc.Add(p20d);
                }

                PdfPTable tLeyenda = new PdfPTable(3);
                tLeyenda.WidthPercentage = 100;
                tLeyenda.TotalWidth = page.Width - 120;
                tLeyenda.HorizontalAlignment = 0;
                float[] widthstLeyen = new float[] { .3f, .3f, .3f };
                tLeyenda.SetWidths(widthstLeyen);
                tLeyenda.SpacingBefore = 02f;

                PdfPCell celdLeyen = new PdfPCell(new Phrase("De conformidad con lo previsto en la Ley de Comercio Electrónico, Firmas y Mensajes de Datos, autorizo y doy expresamente mi consentimiento a fin de que los documentos de crédito generados puedan ser (des) materializados en cualquier momento a elección del acreedor, para el uso que estime conveniente.\n\n\n", FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL)));
                celdLeyen.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdLeyen.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdLeyen.Colspan = 3;
                tLeyenda.AddCell(celdLeyen);

                PdfPTable tfirmas = new PdfPTable(2);
                tfirmas.WidthPercentage = 100;
                tfirmas.TotalWidth = page.Width - 90;
                tfirmas.HorizontalAlignment = 0;
                float[] widtfirmas = new float[] { .3f, .3f };
                tfirmas.SetWidths(widtfirmas);

                PdfPTable tfirmas1 = new PdfPTable(1);
                tfirmas1.WidthPercentage = 100;
                tfirmas1.TotalWidth = page.Width - 90;
                tfirmas1.HorizontalAlignment = 0;
                float[] widtfirmas1 = new float[] { .3f };
                tfirmas1.SetWidths(widtfirmas1);

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dt = clsSoliCred.P_REPORTES_CREDITO("1", sNumCreditox, sNroSociox, sCodigoProducto, "1", out sPatrimonio, out sError);


                string s = "";
                string sSocio = "";
                string sCedSocio = "";
                string nomConyug = "";
                string cedCon = "";
                if (dti.Tables[0].Rows.Count != 0)
                {
                    s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
                }

                if (dt.Tables[0].Rows.Count != 0)
                {
                    sSocio = dt.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString().Trim();
                    sCedSocio = dt.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString().Trim();
                }

                if (dt.Tables[4].Rows.Count != 0)
                {
                    nomConyug = dt.Tables[4].Rows[0]["SOCIO_CONYUGE"].ToString().Trim();
                    cedCon = dt.Tables[4].Rows[0]["CODIGO_NUMERO_ID"].ToString().Trim();
                }

                //bool sFirmaConyuge = false;
                bool tieneConyuge = false;

                if (s.Equals("1") || s.Equals("5"))
                    tieneConyuge = true;
                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "1")
                {
                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    DataSet dsDS = clsSoliCred.DatosSocioImpPag(sNroSociox, sNumCreditox, "1", out sPVError, out sError);
                    if (sError.Length == 0)
                    {
                        if (sPVError.Length != 0)
                        {
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = sPVError;
                            sRespuesta.TipoError = "MENSAJE BD : DATOS SOCIOS PAGARE";
                            return;
                        }
                    }
                    else
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sError;
                        sRespuesta.TipoError = "ERROR : DATOS SOCIO PAGARE";
                        return;
                    }

                    if (dsDS.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                        sFirmaConyuge = true;

                    //if (dsDS.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "N")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                    //    sFirmaConyuge = true;

                    if (tieneConyuge)
                    {

                        if (sFirmaConyuge)//no va con firma del conyuge
                        {

                            /* PdfPCell celFirmSoc = new PdfPCell(new Phrase("           f.) __________________________________", letravalor));
                             celFirmSoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                             celFirmSoc.HorizontalAlignment = Element.ALIGN_LEFT;

                             PdfPCell celFirmSoc1 = new PdfPCell(new Phrase("           f.) __________________________________", letravalor));
                             celFirmSoc1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                             celFirmSoc1.HorizontalAlignment = Element.ALIGN_LEFT;*/

                            string sTipoIdentifConyuge = dsDS.Tables[0].Rows[0]["SING_COD_IDENTIFICACION_CONYUGE"].ToString();
                            string captionCony;

                            string captionSoc;

                            if (sTipoIdentificacion == "P")
                            {
                                captionSoc = "Pasaporte:         ";
                            }
                            else
                            {
                                captionSoc = "C.I.:              ";
                            }

                            PdfPCell celFirmSoc2 = new PdfPCell(new Phrase("DEUDOR:  " + sSocio + "\n"
                            + captionSoc + sCedSocio + "\n"
                            //+ "Dirección:   " + dt.Tables[5].Rows[0]["DIRECCION_SOCIO"].ToString() + "\n"
                            //+ "Teléfono:    " + dt.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString()
                            , letravalor));
                            celFirmSoc2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celFirmSoc2.HorizontalAlignment = Element.ALIGN_LEFT;


                            //tfirmas.AddCell(celFirmSoc);
                            //tfirmas.AddCell(celFirmSoc1);
                            tfirmas.AddCell(celFirmSoc2);


                            if (dt.Tables[4].Rows.Count != 0)
                            {



                                if (sTipoIdentifConyuge == "P")
                                {
                                    captionCony = "Pasaporte:         ";
                                }
                                else
                                {
                                    captionCony = "C.I.:              ";
                                }

                                PdfPCell celFirmSoc3 = new PdfPCell(new Phrase("CONYUGE: " + nomConyug + "\n"
                                + captionCony + cedCon + "\n"
                                //+ "Dirección:   " + dt.Tables[4].Rows[0]["DIRECC_CONYUGE"].ToString() + "\n"
                                //+ "Teléfono:    " + dt.Tables[4].Rows[0]["TELEFONO_CONYUGE"].ToString()
                                , letravalor));
                                celFirmSoc3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celFirmSoc3.HorizontalAlignment = Element.ALIGN_LEFT;

                                tfirmas.AddCell(celFirmSoc3);
                            }
                            else
                            {
                                PdfPCell celFirmSoc3 = new PdfPCell(new Phrase("  ", letravalor));
                                celFirmSoc3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celFirmSoc3.HorizontalAlignment = Element.ALIGN_LEFT;
                                tfirmas.AddCell(celFirmSoc3);
                            }

                            Doc.Add(tfirmas);
                        }
                        else
                        {
                            /*PdfPCell celFirmSoc = new PdfPCell(new Phrase("           f.) __________________________________", letravalor));
                            celFirmSoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celFirmSoc.HorizontalAlignment = Element.ALIGN_LEFT;
                            celFirmSoc.Colspan = 2;*/


                            Chunk c200c = new Chunk("\n", FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                            Paragraph p200c = new Paragraph();
                            p200c.Alignment = Element.ALIGN_JUSTIFIED;
                            p200c.Add(c200c);
                            Doc.Add(p200c);


                            PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                            signField1.FieldName = "FirmaDigital1";
                            signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                            signField1.SetPage();

                            //Get the current Y value
                            PdfPCell tCell = new PdfPCell(tLeyenda);
                            float tHeight = tCell.Height;

                            signField1.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);

                            string captionSoc;

                            if (sTipoIdentificacion == "P")
                            {
                                captionSoc = "Pasaporte:         ";
                            }
                            else
                            {
                                captionSoc = "C.I.:              ";
                            }

                            PdfPCell celFirmSoc2 = new PdfPCell(new Phrase("\nDEUDOR:    " + sSocio + "\n"
                            + captionSoc + sCedSocio + "\n"
                            //+ "Dirección:   " + dt.Tables[5].Rows[0]["DIRECCION_SOCIO"].ToString() + "\n"
                            //+ "Teléfono:    " + dt.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString()
                            , letravalor));
                            celFirmSoc2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celFirmSoc2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celFirmSoc2.Colspan = 3;

                            //tfirmas.AddCell(celFirmSoc2);
                            PdfPCell cell = new PdfPCell();
                            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                            // This is the event attached to the cell that tells the writer to fill the field with the signature data
                            FieldPositioningEvents fieldPositioningEvents = new FieldPositioningEvents(writer, signField1);
                            cell.CellEvent = fieldPositioningEvents;
                            cell.FixedHeight = 50f;
                            cell.Border = Rectangle.NO_BORDER;

                            tLeyenda.AddCell(cell);

                            //Celda después 1
                            PdfPCell cell_af1 = new PdfPCell(new Phrase("            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                            cell_af1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                            // This is the event attached to the cell that tells the writer to fill the field with the signature data
                            cell_af1.Border = Rectangle.NO_BORDER;
                            tLeyenda.AddCell(cell_af1);

                            //Celda después 2
                            PdfPCell cell_af2 = new PdfPCell(new Phrase("            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                            cell_af2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                            // This is the event attached to the cell that tells the writer to fill the field with the signature data
                            cell_af2.Border = Rectangle.NO_BORDER;
                            tLeyenda.AddCell(cell_af2);

                            tLeyenda.AddCell(celFirmSoc2);

                            Doc.Add(tLeyenda);
                            //Doc.Add(tfirmas);

                        }
                    }
                    else
                    {
                        /*PdfPCell celFirmSoc = new PdfPCell(new Phrase("           f.) __________________________________\n\n"
                        + "DEUDOR:    " + sSocio + "\n"
                        + "C.I.:               " + sCedSocio + "\n"*/

                        PdfPCell tCell = new PdfPCell(tLeyenda);
                        float tHeight = tCell.Height;

                        PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                        signField1.FieldName = "FirmaDigital1";
                        signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                        signField1.SetPage();

                        //signField1.SetWidget(new iTextSharp.text.Rectangle(72, curY - 20, 544, curY + 18), PdfAnnotation.HIGHLIGHT_INVERT);
                        signField1.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);

                        //writer.AddAnnotation(signField1);


                        string captionSoc;

                        if (sTipoIdentificacion == "P")
                        {
                            captionSoc = "Pasaporte:         ";
                        }
                        else
                        {
                            captionSoc = "C.I.:              ";
                        }

                        PdfPCell celFirmSoc = new PdfPCell(new Phrase("\n\nDEUDOR:    " + sSocio + "\n"
                        + captionSoc + sCedSocio + "\n"
                        //+ "Dirección:    " + dt.Tables[5].Rows[0]["DIRECCION_SOCIO"].ToString() + "\n"
                        //+ "Teléfono:     " + dt.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString()
                        , letravalor));
                        celFirmSoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSoc.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFirmSoc.Colspan = 3;
                        //tfirmas1.AddCell(celFirmSoc);

                        PdfPCell cell = new PdfPCell();

                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        FieldPositioningEvents fieldPositioningEvents = new FieldPositioningEvents(writer, signField1);
                        cell.CellEvent = fieldPositioningEvents;
                        cell.FixedHeight = 50f;
                        cell.Border = Rectangle.NO_BORDER;

                        tLeyenda.AddCell(cell);

                        //Celda después 1
                        PdfPCell cell_af1 = new PdfPCell(new Phrase("            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        cell_af1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        cell_af1.Border = Rectangle.NO_BORDER;
                        tLeyenda.AddCell(cell_af1);

                        //Celda después 2
                        PdfPCell cell_af2 = new PdfPCell(new Phrase("            ", iTextSharp.text.FontFactory.GetFont(fontDefault, sizeDefault)));
                        cell_af2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        cell_af2.Border = Rectangle.NO_BORDER;
                        tLeyenda.AddCell(cell_af2);

                        tLeyenda.AddCell(celFirmSoc);

                        Doc.Add(tLeyenda);
                        //Doc.Add(tfirmas1);
                    }

                    if (sTipoGarantia.Trim() != "")
                    {
                        //Dependiendo del tipo de granatia se muestra
                        Chunk c22d = new Chunk(d1.Tables[0].Rows[0]["CIUDAD"].ToString() + ", " + System.DateTime.Now.ToString("dd") + " de " + System.DateTime.Now.ToString("MMMM") + " del " + System.DateTime.Now.ToString("yyyy") + ".  " + System.DateTime.Now.ToString("hh:mm") + "", FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                        Paragraph p22d = new Paragraph();
                        p22d.Alignment = Element.ALIGN_LEFT;
                        p22d.Add(c22d);
                        Doc.Add(p22d);
                    }

                }
                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                {


                    try
                    {
                        /*PdfPCell celFirmSocRep1 = new PdfPCell(new Phrase("                     f.) __________________________________\n\n"
                        + "RAZON SOCIAL:    " + dtDatos.Tables[0].Rows[0]["MCLI_RAZON_SOCIAL"].ToString() + "\n"*/
                        PdfPCell celFirmSocRep1 = new PdfPCell(new Phrase("RAZON SOCIAL:    " + dtDatos.Tables[0].Rows[0]["MCLI_RAZON_SOCIAL"].ToString() + "\n"
                        //+ "Dirección:    " + dt.Tables[5].Rows[0]["DIRECCION_SOCIO"].ToString() + "\n"
                        //+ "Teléfono:     " + dt.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString()
                        , letravalor));
                        celFirmSocRep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSocRep1.HorizontalAlignment = Element.ALIGN_LEFT;

                        tfirmas1.AddCell(celFirmSocRep1);


                        if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString().Length <= 5)
                        {
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = "Error nombre Representante Legal 1";
                            sRespuesta.TipoError = "Error nombre Representante Legal 1";
                            return;
                        }

                        if (dtDatos.Tables[0].Rows[0]["REP1CED"].ToString().Length <= 5)
                        {
                            sRespuesta.CodigoError = "2";
                            sRespuesta.DescripcionError = "Error Identificacion Representante Legal 1";
                            sRespuesta.TipoError = "Error Identificacion Representante Legal 1";
                            return;
                        }



                        PdfPCell celFirmSocRep2 = new PdfPCell(new Phrase(
                    "NOMBRES REPRESENTANTE 1:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString() + "\n"
                   + "C.I.:               " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n"
                   //+ "Dirección:    " + dt.Tables[5].Rows[0]["DIRECCION_SOCIO"].ToString() + "\n"
                   //+ "Teléfono:     " + dt.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString()
                   , letravalor));
                        celFirmSocRep2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSocRep2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tfirmas1.AddCell(celFirmSocRep2);

                        if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString().Length >= 5)
                        {
                            /*           PdfPCell celFirmSocRep3 = new PdfPCell(new Phrase("\n\n\n\n           f.) __________________________________\n\n"
                            + "NOMBRES REPRESENTANTE 2:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES2"].ToString() + "\n"
                            + "C.I.:               " + dtDatos.Tables[0].Rows[0]["REP2CED"].ToString() + "\n"*/
                            PdfPCell celFirmSocRep3 = new PdfPCell(new Phrase("NOMBRES REPRESENTANTE 2:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES2"].ToString() + "\n"
                 + "C.I.:               " + dtDatos.Tables[0].Rows[0]["REP2CED"].ToString() + "\n"
                 //+ "Dirección:    " + dt.Tables[5].Rows[0]["DIRECCION_SOCIO"].ToString() + "\n"
                 //+ "Teléfono:     " + dt.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString()
                 , letravalor));
                            celFirmSocRep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celFirmSocRep3.HorizontalAlignment = Element.ALIGN_LEFT;
                            tfirmas1.AddCell(celFirmSocRep3);
                        }

                        Doc.Add(tfirmas1);
                    }
                    catch (Exception e)
                    {
                        sRespuesta.CodigoError = "3";
                        sRespuesta.DescripcionError = e + "";
                        sRespuesta.TipoError = "Error al obtener informacion de representante legal";
                        return;
                    }
                }

                /*
                Chunk c2111 = new Chunk
                                  ("\n\n\n\n"
                                 , FontFactory.GetFont(fontDefault, sizeDefault, Font.NORMAL));
                Paragraph p2111 = new Paragraph();
                p2111.Alignment = Element.ALIGN_LEFT;
                p2111.Add(c2111);
                Doc.Add(p2111);

                PdfPTable tBChecT = new PdfPTable(1);
                tBChecT.WidthPercentage = 90;
                tBChecT.TotalWidth = page.Width - 90;
                tBChecT.HorizontalAlignment = 1;
                float[] widthstChecT = new float[] { .1f };
                tBChecT.SetWidths(widthstChecT);
                //tBChecT.SpacingBefore = 10f;
                //tBChecT.SpacingBefore = 2;

                PdfPTable tBChec = new PdfPTable(2);
                tBChec.WidthPercentage = 90;
                tBChec.TotalWidth = page.Width - 90;
                tBChec.HorizontalAlignment = 1;
                float[] widthstChec = new float[] { .3f, .3f };
                tBChec.SetWidths(widthstChec);
                //tBChec.SpacingBefore = 10f;
                //tBChec.SpacingBefore = 2;

                PdfPTable tBChec1 = new PdfPTable(4);
                tBChec1.WidthPercentage = 90;
                tBChec1.TotalWidth = page.Width - 90;
                tBChec1.HorizontalAlignment = 1;
                float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
                tBChec1.SetWidths(widthstChec1);
                tBChecT.SpacingBefore = 20f;
                tBChecT.SpacingAfter = 20f;
                */

                #region utlimaPagina

                /*Doc.NewPage();

                PdfPCell celdC1 = new PdfPCell(new Phrase("LISTA DE CHEQUEO", letraTitulos));
                celdC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecT.AddCell(celdC1);
                Doc.Add(tBChecT);


                PdfPCell celdC2 = new PdfPCell(new Phrase("DEUDOR", letraTitulos));
                celdC2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec.AddCell(celdC2);

                PdfPCell celdC3 = new PdfPCell(new Phrase("GARANTE", letraTitulos));
                celdC3.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC3.Colspan = 2;
                tBChec.AddCell(celdC3);
                Doc.Add(tBChec);

                //**************************************************** 
                PdfPCell celdC4 = new PdfPCell(new Phrase(" ", letravalor));
                celdC4.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC4.BorderWidth = 1f;
                tBChec1.AddCell(celdC4);

                PdfPCell celdC5 = new PdfPCell(new Phrase("Cédula y Cer. Votación?", letravalor));
                celdC5.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC5);

                PdfPCell celdC6 = new PdfPCell(new Phrase(" ", letravalor));
                celdC6.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC6.BorderWidth = 1f;
                tBChec1.AddCell(celdC6);

                PdfPCell celdC7 = new PdfPCell(new Phrase("Cédula y Cer. Votación?", letravalor));
                celdC7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC7);

                //*****************************
                PdfPCell celdC8 = new PdfPCell(new Phrase(" ", letravalor));
                celdC8.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC8.BorderWidth = 1f;
                tBChec1.AddCell(celdC8);

                PdfPCell celdC9 = new PdfPCell(new Phrase("Central de Riesgo?", letravalor));
                celdC9.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC9);

                PdfPCell celdC10 = new PdfPCell(new Phrase(" ", letravalor));
                celdC10.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC10.BorderWidth = 1f;
                tBChec1.AddCell(celdC10);

                PdfPCell celdC11 = new PdfPCell(new Phrase("Central de Riesgo?", letravalor));
                celdC11.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC11.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdC11.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdC11.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                celdC11.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                tBChec1.AddCell(celdC11);
                //********************************

                //***********************************
                PdfPCell celdC12 = new PdfPCell(new Phrase(" ", letravalor));
                celdC12.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC12.BorderWidth = 1f;
                tBChec1.AddCell(celdC12);

                PdfPCell celdC13 = new PdfPCell(new Phrase("Ingresos?", letravalor));
                celdC13.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC13);

                PdfPCell celdC14 = new PdfPCell(new Phrase(" ", letravalor));
                celdC14.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC14.BorderWidth = 1f;
                tBChec1.AddCell(celdC14);

                PdfPCell celdC15 = new PdfPCell(new Phrase("Ingresos?", letravalor));
                celdC15.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC15);
                //**************************************

                //*************************************
                PdfPCell celdC16 = new PdfPCell(new Phrase(" ", letravalor));
                celdC16.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC16.BorderWidth = 1f;
                tBChec1.AddCell(celdC16);

                PdfPCell celdC17 = new PdfPCell(new Phrase("Patrimonio?", letravalor));
                celdC17.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC17);

                PdfPCell celdC18 = new PdfPCell(new Phrase(" ", letravalor));
                celdC18.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC18.BorderWidth = 1f;
                tBChec1.AddCell(celdC18);

                PdfPCell celdC19 = new PdfPCell(new Phrase("Patrimonio?", letravalor));
                celdC19.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC19);
                //************************************

                //*************************************
                PdfPCell celdC20 = new PdfPCell(new Phrase(" ", letravalor));
                celdC20.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC20.BorderWidth = 1f;
                tBChec1.AddCell(celdC20);

                PdfPCell celdC21 = new PdfPCell(new Phrase("Planillas ser. Básicos?", letravalor));
                celdC21.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC21);

                PdfPCell celdC22 = new PdfPCell(new Phrase(" ", letravalor));
                celdC22.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC22.BorderWidth = 1f;
                tBChec1.AddCell(celdC22);

                PdfPCell celdC23 = new PdfPCell(new Phrase("Planillas ser. Básicos?", letravalor));
                celdC23.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC23);
                //************************************

                //*************************************
                PdfPCell celdC24 = new PdfPCell(new Phrase(" ", letravalor));
                celdC24.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC24.BorderWidth = 1f;
                tBChec1.AddCell(celdC24);

                PdfPCell celdC25 = new PdfPCell(new Phrase("Demandas?", letravalor));
                celdC25.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC25);

                PdfPCell celdC26 = new PdfPCell(new Phrase(" ", letravalor));
                celdC26.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC26.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC26.BorderWidth = 1f;
                tBChec1.AddCell(celdC26);

                PdfPCell celdC27 = new PdfPCell(new Phrase("Demandas?", letravalor));
                celdC27.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC27);
                //************************************

                //*************************************
                PdfPCell celdC28 = new PdfPCell(new Phrase(" ", letravalor));
                celdC28.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC28.BorderWidth = 1f;
                tBChec1.AddCell(celdC28);

                PdfPCell celdC29 = new PdfPCell(new Phrase("Punto Georeferencial?", letravalor));
                celdC29.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC29);

                PdfPCell celdC30 = new PdfPCell(new Phrase(" ", letravalor));
                celdC30.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC30.BorderWidth = 1f;
                tBChec1.AddCell(celdC30);

                PdfPCell celdC31 = new PdfPCell(new Phrase("Punto Georeferencial?", letravalor));
                celdC31.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC31);
                //************************************

                //*************************************
                PdfPCell celdC32 = new PdfPCell(new Phrase(" ", letravalor));
                celdC32.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC32.BorderWidth = 1f;
                tBChec1.AddCell(celdC32);

                PdfPCell celdC33 = new PdfPCell(new Phrase("Excepción de crédito?", letravalor));
                celdC33.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC33);

                PdfPCell celdC34 = new PdfPCell(new Phrase(" ", letravalor));
                celdC34.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC34.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC34.BorderWidth = 1f;
                tBChec1.AddCell(celdC34);

                PdfPCell celdC35 = new PdfPCell(new Phrase("Excepción de crédito?", letravalor));
                celdC35.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC35);

                //*********************************
                PdfPCell celdC36 = new PdfPCell(new Phrase(" ", letravalor));
                celdC36.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC36.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC36.BorderWidth = 1f;
                tBChec1.AddCell(celdC36);

                PdfPCell celdC37 = new PdfPCell(new Phrase("Le dio a conocer los convenios que mantenemos con casas comerciales?", letravalor));
                celdC37.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC37);

                PdfPCell celdC38 = new PdfPCell(new Phrase(" ", letravalor));
                celdC38.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC38.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdC38.BorderWidth = 1f;
                tBChec1.AddCell(celdC38);

                PdfPCell celdC39 = new PdfPCell(new Phrase("Le dio a conocer los convenios que mantenemos con casas comerciales?", letravalor));
                celdC39.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChec1.AddCell(celdC39);

                Doc.Add(tBChec1);
                //************************************
                Chunk cCONes = new Chunk
                                 ("\n"
                                , FontFactory.GetFont("Verdana", 9, Font.NORMAL));
                Paragraph pCONes = new Paragraph();
                pCONes.Alignment = Element.ALIGN_LEFT;
                pCONes.Add(cCONes);
                Doc.Add(pCONes);
                //**********************CONYUGE*********************+
                PdfPTable tBChecCon = new PdfPTable(2);
                tBChecCon.WidthPercentage = 90;
                tBChecCon.TotalWidth = page.Width - 90;
                tBChecCon.HorizontalAlignment = 1;
                float[] widthstChecCon = new float[] { .3f, .3f };
                tBChec.SetWidths(widthstChecCon);
                tBChecT.SpacingBefore = 80f;
                tBChecT.SpacingAfter = 80f;

                PdfPTable tBChecCon1 = new PdfPTable(4);
                tBChecCon1.WidthPercentage = 90;
                tBChecCon1.TotalWidth = page.Width - 90;
                tBChecCon1.HorizontalAlignment = 1;
                //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
                float[] widthstChecCon1 = new float[] { .02f, .3f, .02f, .3f };
                tBChecCon1.SetWidths(widthstChecCon1);

                PdfPCell celdCON1 = new PdfPCell(new Phrase("CONYUGE", letraTitulos));
                celdCON1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon.AddCell(celdCON1);

                PdfPCell celdCON2 = new PdfPCell(new Phrase("CONYUGE", letraTitulos));
                celdCON2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCON2.Colspan = 2;
                tBChecCon.AddCell(celdCON2);

                Doc.Add(tBChecCon);

                //**************************************************** 
                PdfPCell celdCON3 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON3.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON3.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON3);

                PdfPCell celdCON4 = new PdfPCell(new Phrase("Cédula y Cer. Votación?", letravalor));
                celdCON4.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON4);

                PdfPCell celdCON5 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON5.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON5.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON5);

                PdfPCell celdCON6 = new PdfPCell(new Phrase("Cédula y Cer. Votación?", letravalor));
                celdCON6.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON6);

                //*****************************

                PdfPCell celdCON7 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON7.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON7);

                PdfPCell celdCON8 = new PdfPCell(new Phrase("Central de Riesgo?", letravalor));
                celdCON8.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON8);

                PdfPCell celdCON9 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON9.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON9.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON9);

                PdfPCell celdCON10 = new PdfPCell(new Phrase("Central de Riesgo?", letravalor));
                celdCON10.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCON10.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdCON10.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdCON10.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                celdCON10.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                tBChecCon1.AddCell(celdCON10);
                //********************************

                //***********************************
                PdfPCell celdCON11 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON11.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON11.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON11);

                PdfPCell celdCON12 = new PdfPCell(new Phrase("Ingresos?", letravalor));
                celdCON12.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON12);

                PdfPCell celdCON13 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON13.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON13.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON13);

                PdfPCell celdCON14 = new PdfPCell(new Phrase("Ingresos?", letravalor));
                celdCON14.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON14);

                //***********************************
                PdfPCell celdCON15 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON15.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON15.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON15);

                PdfPCell celdCON16 = new PdfPCell(new Phrase("Le ofreció otros servicios?", letravalor));
                celdCON16.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON16);

                PdfPCell celdCON17 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON17.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON17.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON17);

                PdfPCell celdCON18 = new PdfPCell(new Phrase("Le ofreció otros servicios?", letravalor));
                celdCON18.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON18);

                //*********************************
                PdfPCell celdCON19 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON19.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON19.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON19.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON19);

                PdfPCell celdCON20 = new PdfPCell(new Phrase("Le dio a conocer los convenios que mantenemos con casas comerciales?", letravalor));
                celdCON20.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON20);

                PdfPCell celdCON21 = new PdfPCell(new Phrase(" ", letravalor));
                celdCON21.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON21.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdCON21.BorderWidth = 1f;
                tBChecCon1.AddCell(celdCON21);

                PdfPCell celdCON22 = new PdfPCell(new Phrase("Le dio a conocer los convenios que mantenemos con casas comerciales?", letravalor));
                celdCON22.HorizontalAlignment = Element.ALIGN_LEFT;
                celdCON22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tBChecCon1.AddCell(celdCON22);


                Doc.Add(tBChecCon1);
                //**************************************

                //************************************
                Chunk cOfi0 = new Chunk("\n" + "DECLARACIÓN DE OFICIAL DE CRÉDITO:", FontFactory.GetFont("Verdana", 10, Font.BOLD));
                Paragraph pOfi0 = new Paragraph();
                pOfi0.Alignment = Element.ALIGN_LEFT;
                pOfi0.Add(cOfi0);
                Doc.Add(pOfi0);

                Chunk cOfi = new Chunk("" + "Declaro bajo juramento que el presente crédito cumple con las políticas y normativa interna para la conseción del crédito," +
                "mismo que responde a un análisis técnico y responsable , por lo que recomiendo la aprobación del mismo, de no ser así me someto a lo que determinan las leyes civiles y penales vigentes de la República del Ecuador.\n\n\n\n", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
                Paragraph pOfi = new Paragraph();
                pOfi.Alignment = Element.ALIGN_JUSTIFIED;
                pOfi.Add(cOfi);
                Doc.Add(pOfi);

                PdfPTable tfrmasUsr = new PdfPTable(2);
                tfrmasUsr.WidthPercentage = 100;
                tfrmasUsr.HorizontalAlignment = 0;
                float[] widthstfrmasUsr = new float[] { .4f, .4f };
                tfrmasUsr.SetWidths(widthstfrmasUsr);

                PdfPCell celdFirUsr = new PdfPCell(new Phrase("     Nombre : " + "PROCESOS AUTOMATIOS" + "\n"
                + "     Cargo    :  " + "POR DEFINIR", letravalor));
                celdFirUsr.HorizontalAlignment = Element.ALIGN_LEFT;
                celdFirUsr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tfrmasUsr.AddCell(celdFirUsr);

                PdfPCell celdFirUsr1 = new PdfPCell(new Phrase("     Nombre : " + dtJefeAge.Tables[0].Rows[0]["nombre"].ToString() + "\n"
                + "     Cargo    :  " + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n\n\n", letravalor));
                celdFirUsr1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdFirUsr1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tfrmasUsr.AddCell(celdFirUsr1);

                PdfPCell celdFirUsr2 = new PdfPCell(new Phrase("     -------------------------------------------------\n"
                + "                              firma", letravalor));
                celdFirUsr2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdFirUsr2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tfrmasUsr.AddCell(celdFirUsr2);

                PdfPCell celdFirUsr3 = new PdfPCell(new Phrase("     -------------------------------------------------\n"
                + "                              firma", letravalor));
                celdFirUsr3.HorizontalAlignment = Element.ALIGN_LEFT;
                celdFirUsr3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tfrmasUsr.AddCell(celdFirUsr3);

                Doc.Add(tfrmasUsr);



                Chunk cOfi3 = new Chunk("\n" + "Dictamen de la comisión de crédito" + "\n" +
                   "", FontFactory.GetFont("Verdana", 9, Font.BOLD));
                Paragraph pOfi3 = new Paragraph();
                pOfi3.Alignment = Element.ALIGN_LEFT;
                pOfi3.Add(cOfi3);
                Doc.Add(pOfi3);

                Chunk cOfi4 = new Chunk("Monto aprobado:__________________________" + "\n" +
                                        "Aprobado: _______" + "\n" +
                                        "Negado: _______" + "\n" +
                                        "Acta Nro: _____________ ", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
                Paragraph pOfi4 = new Paragraph();
                pOfi4.Alignment = Element.ALIGN_LEFT;
                pOfi4.Add(cOfi4);
                Doc.Add(pOfi4);


                Chunk cOfi5 = new Chunk("\n" + "Observaciones" + "\n" +
                   "", FontFactory.GetFont("Verdana", 9, Font.BOLD));
                Paragraph pOfi5 = new Paragraph();
                pOfi5.Alignment = Element.ALIGN_LEFT;
                pOfi5.Add(cOfi5);
                Doc.Add(pOfi5);


                Chunk cOfi6 = new Chunk("" + "" +
                    "--------------------------------------------------------------------------------------------------------------------------------------------------------------------------" + "\n" +
                    "--------------------------------------------------------------------------------------------------------------------------------------------------------------------------" + "\n", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
                Paragraph pOfi6 = new Paragraph();
                pOfi6.Alignment = Element.ALIGN_LEFT;
                pOfi6.Add(cOfi6);
                Doc.Add(pOfi6);*/
                #endregion

                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
                //HtmlParser.Parse(Doc, xmlReader);

                Doc.Close();
                string path = fic;

                sRutaSolicitud = path;
            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = ex + "";
                sRespuesta.TipoError = "Exception : SOLICITUD";
                return;
            }
        }

        private void ImprimeTablaCreditoPDF(string sDestinoEconomico, string sNombreSocio, string sNumeroCredito, string sCodigoProducto, string sCodigoSocio, string sTipoGarantia, string sCodProdGarantia, out string sRutaTablaAmortizacion, out string sOUTNombreSolicitud, out clsRespuestasJSON sRespuesta)
        {
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
            clsInformacionCredito clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            string sNomUsu, sCuantosCred, sPeriod, sCuenta, sCapitali, sError, sPVError, sDiasVista = ""; ;
            DataSet ds = null;
            DataSet d1 = null;
            DataSet tac = null;

            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";

            sRutaTablaAmortizacion = "";

            sOUTNombreSolicitud = "";

            string sFechaInicio = "";
            try
            {
                string sUnidad = "C";
                string sNombreDirectorio = "TablasCreditoLinea";

                string sNombreArchivo = "TablaAmortizacion_" + sNumeroCredito;
                sOUTNombreSolicitud = sNombreArchivo;
                string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;

                string fic = sRutaPrincipal + @"\" + sOUTNombreSolicitud + ".pdf";
                //string fic = r.pathTemp + @"temp\" + sNombreArchivo + ".pdf";

                Directory.CreateDirectory(sRutaPrincipal);
                File.Delete(fic);

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet diasVista = clsSoliCred.CargarDatosSql("select max(trunc(t.fecha)) - min(trunc(c.fecha_credito)) as dias_vista, min(trunc(t.fecha)) as fecha_inicio "
                                 + "from cred_tabla_amortiza_contratada t, cred_creditos c "
                                 + "where t.numero_credito = c.numero_credito "
                                 + "and   c.numero_credito = " + sNumeroCredito, out sError);
                if (sError.Length == 0)
                {
                    if (diasVista.Tables[0].Rows.Count != 0)
                    {
                        sDiasVista = diasVista.Tables[0].Rows[0]["dias_vista"].ToString().Trim();
                        sFechaInicio = Convert.ToDateTime(diasVista.Tables[0].Rows[0]["fecha_inicio"].ToString().Trim()).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        sDiasVista = "0";
                        sFechaInicio = "";
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS TABLA";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dti = clsSoliCred.DatosSocioImpPag(sCodigoSocio, sNumeroCredito, "1", out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : DATOS SOCIOS TABLA";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS SOCIOS TABLA";
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dsGar = clsSoliCred.DatosGarantesImpPag("1", sNumeroCredito, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.DescripcionError = sPVError;
                        sRespuesta.TipoError = "MENSAJE BD : DATOS GARANTES";
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.DescripcionError = sError;
                    sRespuesta.TipoError = "ERROR : DATOS GARANTES";
                    return;
                }

                string s = "";

                if (dti.Tables[0].Rows.Count != 0)
                {
                    s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
                }

                bool tieneConyuge = false;
                bool sFirmaConyuge = false;

                if (s.Equals("1") || s.Equals("5"))
                    tieneConyuge = true;

                if (dti.Tables[0].Rows.Count != 0)
                {
                    if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                        sFirmaConyuge = true;
                }

                try
                {
                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    ds = clsSoliCred.p_imp_liquidacion("1", sNumeroCredito, sCodigoSocio,
                                                                                      out sNomUsu, out sCuantosCred, out sPeriod,
                                                                                      out sCuenta, out sCapitali, out sError);
                    if (sError.Length != 0)
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sError;
                        sRespuesta.TipoError = "ERROR : DATOS GARANTES";
                        return;
                    }
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : DATOS GENERALES";
                    return;
                }

                try
                {
                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    d1 = clsSoliCred.CargarDatosSql("select DESCRIPCION from conf_productos WHERE CODIGO_PRODUCTO=" + ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString().Trim(), out sError);
                    if (sError.Length != 0)
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sError;
                        sRespuesta.TipoError = "ERROR : DATOS PRODUCTOS";
                        return;
                    }
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : DATOS PRODUCTO";
                    return;
                }

                try
                {
                    clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                    clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                    tac = clsSoliCred.CargarDatosSql("select sum(saldo) saldo, sum(capital) capital, sum(interes) interes, sum(pago) pago, sum(rubros) rubros, sum(total) total  from cred_tabla_amortiza_contratada  where numero_credito =" + sNumeroCredito, out sError);
                    if (sError.Length != 0)
                    {
                        sRespuesta.CodigoError = "1";
                        sRespuesta.DescripcionError = sError;
                        sRespuesta.TipoError = "ERROR : SUMA TABLA AMORTIZACIÓN";
                        return;
                    }
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : SUMA TABLA AMORTIZACIÓN";
                    return;
                }

                //********INICIO PDF*******
                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
                Doc.AddAuthor("Ricardo Velasteguí");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

                //Doc.SetMargins(40.0f, 20.0f, 140.0f, 70f);
                Doc.SetMargins(72.0f, 72.0f, 105.0f, 70.0f);

                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
                PDFFooter pdf = new PDFFooter();
                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));


                pdf.sRutaEncabezado = @"\Images\creditosSmart\headeramortizacion1.png";
                pdf.sRutaPiePagina = @"\Images\creditosSmart\footerdocumento1.png";

                writer.PageEvent = pdf;
                Doc.Open();

                PdfContentByte cb = writer.DirectContent;

                Chunk c91 = new Chunk
              ("\n\n", FontFactory.GetFont("TIMES", 10, Font.BOLD));
                Paragraph p91 = new Paragraph();
                p91.SpacingBefore = 02f;
                p91.Alignment = Element.ALIGN_LEFT;
                p91.Add(c91);
                Doc.Add(p91);


                //*****************DATOS EMPRESA**********************
                try
                {
                    Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letraTituloBlanco = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD, BaseColor.WHITE);

                    PdfPTable tcab = new PdfPTable(1);
                    tcab.WidthPercentage = 100;
                    tcab.TotalWidth = page.Width - 120;
                    tcab.HorizontalAlignment = 0;
                    float[] widthstcab = new float[] { .3f };
                    tcab.SetWidths(widthstcab);
                    tcab.SpacingBefore = 10f;

                    PdfPCell celd2 = new PdfPCell(new Phrase("DATOS DEL CRÉDITO", letraTituloBlanco));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.BackgroundColor = new BaseColor(36, 113, 163);
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                  

                    tcab.AddCell(celd2);

                    Doc.Add(tcab);
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : DATOS EMPRESA";
                    return;
                }
                //*****************FIN DATOS EMPRESA**********************


                //************************INFORMACION DATOS GENERALES*******************
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tcab1 = new PdfPTable(6);
                    tcab1.WidthPercentage = 100;
                    tcab1.TotalWidth = page.Width - 120;
                    tcab1.HorizontalAlignment = 0;
                    float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f, .2f, .3f };
                    tcab1.SetWidths(widthstcab1);
                    tcab1.SpacingBefore = 0f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("Pagaré a la orden No.: ", Subtitulos));
                    celd1.BorderColor = new BaseColor(225, 189, 58);
                    celd1.BackgroundColor = new BaseColor(225, 189, 58);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(sNumeroCredito, Subtitulos));
                    celd2.BorderColor = new BaseColor(225, 189, 58);
                    celd2.BackgroundColor = new BaseColor(225, 189, 58);
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Fecha Inicio: ", Subtitulos));
                    celd3.BorderColor = new BaseColor(225, 189, 58);
                    celd3.BackgroundColor = new BaseColor(225, 189, 58);
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["fecini"]).ToString("dd/MM/yyyy"), letras));//System.DateTime.Now.ToString("dd/MM/yyyy")
                    celd4.BorderColor = new BaseColor(225, 189, 58);
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4.BackgroundColor = new BaseColor(225, 189, 58);
                    celd4.Colspan = 3;
                    tcab1.AddCell(celd4);


                    //---------------------------------------------------

                    PdfPCell celd7 = new PdfPCell(new Phrase("Tasa Interés: ", Subtitulos));
                    celd7.BorderColor = new BaseColor(225, 189, 58);
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab1.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString().Trim() + "  %", letras));
                    celd8.BorderColor = new BaseColor(225, 189, 58);
                    celd8.BackgroundColor = new BaseColor(225, 189, 58);
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("Producto: ", Subtitulos));
                    celd9.BorderColor = new BaseColor(225, 189, 58);
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab1.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(d1.Tables[0].Rows[0][0].ToString().Trim(), letras));
                    celd10.BorderColor = new BaseColor(225, 189, 58);
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd10.Colspan = 3;
                    celd10.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab1.AddCell(celd10);

                    //----------------------------------------------------------

                    PdfPCell celd11 = new PdfPCell(new Phrase("Socio: ", Subtitulos));
                    celd11.BorderColor = new BaseColor(225, 189, 58);
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd11.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab1.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(sCodigoSocio, letras));
                    celd12.BorderColor = new BaseColor(225, 189, 58);
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab1.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase("Beneficiario: ", Subtitulos));
                    celd13.BorderColor = new BaseColor(225, 189, 58);
                    celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd13.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab1.AddCell(celd13);

                    PdfPCell celd14 = new PdfPCell(new Phrase(sNombreSocio, letras));
                    celd14.BorderColor = new BaseColor(225, 189, 58);
                    celd14.BackgroundColor = new BaseColor(225, 189, 58);
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.Colspan = 3;
                    tcab1.AddCell(celd14);

                    //----------------------------------------------------------

                    Doc.Add(tcab1);
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : INFORMACION DATOS GENRALES";
                    return;
                }
                //************************FIN INFORMACION DATOS GENERALES*******************


                //************************TITULO DATOS CREDITO*******************
                try
                {
                    Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                    Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

                    PdfPTable tcab1 = new PdfPTable(2);
                    tcab1.WidthPercentage = 100;
                    tcab1.TotalWidth = page.Width - 120;
                    tcab1.LockedWidth = true;
                    tcab1.HorizontalAlignment = 0;
                    float[] widthstcab1 = new float[] { .5f, .1f };
                    tcab1.SetWidths(widthstcab1);

                    PdfPCell cellcab6 = new PdfPCell(new Phrase("\n\n\nDATOS DEL CRÉDITO", letraTabla));
                    cellcab6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellcab6.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellcab6a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                    cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                    cellcab6a.HorizontalAlignment = Element.ALIGN_LEFT;
                    //tcab1.AddCell(cellcab6a);

                    //Doc.Add(tcab1);

                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : SUBTITULO 2";
                    return;
                }
                //************************FIN TITULO DATOS CREDITO*******************


                //***************************INFORMACION DATOS CREDITO*****************
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tcab2 = new PdfPTable(6);
                    tcab2.WidthPercentage = 100;
                    tcab2.TotalWidth = page.Width - 120;
                    tcab2.HorizontalAlignment = 0;
                    float[] widthstcab2 = new float[] { .3f, .2f, .2f, .2f, .2f, .3f };
                    tcab2.SetWidths(widthstcab2);
                    //tcab2.SpacingBefore = 10f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("Días Plazo : ", Subtitulos));
                    celd1.BorderColor = new BaseColor(225, 189, 58);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd1);

                    //PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUM_CUOTAS"].ToString().Trim(), letras));
                    PdfPCell celd2 = new PdfPCell(new Phrase(sDiasVista, letras));
                    celd2.BorderColor = new BaseColor(225, 189, 58);
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Periodicidad: ", Subtitulos));
                    celd3.BorderColor = new BaseColor(225, 189, 58);
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd3.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(sPeriod + " ( " + ds.Tables[0].Rows[0]["NUM_CUOTAS"].ToString().Trim() + " )", letras));
                    celd4.BorderColor = new BaseColor(225, 189, 58);
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4.BackgroundColor = new BaseColor(225, 189, 58);
                    celd4.Colspan = 3;
                    tcab2.AddCell(celd4);

                    //------------------------------------------------------------

                    PdfPCell celd5 = new PdfPCell(new Phrase("Monto Solicitado: ", Subtitulos));
                    celd5.BorderColor = new BaseColor(225, 189, 58);
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MONTO_ACREDITADO"].ToString().Trim(), letras));
                    celd6.BorderColor = new BaseColor(225, 189, 58);
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd6.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase("P. Gracia: ", Subtitulos));
                    celd7.BorderColor = new BaseColor(225, 189, 58);
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["PER_GRACIA"].ToString().Trim(), letras));
                    celd8.BorderColor = new BaseColor(225, 189, 58);
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.Colspan = 3;
                    celd8.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd8);

                    PdfPCell celd8a = new PdfPCell(new Phrase("Destino: ", Subtitulos));//Producto:
                    celd8a.BorderColor = new BaseColor(225, 189, 58);
                    celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8a.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd8a);

                    PdfPCell celd8b = new PdfPCell(new Phrase(sDestinoEconomico, letras));//d1.Tables[0].Rows[0][0].ToString().Trim()
                    celd8b.BorderColor = new BaseColor(225, 189, 58);
                    celd8b.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8b.Colspan = 5;
                    celd8b.BackgroundColor = new BaseColor(225, 189, 58);
                    tcab2.AddCell(celd8b);


                    Doc.Add(tcab2);
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : INFORMACIÓN DATOS CRCÉDITO";
                    return;
                }
                //***************************FIN INFORMACION DATOS CREDITO*****************


                //*****************************INFORMACION ADICIONAL**************************
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tcab3 = new PdfPTable(1);
                    tcab3.WidthPercentage = 100;
                    tcab3.TotalWidth = page.Width - 120;
                    tcab3.HorizontalAlignment = 0;
                    float[] widthstcab3 = new float[] { .3f };
                    tcab3.SetWidths(widthstcab3);
                    tcab3.SpacingBefore = 02f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("\n* Certifico y declaro que los fondos recibidos de la Cooperativa, son lícitos y no serán utilizados en actividades ilícitas o tipificadas en la ley, eximiendo a la Cooperativa CREA, de cualquier responsabilidad. ", letras));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab3.AddCell(celd1);

                    Doc.Add(tcab3);
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : INFORMACIÓN";
                    return;
                }
                //*****************************FIN INFORMACION ADICIONAL**************************


                Chunk c01 = new Chunk
               ("\n", FontFactory.GetFont("TIMES", 8, Font.BOLD));
                Paragraph p01 = new Paragraph();
                p01.SpacingBefore = 02f;
                p01.Alignment = Element.ALIGN_LEFT;
                p01.Add(c01);
                Doc.Add(p01);


                //****************************TABLA DE AMORTIAZACIÓN ETIQUETAS************************
                try
                {
                    Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                    PdfPTable tDetTab = new PdfPTable(9);
                    tDetTab.WidthPercentage = 100;
                    tDetTab.TotalWidth = page.Width - 120;
                    tDetTab.HorizontalAlignment = 0;
                    float[] widthstDetTab = new float[] { .06f, .13f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tDetTab.SetWidths(widthstDetTab);

                    Font letraTituloBlanco = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD, BaseColor.WHITE);

                    PdfPCell celd0 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN", letraTituloBlanco));
                    celd0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd0.BackgroundColor = new BaseColor(36, 113, 163);
                    celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd0.Colspan = 9;
                    tDetTab.AddCell(celd0);

                    //-------------------------------------------

                    PdfPCell celd1 = new PdfPCell(new Phrase("Nro.", letraTituloBlanco));
                    celd1.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd1);

                    PdfPCell celd1a = new PdfPCell(new Phrase("Vencimiento", letraTituloBlanco));
                    celd1a.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd1a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd1a);

                    PdfPCell celd2 = new PdfPCell(new Phrase("Fecha de Pago", letraTituloBlanco));
                    celd2.BackgroundColor = new BaseColor(36, 113, 163);
                    celd2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Saldo del Capital", letraTituloBlanco));
                    celd3.BackgroundColor = new BaseColor(36, 113, 163);
                    celd3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase("Abono Capital", letraTituloBlanco));
                    celd4.BackgroundColor = new BaseColor(36, 113, 163);
                    celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Interés", letraTituloBlanco));
                    celd5.BackgroundColor = new BaseColor(36, 113, 163);
                    celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase("Pago", letraTituloBlanco));
                    celd6.BackgroundColor = new BaseColor(36, 113, 163);
                    celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase("Rubros", letraTituloBlanco));
                    celd7.BackgroundColor = new BaseColor(36, 113, 163);
                    celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase("Cuota", letraTituloBlanco));
                    celd8.BackgroundColor = new BaseColor(36, 113, 163);
                    celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetTab.AddCell(celd8);

                    Doc.Add(tDetTab);
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : TABLA DE AMORTIZACIÓN";
                    return;
                }
                //****************************FIN TABLA DE AMORTIAZACIÓN************************


                PdfPTable tRecuadro = new PdfPTable(1);
                tRecuadro.WidthPercentage = 100;
                tRecuadro.TotalWidth = page.Width - 90;
                float[] widthstRecuadro = new float[] { .4f, };
                tRecuadro.SetWidths(widthstRecuadro);

                //**********************************INFORMACION DETALLE PAGO PROVEEDORES****************************
                try
                {
                    Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                    Font LetraTotales = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                    PdfPTable tDetInfo = new PdfPTable(9);
                    tDetInfo.WidthPercentage = 100;
                    tDetInfo.TotalWidth = page.Width - 120;
                    tDetInfo.HorizontalAlignment = 0;
                    float[] widthstDetInfo = new float[] { .06f, .13f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tDetInfo.SetWidths(widthstDetInfo);

                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        PdfPCell celd1 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["ORDEN"].ToString().Trim(), LetraContenido));
                        celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd1);

                        PdfPCell celd1a = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["DIAS_VISTA"].ToString().Trim(), LetraContenido));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd1a);

                        PdfPCell celd2 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA"].ToString().Trim()).ToShortDateString(), LetraContenido));
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetInfo.AddCell(celd2);

                        PdfPCell celd3 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["SALDO"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                        celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd3);

                        PdfPCell celd4 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["CAPITAL"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                        celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd4);

                        PdfPCell celd5 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["INTERES"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                        celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd5);

                        PdfPCell celd6 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["PAGO"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                        celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd6);

                        PdfPCell celd7 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["RUBROS"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                        celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd7);

                        PdfPCell celd8 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["TOTAL"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                        celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tDetInfo.AddCell(celd8);
                    }

                    PdfPCell celdTotal = new PdfPCell(new Phrase("\n" + "TOTALES   ==>>", LetraTotales));
                    celdTotal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdTotal.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdTotal.Colspan = 4;
                    tDetInfo.AddCell(celdTotal);

                    PdfPCell celd9 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["CAPITAL"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["INTERES"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["PAGO"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["RUBROS"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["TOTAL"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                    celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd13);

                    PdfPCell celda = new PdfPCell((tDetInfo));
                    celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda.HorizontalAlignment = Element.ALIGN_CENTER;
                    celda.BorderWidth = 1f;
                    tRecuadro.AddCell(celda);

                    Doc.Add(tRecuadro);

                }
                catch (Exception ex)
                {
                    Doc.Close();
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : DETALLE DATOS PAGO PROVEEDORES";
                    return;
                }


                Font letras1 = FontFactory.GetFont(FontFactory.TIMES, 12, Font.NORMAL);

                PdfPTable tLeyenda = new PdfPTable(3);
                tLeyenda.WidthPercentage = 100;
                tLeyenda.TotalWidth = page.Width - 120;
                tLeyenda.HorizontalAlignment = 0;
                float[] widthstLeyen = new float[] { .3f, .3f, .3f };
                tLeyenda.SetWidths(widthstLeyen);
                //tLeyenda.SpacingBefore = 01f;



                PdfPCell celdLeyen = new PdfPCell(new Phrase("De conformidad con lo previsto en la Ley de Comercio Electrónico, Firmas y Mensajes de Datos, autorizo y doy expresamente mi consentimiento a fin de que los documentos de crédito generados puedan ser (des) materializados en cualquier momento a elección del acreedor, para el uso que estime conveniente.\n\n", letras1));
                celdLeyen.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdLeyen.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdLeyen.Colspan = 3;
                tLeyenda.AddCell(celdLeyen);

                //**********************************FIN INFORMACION DETALLE PAGO PROVEEDORES****************************

                Chunk c0F = new Chunk
              ("\n\n\n", FontFactory.GetFont("TIMES", 12, Font.BOLD));
                Paragraph p0F = new Paragraph();
                p0F.SpacingBefore = 02f;
                p0F.Alignment = Element.ALIGN_LEFT;
                p0F.Add(c0F);
                Doc.Add(p0F);

                //*****************************FIRMAS 2**************************
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tFirmas = new PdfPTable(4);
                    tFirmas.WidthPercentage = 100;
                    tFirmas.TotalWidth = page.Width - 120;
                    tFirmas.HorizontalAlignment = 0;
                    float[] widthstFirm = new float[] { .2f, .2f, .2f, .2f };
                    tFirmas.SetWidths(widthstFirm);

                    PdfPTable tFirmas2 = new PdfPTable(4);
                    tFirmas2.WidthPercentage = 100;
                    tFirmas2.TotalWidth = page.Width - 120;
                    tFirmas2.HorizontalAlignment = 0;
                    float[] widthstFirm2 = new float[] { .2f, .2f, .2f, .2f };
                    tFirmas2.SetWidths(widthstFirm2);

                    PdfPTable tFirmas3 = new PdfPTable(4);
                    tFirmas3.WidthPercentage = 100;
                    tFirmas3.TotalWidth = page.Width - 120;
                    tFirmas3.HorizontalAlignment = 0;
                    float[] widthstFirm3 = new float[] { .2f, .2f, .2f, .2f };
                    tFirmas3.SetWidths(widthstFirm3);



                    ///**********************  firmas socios ************
                    if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("DEUDOR : " + sNombreSocio + "", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 2;
                        tFirmas.AddCell(celd1a);

                        PdfPCell celd2a = new PdfPCell(new Phrase("CÓNYUGE : "
                        + dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " "
                                       + dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " "
                                       + dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim() + "", letras));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 2;
                        tFirmas.AddCell(celd2a);

                    }
                    else
                    {



                        PdfPCell celd1a = new PdfPCell(new Phrase("DEUDOR : " + sNombreSocio + "", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 3;
                        //tFirmas.AddCell(celd1a);

                        //Get the current Y value
                        float curY = writer.GetVerticalPosition(false);
                        PdfPCell tCell = new PdfPCell(tLeyenda);
                        float tHeight = tCell.Height;

                        PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                        signField1.FieldName = "FirmaDigital1";
                        signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                        signField1.SetPage();

                        curY = tCell.Top;
                        signField1.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);


                        /*PdfAppearance tp1 = PdfAppearance.CreateAppearance(writer, 72, 48);
                        tp1.SetColorStroke(BaseColor.BLUE);
                        tp1.SetColorFill(BaseColor.LIGHT_GRAY);
                        tp1.Rectangle(0.5f, 0.5f, 71.5f, 47.5f);
                        tp1.FillStroke();
                        tp1.SetColorFill(BaseColor.BLUE);
                        ColumnText.ShowTextAligned(tp1, Element.ALIGN_CENTER, new Phrase("FIRME AQUI"), 36, 24, 25);
                        signField1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, tp1);
                        */

                        //writer.AddAnnotation(signField1);

                        PdfPCell cell = new PdfPCell();

                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        FieldPositioningEvents fieldPositioningEvents = new FieldPositioningEvents(writer, signField1);
                        cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        cell.CellEvent=fieldPositioningEvents;
                        cell.FixedHeight = 40f;
                        cell.Border = Rectangle.NO_BORDER;

                        tLeyenda.AddCell(cell);


                        //Celda1 vacía 1
                        PdfPCell cell_pv1 = new PdfPCell(new Phrase("                  ", letras));
                        cell_pv1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        cell_pv1.Border = Rectangle.NO_BORDER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        tLeyenda.AddCell(cell_pv1);

                        //Celda1 vacía 2
                        PdfPCell cell_pv2 = new PdfPCell(new Phrase("                  ", letras));
                        cell_pv2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        cell_pv2.Border = Rectangle.NO_BORDER;
                        // This is the event attached to the cell that tells the writer to fill the field with the signature data
                        tLeyenda.AddCell(cell_pv2);


                        tLeyenda.AddCell(celd1a);

                    }

                    Doc.Add(tLeyenda);

                    //Doc.Add(tFirmas);

                    ///************************************************************************//                    
                }
                catch (Exception ex)
                {
                    sRespuesta.CodigoError = "3";
                    sRespuesta.DescripcionError = ex + "";
                    sRespuesta.TipoError = "Exception : FIRMAS 2";
                    return;
                }
                //*****************************FIN FIRMAS 2**************************

                Doc.Close();
                string path = fic;

                sRutaTablaAmortizacion = path;
            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.DescripcionError = ex + "";
                sRespuesta.TipoError = "Exception : IMPRIMIR TABLA";
                return;
            }
        }


        private void ImprimeAutorizacion(string sNumeroCredito, string sCodigoSocio, string sCodigoProducto, string sCedula, string sTipoGarantia, string sCodProdGarantia, out string sRutaAutorizacion, out string sOUTNombreAutorizacion, out clsRespuestasJSON sRespuesta)
        {
            string sPV_Error = "", sError = "";
            sRutaAutorizacion = "";
            sRespuesta = new clsRespuestasJSON();
            sRespuesta.CodigoError = "0";
            sRespuesta.DescripcionError = "";
            sRespuesta.TipoError = "";

            sOUTNombreAutorizacion = "";

            try
            {
                clsTexto t = new clsTexto();

                string sUnidad = "C";
                string sNombreDirectorio = "AutorizacionesCreditoLinea";

                string sNombreArchivo = "Autorizacion_" + sNumeroCredito;
                sOUTNombreAutorizacion = sNombreArchivo;
                string sRutaPrincipal = sUnidad + @":\" + sNombreDirectorio;

                string fic = sRutaPrincipal + @"\" + sNombreArchivo + ".pdf";

                Directory.CreateDirectory(sRutaPrincipal);
                File.Delete(fic);

                sOUTNombreAutorizacion = sNombreArchivo;

                r2d2 rRuta = new r2d2();

                string sCantletr = "";

                StringWriter sw = new StringWriter();
                string html = sw.ToString();

                Document Doc = new Document(iTextSharp.text.PageSize.A4);

                Doc.AddAuthor("Ricardo Velasteguí");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

                //Estos valores dimensionan el margen de la pagina
                //Doc.SetMargins(20.0f, 20.0f, 140.0f, 70f);
                //Doc.SetMargins(40.0f, 20.0f, 90.0f, 50.0f);
                Doc.SetMargins(72.0f, 72.0f, 105.0f, 60.0f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
                PDFFooter pdf = new PDFFooter();
                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
                pdf.sRutaEncabezado = @"\Images\creditosSmart\headerautorizacion1.png";
                pdf.sRutaPiePagina = @"\Images\creditosSmart\footerdocumento1.png";
                writer.PageEvent = pdf;

                Doc.Open();

                BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
                Font letraNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL, BaseColor.BLACK);
                Font letraNegrita = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font letravalorblanco = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD, BaseColor.WHITE);

                PdfPTable tcAut = new PdfPTable(2);
                tcAut.WidthPercentage = 100;
                tcAut.TotalWidth = page.Width - 90;
                tcAut.HorizontalAlignment = 0;
                float[] widthstcAut = new float[] { .3f, .3f };
                tcAut.SetWidths(widthstcAut);

                string Mensaje;
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                DataSet dt1 = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosP_RECUPERA_SOCIOS(sCodigoSocio, "1", out Mensaje, out sError);
                if(sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : DATOS SOCIO";
                    sRespuesta.DescripcionError = sError;
                    return;
                }

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                //DataSet at = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("SELECT (SELECT SYSDATE FROM DUAL)AS FECHA,(SELECT MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT ||' '||MCLI_NOMBRES FROM SOCIOS WHERE CODIGO_SOCIO=C.CODIGO_SOCIO) AS NOMBRE_SOCIO," +
                //                                                           "(SELECT NOMBRE FROM SIFV_EMPRESAS WHERE CODIGO_EMPRESA=C.CODIGO_EMPRESA) AS EMPRESA," +
                //                                                           "nvl((SELECT VALOR_ACREDITA FROM CRED_CTAS_ACREDITA_CREDITO WHERE NUMERO_CREDITO=C.NUMERO_CREDITO AND CODIGO_PRODUCTO=2  AND CODIGO_ACT_FINANCIERA=1 AND CODIGO_EMPRESA=C.CODIGO_EMPRESA),0) AS APORTACION," +
                //                                                                  "nvl((SELECT VALOR_ACREDITA FROM CRED_CTAS_ACREDITA_CREDITO WHERE NUMERO_CREDITO=C.NUMERO_CREDITO AND CODIGO_PRODUCTO=4 AND CODIGO_ACT_FINANCIERA=1 AND CODIGO_EMPRESA=C.CODIGO_EMPRESA),0) AS ENCAJE," +
                //                                                                 "nvl((SELECT SUM(VALOR_TOT) FROM CRED_RUBROS_CREDITO " +
                //                                                                   "WHERE NUMERO_CREDITO=C.NUMERO_CREDITO " +
                //                                                                   "AND CODIGO_OT_RUB_AD IN (1,2)),0) AS SEG_VIDA_DESGR," +
                //                                                                 "CANT_SOLI AS MONTO_ACREDITADO,CODIGO_SOCIO, trunc(c.fecha_Credito) fecha_Credito  " +
                //                                                          "FROM CRED_CREDITOS C " +
                //                                                          "WHERE NUMERO_CREDITO=" + sNumeroCredito +
                //                                                          "AND CODIGO_EMPRESA=1", out sError);
                DataSet at = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("SELECT (SELECT SYSDATE FROM DUAL)AS FECHA,(SELECT vs.NOMBRES_SOCIO FROM v_datos_socios vs WHERE vs.CODIGO_SOCIO=C.CODIGO_SOCIO) AS NOMBRE_SOCIO," +
                                                                            "(SELECT NOMBRE FROM SIFV_EMPRESAS WHERE CODIGO_EMPRESA=C.CODIGO_EMPRESA) AS EMPRESA," +
                                                                            "nvl((SELECT VALOR_ACREDITA FROM CRED_CTAS_ACREDITA_CREDITO WHERE NUMERO_CREDITO=C.NUMERO_CREDITO AND CODIGO_PRODUCTO=2  AND CODIGO_ACT_FINANCIERA=1 AND CODIGO_EMPRESA=C.CODIGO_EMPRESA),0) AS APORTACION," +
                                                                                    "nvl((SELECT VALOR_ACREDITA FROM CRED_CTAS_ACREDITA_CREDITO WHERE NUMERO_CREDITO=C.NUMERO_CREDITO AND CODIGO_PRODUCTO=4 AND CODIGO_ACT_FINANCIERA=1 AND CODIGO_EMPRESA=C.CODIGO_EMPRESA),0) AS ENCAJE," +
                                                                                    "nvl((SELECT SUM(VALOR_TOT) FROM CRED_RUBROS_CREDITO " +
                                                                                    "WHERE NUMERO_CREDITO=C.NUMERO_CREDITO " +
                                                                                    "AND CODIGO_OT_RUB_AD IN (1,2)),0) AS SEG_VIDA_DESGR," +
                                                                                    "CANT_SOLI AS MONTO_ACREDITADO,CODIGO_SOCIO, trunc(c.fecha_Credito) fecha_Credito  " +
                                                                            "FROM CRED_CREDITOS C " +
                                                                            "WHERE NUMERO_CREDITO=" + sNumeroCredito +
                                                                            "AND CODIGO_EMPRESA=1", out sError);

                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : DATOS AUTORIZACIÓN";
                    sRespuesta.DescripcionError = sError;
                    return;
                }


                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                DataSet at1 = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).CargarDatosSql("select valor_tot from cred_rubros_credito where codigo_ot_rub_ad=1 and valor_porc='P' and numero_credito=" + sNumeroCredito, out sError);
                if (sError.Length != 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : VALOR RUBROS";
                    sRespuesta.DescripcionError = sError;
                    return;
                }

                // Cambio urgente en el documento de AUTORIZACION de crédito SMART  1% de aporte institucional  CREDITOS SMART CON RESPALDO DE DPF y el 3% para los créditos SMART
                string sAporteInstitucional = "3";
                /*if (sTipoGarantia == "04")
                {
                    sAporteInstitucional = "1";
                }*/
              
                string sCuenNumeroCta0 = "";

                /////////////////////////// REPORTE COOP. CREA  IMPRESION DE AUTORIZACIÓN ///////////////////////////////

                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                DataSet dsCS = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).DatosCuentasSocios("1", sNumeroCredito, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sRespuesta.CodigoError = "2";
                        sRespuesta.TipoError = "MENSAJE BD : CUENTAS";
                        sRespuesta.DescripcionError = sPV_Error;
                        return;
                    }
                }
                else
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : CUENTAS";
                    sRespuesta.DescripcionError = sError;
                    return;
                }
                for (int i = 0; i < dsCS.Tables[0].Rows.Count; i++)
                {
                    if (dsCS.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == "1")
                    {
                        sCuenNumeroCta0 = dsCS.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                    }
                }

                //// Verificacion seguroDesgravamen
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                bool tieneSeguroDesgravamen = (new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2])).TieneSeguroDesgravamen(sCodigoSocio, out sError);
                if(!string.IsNullOrWhiteSpace(sError))
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR : SEGURO DESGRAVAMEN";
                    sRespuesta.DescripcionError = "No se pudo verificar seguro desgravamen: " + sError;
                    return;
                }

                iTextSharp.text.Chunk numdoc = new iTextSharp.text.Chunk
               ("N° de crédito " + sNumeroCredito
                 + "\n\n\n\n", iTextSharp.text.FontFactory.GetFont("Times", 12,Font.BOLD));

                iTextSharp.text.Paragraph p0 = new iTextSharp.text.Paragraph();
                p0.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p0.Font.IsBold();
                p0.Add(numdoc);

                Doc.Add(p0);

                //Se comenta por cambio de diseño

                /*PdfPCell c1 = new PdfPCell(new Phrase("\n\n\n\n\n", letraNormal));
                c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c1.HorizontalAlignment = Element.ALIGN_CENTER;
                c1.Colspan = 2;
                tcAut.AddCell(c1);                */

                PdfPCell c2 = new PdfPCell(new Phrase("Ing. Patricio Barzallo \n"
                + "Gerente General de Cooperativa de Ahorro y Crédito CREA.\n\n\n\n", letraNormal));
                c2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c2.HorizontalAlignment = Element.ALIGN_LEFT;
                c2.Colspan = 2;
                tcAut.AddCell(c2);


                string sTipoIdentificacion = "";
                sTipoIdentificacion = dt1.Tables[0].Rows[0]["codigo_identificacion"].ToString().Trim();
                string captionSoc;
                if (sTipoIdentificacion == "P")
                {
                    captionSoc = "pasaporte";
                }
                else
                {
                    captionSoc = "cédula de ciudadanía";
                }


                PdfPCell c3 = new PdfPCell(new Phrase("Yo, " + at.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString() + ", con " + captionSoc + " número " + sCedula
                + " en calidad de titular de la cuenta de ahorros número " + sCuenNumeroCta0 + ", por medio del presente documento de forma libre y voluntaria autorizo y acepto las condiciones de acreditación, "
                + "débitos y contribuciones establecidos por la Cooperativa de Ahorro y Crédito CREA, por lo que, expreso mi consentimiento para que se proceda con el "
                + "débito automático de mi cuenta de ahorros los siguientes valores: \n\n\n\n", letraNormal));
                c3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                c3.Colspan = 2;
                tcAut.AddCell(c3);

                PdfPCell c4 = new PdfPCell(new Phrase("Monto Acreditado : ", letraNormal));
                c4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut.AddCell(c4);

                PdfPCell c5 = new PdfPCell(new Phrase(" $ " + Convert.ToDecimal(at.Tables[0].Rows[0]["MONTO_ACREDITADO"].ToString()).ToString("###,###.00") + "\n\n\n\n", letraNormal));
                c5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c5.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut.AddCell(c5);


                PdfPCell c6 = new PdfPCell(new Phrase("Débitos y contribuciones : \n\n\n\n", letraNormal));
                c6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c6.HorizontalAlignment = Element.ALIGN_LEFT;
                c6.Colspan = 2;
                tcAut.AddCell(c6);

                Doc.Add(tcAut);

                PdfPTable tcAut1 = new PdfPTable(2);
                tcAut1.WidthPercentage = 100;
                tcAut1.TotalWidth = page.Width - 90;
                tcAut1.HorizontalAlignment = 0;
                float[] widthstcAut1 = new float[] { .03f, .6f };
                tcAut1.SetWidths(widthstcAut1);

                /*PdfPCell c7 = new PdfPCell(new Phrase("1.", letraNormal));
                c7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut1.AddCell(c7);

                PdfPCell c8 = new PdfPCell(new Phrase("Asistencia Social (0,15%)              ", letraNormal));
                c8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c8.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut1.AddCell(c8);*/

                /*if (at1.Tables[0].Rows.Count != 0)
                {
                    if (at1.Tables[0].Rows[0]["valor_tot"].ToString().Length != 0)
                    {
                        PdfPCell c8 = new PdfPCell(new Phrase("Asistencia Social  ( 0,15% )                                                                  $ " + Convert.ToDecimal(at1.Tables[0].Rows[0]["valor_tot"].ToString()).ToString("###,##0.00"), letraNormal));
                        c8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        c8.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcAut1.AddCell(c8);
                    }
                    else
                    {
                        PdfPCell c8 = new PdfPCell(new Phrase("Asistencia Social (0,15%)              ", letraNormal));
                        c8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        c8.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcAut1.AddCell(c8);
                    }
                }*/

                PdfPCell c9 = new PdfPCell(new Phrase("1.", letraNegrita));
                c9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c9.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut1.AddCell(c9);

                PdfPCell c10 = new PdfPCell(new Phrase("Aporto voluntariamente el "+ sAporteInstitucional + "% del valor de este crédito para que se destine a fortalecer el Fondo Irrepartible de Reserva Legal de la Cooperativa "
                + "de Ahorro y Crédito CREA, conforme lo dispuesto por la Junta de Política y Regulación Monetaria y Financiera.\n\n", letraNormal));
                c10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcAut1.AddCell(c10);

                PdfPCell c11 = new PdfPCell(new Phrase("2.", letraNegrita));
                c11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c11.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut1.AddCell(c11);

                if (sTipoGarantia == "" || sCodProdGarantia == "7")
                {
                    PdfPCell c12;

                    if (tieneSeguroDesgravamen)
                    {
                        c12 = new PdfPCell(new Phrase("Aporto el 0,55% por mil mensual del saldo insoluto del capital para el seguro de desgravamen, el cual será debitado mensualmente en las cuotas "
                        + "de este crédito. Conozco y acepto que en caso de superar los 90 días consecutivos de atraso en el pago del crédito perderé la cobertura del seguro de desgravamen.\n"

                        + "Declaro que he sido informado y acepto que puede existir un ajuste de tasa en caso de alta siniestralidad del grupo asegurado, cambio "
                        + "de aseguradora o condiciones de la póliza; tasa que será ajustada en función de los porcentajes y condiciones de la póliza de seguros. "
                        + "Por tanto, autorizo que las variaciones de las condiciones de la póliza y/ o tasa sean reajustadas y que surtan los efectos y "
                        + "modificaciones pertinentes en la tabla de amortización.\n"

                        + "Declaro que he sido informado y recibí de manera electrónica el instructivo del seguro de desgravamen, el cual comprendo y acepto "
                        + "de manera libre y voluntaria en su totalidad tanto, las condiciones como los beneficios.\n\n", letraNormal));
                    }
                    else
                    {
                        c12 = new PdfPCell(new Phrase("Aporto el 0,55% por mil mensual del saldo insoluto del capital para el seguro de desgravamen, el cual será debitado mensualmente en las cuotas "
                        + "de este crédito. Conozco y acepto que en caso de superar los 90 días consecutivos de atraso en el pago del crédito perderé la cobertura del seguro de desgravamen. Declaro que he sido "
                        + "informado y acepto que puede existir un ajuste de primas en caso de alta siniestralidad del grupo asegurado, cambio de aseguradora o condiciones "
                        + "de la póliza; prima que será ajustada en función de los porcentajes y condiciones de la póliza de seguros. Por tanto, autorizo que las variaciones "
                        + "de las condiciones de la póliza o valores de primas sean reajustadas y que surtan los feectos y modificaciones pertinentes en la tabla de amortización. "
                        + "Declaro que he sido informado y recibí de manera electrónica el instructivo del seguro de desgravamen, el cual comprendo y acepto de manera libre y voluntaria en "
                        + " su totalidad tanto, las condiciones como los beneficios.\n\n", letraNormal));
                    }

                    c12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    c12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcAut1.AddCell(c12);

                    PdfPCell c13 = new PdfPCell(new Phrase("3.", letraNegrita));
                    c13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    c13.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcAut1.AddCell(c13);

                    /*PdfPCell c14 = new PdfPCell(new Phrase("Autorizo y consiento realizar el aporte voluntario del 1,5% del monto solicitado para certificados de aportación con el límite de $ 200,00 "
                    + "teniendo en consideración que si se posee un saldo igual o superior a $ 500,00 ya acumulados en la cuenta de certificados de aportación no se considerará este aporte voluntario.", letraNormal));
                    c14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    c14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcAut1.AddCell(c14);*/

                    /*PdfPCell c14 = new PdfPCell(new Phrase("Autorizo que se debite automáticamente la contribución del 0,5 % del monto de la operación, conozco que esta contribución esta dispuesta "
                                                       + "en la Ley Orgánica de Simplificación y Progresividad Tributaria en concordancia con la disposición general décima cuarta del Código "
                                                       + "Orgánico Monetario y Financiero, valor que será destinado al Estado y a los núcleos de la Sociedad de Lucha contra el Cáncer SOLCA.", letraNormal));*/


                    PdfPCell c14 = new PdfPCell(new Phrase("Conozco y acepto que las condiciones del seguro de desgravamen pueden ser modificadas por la aseguradora, por tanto, declaro que me sujetaré "
                                                       + "al instructivo o condiciones que a la fecha del reclamo se encuentre vigente.\n\n", letraNormal));

                    c14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    c14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcAut1.AddCell(c14);

                    PdfPCell c15 = new PdfPCell(new Phrase("4.", letraNegrita));
                    c15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    c15.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcAut1.AddCell(c15);

                    /*PdfPCell c16 = new PdfPCell(new Phrase("Autorizo que se realice el débito automático de mi cuenta de ahorros las cuotas por amortización del presente crédito, así como el "
                    + "valor que corresponde a los intereses por mora o gastos de cobranzas en caso de existir.", letraNormal));*/
                }

                PdfPCell c16 = new PdfPCell(new Phrase("Contribuyo con el 0,5% del monto total de este crédito, para que sea destinado al Estado y a los núcleos "
                + "de la Sociedad de Lucha contra el Cáncer \"SOLCA\", conforme lo establecido en la Ley Orgánica de Simplicación y Progresividad Tributaria y, el Código Orgánico Monetario y Financiero.\n\n", letraNormal));

                c16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcAut1.AddCell(c16);

                string Numeracion;
                if (sTipoGarantia == "" || sCodProdGarantia == "7")
                {
                    Numeracion = "5.";
                }
                else
                {
                    Numeracion = "3.";
                }

                    PdfPCell c17 = new PdfPCell(new Phrase(Numeracion, letraNegrita));
                c17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c17.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut1.AddCell(c17);

                /*PdfPCell c18 = new PdfPCell(new Phrase("Cobranza extrajudicial: Autorizo que se incrementen los costos de gestión de cobranza extrajudicial en caso de estar en mora en el "
                + "presente crédito y me sujeto a lo dispuesto en la Resolución 515-2019-F de la Junta de Política y Regulación Monetaria y Financiera "
                + "y a la normativa legal vigente de la Cooperativa CREA.\n\n\n\n", letraNormal));*/

                PdfPCell c18 = new PdfPCell(new Phrase("Autorizo debitar automáticamente de mi cuenta de ahorros las cuotas que correspondan a este crédito.\n\n", letraNormal));
                c18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcAut1.AddCell(c18);

                if (sTipoGarantia == "" || sCodProdGarantia == "7")
                {
                    Numeracion = "6.";
                }
                else
                {
                    Numeracion = "4.";
                }

                PdfPCell c19 = new PdfPCell(new Phrase(Numeracion, letraNegrita));
                c19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c19.HorizontalAlignment = Element.ALIGN_LEFT;
                tcAut1.AddCell(c19);


                PdfPCell c20 = new PdfPCell(new Phrase("Autorizo cobrar automáticamente de mi cuenta los intereses de mora y, los costos de gestión de cobranza extrajudicial "
                                                      +"en caso de que mi crédito se encuentre en mora, por tanto, me sujeto a lo dispuesto en la resolución 515-219-F emitida "
                                                      +"por la Junta de Política y Regulación Monetaria y Financiera, la normativa legal vigente de la Cooperativa CREA y, la que corresponda.\n\n\n", letraNormal));
                c20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcAut1.AddCell(c20);


                /*PdfPCell c200 = new PdfPCell(new Phrase("\n\n\n\n\n\n\n\n", letraNormal));
                c200.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c200.HorizontalAlignment = Element.ALIGN_CENTER;
                c200.Colspan = 2;
                c200.Rowspan = 8;
                tcAut1.AddCell(c200);*/

                Doc.Add(tcAut1);

                //// CUADRO GESTION CONBRANZA
                ///

                //Aqui se prueba el ingreso de la imaguen



                //**************************DATOS PIE DE PAGINA******************
                ///   PARA IMAGEN EN PIE PAGINA
                Rectangle pagePiePagina = Doc.PageSize;
                // Step 2 - create two column table;
                PdfPTable Footer2 = new PdfPTable(1);
                Footer2.TotalWidth = pagePiePagina.Width;

                PdfPCell spaceCell = new PdfPCell(new Phrase("\n\n", letraNormal));
                spaceCell.HorizontalAlignment = Element.ALIGN_CENTER;
                spaceCell.Border = Rectangle.NO_BORDER;
                Footer2.AddCell(spaceCell);


                Image Mari = iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\Images\creditosSmart\mari.png");
                Mari.ScalePercent(105f);

                PdfPCell imageCell = new PdfPCell(Mari);
                imageCell.HorizontalAlignment = Element.ALIGN_CENTER;
                imageCell.Border = Rectangle.NO_BORDER;

                Footer2.AddCell(imageCell);


                Paragraph p = new Paragraph();
                //p.IndentationLeft = -56f;
                p.Alignment = Element.ALIGN_CENTER;
                p.Add(Footer2);
                Doc.Add(p);

                Chunk c22d = new Chunk("Tabla 1: Costos por gestión de cobranza extrajudicial establecida por la Junta de Política Monetaria y Financiera.\n\n\n", FontFactory.GetFont("Times", 10, Font.NORMAL));
                Paragraph p22d = new Paragraph();
                p22d.Alignment = Element.ALIGN_CENTER;
                p22d.Add(c22d);
                Doc.Add(p22d);


                /*
                 * 
                
                PdfPTable tLiqGestion = new PdfPTable(6);
                tLiqGestion.WidthPercentage = 80;
                tLiqGestion.HorizontalAlignment = 1;
                float[] widthstLiqGestion = new float[] { 1f, 3f, 3f, 3f, 3f, 3f };
                tLiqGestion.SetWidths(widthstLiqGestion);
                tLiqGestion.SpacingAfter = 05;
                tLiqGestion.SpacingAfter = 05;

                PdfPCell celd22 = new PdfPCell(new Phrase("\nCargo* (Dolares) ", letravalorblanco));
                celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd22.HorizontalAlignment = Element.ALIGN_CENTER;
                celd22.BackgroundColor = new BaseColor(36, 113, 163);
                celd22.Colspan = 2;
                celd22.Rowspan = 3;
                tLiqGestion.AddCell(celd22);

                PdfPCell celd23 = new PdfPCell(new Phrase("RANGO DIAS VENCIDOS DE LA OPERACION", letravalorblanco));
                celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd23.BackgroundColor = new BaseColor(36, 113, 163);
                celd23.Border = Rectangle.BOX;
                celd23.HorizontalAlignment = Element.ALIGN_CENTER;
                celd23.Colspan = 4;
                tLiqGestion.AddCell(celd23);

                PdfPCell celd24 = new PdfPCell(new Phrase(" ", letraNormal));
                celd24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd24.HorizontalAlignment = Element.ALIGN_CENTER;
                celd24.BackgroundColor = new BaseColor(36, 113, 163);
                celd24.Colspan = 2;
                // tLiqGestion.AddCell(celd24);

                PdfPCell celd25 = new PdfPCell(new Phrase("a. de 5 a 30 días", letravalorblanco));
                //celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd25.Border = Rectangle.BOX;
                celd25.HorizontalAlignment = Element.ALIGN_CENTER;
                celd25.BackgroundColor = new BaseColor(36, 113, 163);
                celd25.Rowspan = 2;
                tLiqGestion.AddCell(celd25);

                PdfPCell celd26 = new PdfPCell(new Phrase("b. de 31 a 60 días", letravalorblanco));
                //celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd26.Border = Rectangle.BOX;
                celd26.HorizontalAlignment = Element.ALIGN_CENTER;
                celd26.BackgroundColor = new BaseColor(36, 113, 163);
                celd26.Rowspan = 2;
                tLiqGestion.AddCell(celd26);

                PdfPCell celd27 = new PdfPCell(new Phrase("c. de 61 a 90 días", letravalorblanco));
                //celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd27.Border = Rectangle.BOX;
                celd27.HorizontalAlignment = Element.ALIGN_CENTER;
                celd27.BackgroundColor = new BaseColor(36, 113, 163);
                celd27.Rowspan = 2;
                tLiqGestion.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase("d. más de 90 días", letravalorblanco));
                //celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd28.Border = Rectangle.BOX;
                celd28.HorizontalAlignment = Element.ALIGN_CENTER;
                celd28.BackgroundColor = new BaseColor(36, 113, 163);
                celd28.Rowspan = 2;
                tLiqGestion.AddCell(celd28);

                PdfPCell celd29 = new PdfPCell(new Phrase("\nRango de Cuotas", letraNormal));
                celd29.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd29.VerticalAlignment = Element.ALIGN_CENTER;
                celd29.Rotation = -270;
                celd29.Rowspan = 6;
                tLiqGestion.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase("a. menor a 100", letraNormal));
                celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd30.HorizontalAlignment = Element.ALIGN_CENTER;
                tLiqGestion.AddCell(celd30);

                PdfPCell celd31 = new PdfPCell(new Phrase("$ 6,38", letraNormal));
                celd31.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd31.HorizontalAlignment = Element.ALIGN_CENTER;
                celd31.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd31);

                PdfPCell celd32 = new PdfPCell(new Phrase("$ 16,23", letraNormal));
                celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd32.HorizontalAlignment = Element.ALIGN_CENTER;
                celd32.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd32);

                PdfPCell celd33 = new PdfPCell(new Phrase("$ 23,17", letraNormal));
                celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd33.HorizontalAlignment = Element.ALIGN_CENTER;
                celd33.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd33);

                PdfPCell celd34 = new PdfPCell(new Phrase("$ 25,56", letraNormal));
                celd34.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd34.HorizontalAlignment = Element.ALIGN_CENTER;
                celd34.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd34);

                PdfPCell celd35 = new PdfPCell(new Phrase("b", letraNormal));
                celd35.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd35.HorizontalAlignment = Element.ALIGN_CENTER;
                //tLiqGestion.AddCell(celd35);

                PdfPCell celd36 = new PdfPCell(new Phrase("b. de 100 a 199", letraNormal));
                celd36.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd36.HorizontalAlignment = Element.ALIGN_CENTER;
                tLiqGestion.AddCell(celd36);

                PdfPCell celd37 = new PdfPCell(new Phrase("$ 7,35", letraNormal));
                celd37.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd37.HorizontalAlignment = Element.ALIGN_CENTER;
                celd37.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd37);

                PdfPCell celd38 = new PdfPCell(new Phrase("$ 16,46", letraNormal));
                celd38.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd38.HorizontalAlignment = Element.ALIGN_CENTER;
                celd38.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd38);

                PdfPCell celd39 = new PdfPCell(new Phrase("$ 23,85", letraNormal));
                celd39.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd39.HorizontalAlignment = Element.ALIGN_CENTER;
                celd39.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase("$ 26,64", letraNormal));
                celd40.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd40.HorizontalAlignment = Element.ALIGN_CENTER;
                celd40.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd40);

                PdfPCell celd41 = new PdfPCell(new Phrase("c", letraNormal));
                celd41.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd41.HorizontalAlignment = Element.ALIGN_CENTER;
                // tLiqGestion.AddCell(celd41);

                PdfPCell celd42 = new PdfPCell(new Phrase("c. de 200 a 299", letraNormal));
                celd42.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd42.HorizontalAlignment = Element.ALIGN_CENTER;
                tLiqGestion.AddCell(celd42);

                PdfPCell celd43 = new PdfPCell(new Phrase("$ 7,92", letraNormal));
                celd43.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd43.HorizontalAlignment = Element.ALIGN_CENTER;
                celd43.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd43);

                PdfPCell celd44 = new PdfPCell(new Phrase("$ 17,83", letraNormal));
                celd44.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd44.HorizontalAlignment = Element.ALIGN_CENTER;
                celd44.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd44);

                PdfPCell celd45 = new PdfPCell(new Phrase("$ 25,27", letraNormal));
                celd45.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd45.HorizontalAlignment = Element.ALIGN_CENTER;
                celd45.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd45);

                PdfPCell celd46 = new PdfPCell(new Phrase("$ 29,03", letraNormal));
                celd46.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd46.HorizontalAlignment = Element.ALIGN_CENTER;
                celd46.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd46);

                PdfPCell celd47 = new PdfPCell(new Phrase("d", letraNormal));
                celd47.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd47.HorizontalAlignment = Element.ALIGN_CENTER;
                // tLiqGestion.AddCell(celd47);

                PdfPCell celd48 = new PdfPCell(new Phrase("d. de 300 a 499", letraNormal));
                celd48.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd48.HorizontalAlignment = Element.ALIGN_CENTER;
                tLiqGestion.AddCell(celd48);

                PdfPCell celd49 = new PdfPCell(new Phrase("$ 8,32", letraNormal));
                celd49.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                celd49.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd49);

                PdfPCell celd50 = new PdfPCell(new Phrase("$ 20,34", letraNormal));
                celd50.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                celd50.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd50);

                PdfPCell celd51 = new PdfPCell(new Phrase("$ 27,43", letraNormal));
                celd51.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd51.HorizontalAlignment = Element.ALIGN_CENTER;
                celd51.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd51);

                PdfPCell celd52 = new PdfPCell(new Phrase("$ 32,72", letraNormal));
                celd52.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd52.HorizontalAlignment = Element.ALIGN_CENTER;
                celd52.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd52);

                PdfPCell celd53 = new PdfPCell(new Phrase("e", letraNormal));
                celd53.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd53.HorizontalAlignment = Element.ALIGN_CENTER;
                // tLiqGestion.AddCell(celd53);

                PdfPCell celd54 = new PdfPCell(new Phrase("e. de 500 a 999", letraNormal));
                celd54.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd54.HorizontalAlignment = Element.ALIGN_CENTER;
                tLiqGestion.AddCell(celd54);

                PdfPCell celd55 = new PdfPCell(new Phrase("$ 8,63", letraNormal));
                celd55.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd55.HorizontalAlignment = Element.ALIGN_CENTER;
                celd55.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd55);

                PdfPCell celd56 = new PdfPCell(new Phrase("$ 23,99", letraNormal));
                celd56.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd56.HorizontalAlignment = Element.ALIGN_CENTER;
                celd56.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd56);

                PdfPCell celd57 = new PdfPCell(new Phrase("$ 30,34", letraNormal));
                celd57.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd57.HorizontalAlignment = Element.ALIGN_CENTER;
                celd57.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd57);

                PdfPCell celd58 = new PdfPCell(new Phrase("$ 37,70", letraNormal));
                celd58.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd58.HorizontalAlignment = Element.ALIGN_CENTER;
                celd58.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd58);

                PdfPCell celd59 = new PdfPCell(new Phrase("f", letraNormal));
                celd59.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd59.HorizontalAlignment = Element.ALIGN_CENTER;
                // tLiqGestion.AddCell(celd59);

                PdfPCell celd60 = new PdfPCell(new Phrase("f. mayor a 1000", letraNormal));
                celd60.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd60.HorizontalAlignment = Element.ALIGN_CENTER;
                tLiqGestion.AddCell(celd60);


                PdfPCell celd61 = new PdfPCell(new Phrase("$ 8,88", letraNormal));
                celd61.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd61.HorizontalAlignment = Element.ALIGN_CENTER;
                celd61.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd61);

                PdfPCell celd62 = new PdfPCell(new Phrase("$ 28,78", letraNormal));
                celd62.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd62.HorizontalAlignment = Element.ALIGN_CENTER;
                celd62.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd62);

                PdfPCell celd63 = new PdfPCell(new Phrase("$ 34,01", letraNormal));
                celd63.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd63.HorizontalAlignment = Element.ALIGN_CENTER;
                celd63.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd63);

                PdfPCell celd64 = new PdfPCell(new Phrase("$ 43,99", letraNormal));
                celd64.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd64.HorizontalAlignment = Element.ALIGN_CENTER;
                celd64.BackgroundColor = new BaseColor(255, 230, 153);
                tLiqGestion.AddCell(celd64);

                Doc.Add(tLiqGestion);*/

                //// FIN CUADRO GESTION DE COBRANZA

                /*
                PdfPCell c21 = new PdfPCell(new Phrase("\n\nFECHA: " + System.DateTime.Now.ToLongDateString() + "\n"
                + "VISTO BUENO " + "\n"
                + "Atentamente" + "\n", letraNormal));
                c21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c21.HorizontalAlignment = Element.ALIGN_LEFT;
                c21.Colspan = 2;
                tcAut2.AddCell(c21);
                */

                string leyenda = "";
                if (sTipoGarantia != "")
                {
                    if (sTipoGarantia == "04")
                    {
                        leyenda = "mi certificado de depósito a plazo fijo.";

                        Chunk c20d = new Chunk("Declaro que conozco y acepto que este tipo de crédito no mantiene seguro de desgravamen ya que, se encuentra garantizado con " + leyenda + "\n\n", FontFactory.GetFont("Times", 10, Font.NORMAL));
                        Paragraph p20d = new Paragraph();
                        p20d.Alignment = Element.ALIGN_JUSTIFIED;
                        p20d.Add(c20d);
                        Doc.Add(p20d);

                    }
                    else
                    {
                        //_esSocioEmpleado = EsEmpleadoCrea(sCodigoSocio);
                        if (sCodProdGarantia != "7")
                        {
                            leyenda = "mis certificados de aportación.";

                            Chunk c20d = new Chunk("Declaro que conozco y acepto que este tipo de crédito no mantiene seguro de desgravamen ya que, se encuentra garantizado con " + leyenda + "\n\n", FontFactory.GetFont("Times", 10, Font.NORMAL));
                            Paragraph p20d = new Paragraph();
                            p20d.Alignment = Element.ALIGN_JUSTIFIED;
                            p20d.Add(c20d);
                            Doc.Add(p20d);
                        }
                    }

                }

                Chunk c21d = new Chunk("\nDe conformidad con lo previsto en la Ley de Comercio Electrónico, Firmas y Mensajes de Datos, autorizo y doy expresamente mi consentimiento a fin de que los documentos de crédito generados puedan ser (des) materializados en cualquier momento a elección del acreedor, para el uso que estime conveniente.\n\n", FontFactory.GetFont("Times", 10, Font.NORMAL));
                Paragraph p21d = new Paragraph();
                p21d.Alignment = Element.ALIGN_JUSTIFIED;
                p21d.Add(c21d);
                Doc.Add(p21d);

                PdfPTable tcAut2 = new PdfPTable(2);
                tcAut2.WidthPercentage = 100;
                tcAut2.TotalWidth = page.Width - 90;
                tcAut2.HorizontalAlignment = 0;
                float[] widthstcAut2 = new float[] { .3f, .3f };
                tcAut2.SetWidths(widthstcAut2);

                PdfPCell c21 = new PdfPCell(new Phrase("Atentamente" + "\n\n", letraNormal));
                c21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c21.HorizontalAlignment = Element.ALIGN_CENTER;
                c21.Colspan = 2;
                tcAut2.AddCell(c21);
                Doc.Add(tcAut2);


                PdfPTable tcAut3 = new PdfPTable(3);
                tcAut3.WidthPercentage = 100;
                tcAut3.TotalWidth = page.Width - 90;
                tcAut3.HorizontalAlignment = 0;
                float[] widthstcAut3 = new float[] { .3f, .3f, .3f };
                tcAut3.SetWidths(widthstcAut3);

                //Celda1 vacía 1
                PdfPCell cell_pv1 = new PdfPCell(new Phrase("                  ", letraNormal));
                cell_pv1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                cell_pv1.Border = Rectangle.NO_BORDER;
                // This is the event attached to the cell that tells the writer to fill the field with the signature data
                tcAut3.AddCell(cell_pv1);

                //Añade campo para firma
                PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                signField1.FieldName = "FirmaDigital1";
                signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                signField1.SetPage();
                signField1.SetWidget(new iTextSharp.text.Rectangle(72, 642, 144, 690), PdfAnnotation.HIGHLIGHT_INVERT);

                PdfPCell cell2 = new PdfPCell();
                cell2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                // This is the event attached to the cell that tells the writer to fill the field with the signature data
                FieldPositioningEvents fieldPositioningEvents = new FieldPositioningEvents(writer, signField1);
                cell2.CellEvent = fieldPositioningEvents;
                cell2.FixedHeight = 50f;
                cell2.Border = Rectangle.NO_BORDER;
                tcAut3.AddCell(cell2);


                //Celda1 vacía 2
                PdfPCell cell_pv2 = new PdfPCell(new Phrase("                  ", letraNormal));
                cell_pv2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                cell_pv2.Border = Rectangle.NO_BORDER;
                // This is the event attached to the cell that tells the writer to fill the field with the signature data
                tcAut3.AddCell(cell_pv2);

                sTipoIdentificacion = dt1.Tables[0].Rows[0]["codigo_identificacion"].ToString().Trim();
                 if (sTipoIdentificacion == "P")
                {
                    captionSoc = "Pasaporte: ";
                }
                else
                {
                    captionSoc = "C.I.: ";
                }
                PdfPCell c22 = new PdfPCell(new Phrase("\n\n\n\n"+at.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString() + "\n"
                + captionSoc + sCedula + "\n", letraNormal));
                c22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c22.HorizontalAlignment = Element.ALIGN_CENTER;
                c22.Colspan = 3;
                tcAut3.AddCell(c22);

                PdfPCell c23 = new PdfPCell(new Phrase("Fecha, " + System.DateTime.Now.ToLongDateString(), letraNormal));
                c23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c23.HorizontalAlignment = Element.ALIGN_CENTER;
                c23.Colspan = 3;
                tcAut3.AddCell(c23);

                Doc.Add(tcAut3);

                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

                Doc.Close();
                string path = fic;
                sRutaAutorizacion = path;
            }
            catch (Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "Exception : IMPRIMIR AUTORIZACIÓN";
                sRespuesta.DescripcionError = ex.Message + "";
                return;
            }
        }

        public void ImprimirAdemdumCesantia(string sNumeroCredito, string sNombreSocio, string sCedula, out string sNombreAdendum, out string sRutaAdemdum, out clsRespuestasJSON sRespuesta)
        {
            sNombreAdendum = ""; sRutaAdemdum = "";
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                DescripcionError = "",
                TipoError = ""
            };
            DateTime fechaActual = DateTime.Now;

            try
            {                
                string sNombreDirectorio = "AdemdumCesantiaCreditoLinea";
                sNombreAdendum = "AdemdumCesantia_" + sNumeroCredito;
                string sRutaPrincipal = @"C:\" + sNombreDirectorio;
                string fic = sRutaPrincipal + @"\" + sNombreAdendum + ".pdf";

                Directory.CreateDirectory(sRutaPrincipal);
                File.Delete(fic);

                Document Doc = new Document(iTextSharp.text.PageSize.A4);
                Doc.AddAuthor("Ricardo Velastegui");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
                //Doc.SetMargins(40.0f, 40.0f, 50.0f, 50f);
                Doc.SetMargins(72.0f, 72.0f, 60.0f, 120.0f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

                PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
                //writer.PageEvent = new PDFFooter() { sRutaEncabezado = @"Images\logo.png" };
                Doc.Open();

                /////**************FUENTES***************************
                Font letraNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
                Font letraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
                        ("\n" + "Ademdum de Cesantía.", letraTitulo);
                iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
                p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p1.Font.IsBold();
                p1.Add(c1);
                Doc.Add(p1);

                iTextSharp.text.Chunk c2 = new iTextSharp.text.Chunk
                        ("\nFecha: Cuenca, " + fechaActual.ToString("dd") + " de " + fechaActual.ToString("MMMM", _culture) + " de " + fechaActual.Year
                        + "\n\nMgs. Ing."
                        + "\n\nPatricio Barzallo Mendieta"
                        + "\n\nGERENTE GENERAL DE LA COOPERATIVA CREA LTDA", letraTitulo);
                iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
                p2.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p2.Font.IsBold();
                p2.Add(c2);
                Doc.Add(p2);

                iTextSharp.text.Chunk c3 = new iTextSharp.text.Chunk
                        ("\n\nPor medio de la presente; yo " + sNombreSocio.ToUpper() + ", con CI Nro. " + sCedula + " en caso de que "
                        + "presente mi renuncia o me desvincule de la Cooperativa, solicito y autorizo el descuento total del crédito Nro " + sNumeroCredito + " "
                        + "otorgado con fecha " + fechaActual.ToString("dd/MM/yyyy") + ", el capital y/o intereses de mi liquidación y los fondos de "
                        + "cesantía del empleado, el mismo que se acumula en mi permanencia como empleado de la Cooperativa."
                        + "\n\n\nAtentamente,\n\n", letraNormal);
                iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
                p3.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                p3.Font.IsBold();
                p3.Add(c3);
                Doc.Add(p3);

                /*
                //Get the current Y value
                float curY = writer.GetVerticalPosition(false);
                float tHeight = new PdfPCell(p3).Height;

                PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                signField1.FieldName = "FirmaDigital1";
                signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                signField1.SetPage();

                //signField1.SetWidget(new iTextSharp.text.Rectangle(72, curY + tHeight, 544, curY + tHeight), PdfAnnotation.HIGHLIGHT_INVERT);
                signField1.SetWidget(new iTextSharp.text.Rectangle(72, curY - 60, 544, curY - 16), PdfAnnotation.HIGHLIGHT_INVERT);

                writer.AddAnnotation(signField1);
                

                iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
                        ("\n\n\n\n" + sNombreSocio.ToUpper()
                        + "\n" + sCedula, letraNormal);
                iTextSharp.text.Paragraph p4 = new iTextSharp.text.Paragraph();
                p4.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p4.Font.IsBold();
                p4.Add(c4);
                Doc.Add(p4);
                */

                /////////////////////////////////////nUEVO////////////////////////////////////////////////////

                PdfPTable tcAut3 = new PdfPTable(3);
                tcAut3.WidthPercentage = 100;
                tcAut3.TotalWidth = page.Width - 90;
                tcAut3.HorizontalAlignment = 0;
                float[] widthstcAut3 = new float[] { .3f, .3f, .3f };
                tcAut3.SetWidths(widthstcAut3);

                //Añade campo para firma
                PdfFormField signField1 = PdfFormField.CreateSignature(writer);
                signField1.FieldName = "FirmaDigital1";
                signField1.Flags = PdfAnnotation.FLAGS_PRINT;
                signField1.SetPage();
                signField1.SetWidget(new iTextSharp.text.Rectangle(72, 642, 544, 690), PdfAnnotation.HIGHLIGHT_INVERT);

                PdfPCell cell2 = new PdfPCell();
                cell2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                // This is the event attached to the cell that tells the writer to fill the field with the signature data
                FieldPositioningEvents fieldPositioningEvents = new FieldPositioningEvents(writer, signField1);
                cell2.CellEvent = fieldPositioningEvents;
                cell2.FixedHeight = 50f;
                cell2.Border = Rectangle.NO_BORDER;

                tcAut3.AddCell(cell2);

                //Celda1 vacía 1
                PdfPCell cell_pv1 = new PdfPCell(new Phrase("                  ", letraNormal));
                cell_pv1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                cell_pv1.Border = Rectangle.NO_BORDER;
                // This is the event attached to the cell that tells the writer to fill the field with the signature data
                tcAut3.AddCell(cell_pv1);

                //Celda1 vacía 2
                PdfPCell cell_pv2 = new PdfPCell(new Phrase("                  ", letraNormal));
                cell_pv2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                cell_pv2.Border = Rectangle.NO_BORDER;
                // This is the event attached to the cell that tells the writer to fill the field with the signature data
                tcAut3.AddCell(cell_pv2);

                PdfPCell c22 = new PdfPCell(new Phrase("\n" + sNombreSocio.ToUpper() + "\n"
                + sCedula + "\n", letraNormal));
                c22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                c22.HorizontalAlignment = Element.ALIGN_LEFT;
                c22.Colspan = 3;
                tcAut3.AddCell(c22);

                Doc.Add(tcAut3);

                Doc.Close();
                sRutaAdemdum = fic;
            }
            catch(Exception ex)
            {
                sRespuesta.CodigoError = "3";
                sRespuesta.TipoError = "Exception : IMPRIMIR ADENDUM DE CESANTIA";
                sRespuesta.DescripcionError = ex.Message + "";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sCodSocio"></param>
        /// <returns>1: es empleado, 0: no es empleado, -1: hubo error al verificar</returns>
        private int EsEmpleadoCrea(string sCodSocio)
        {
            int resp = 0;
            try
            {
                string sError = "";
                clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
                var clsSoliCred = new clsInformacionCredito(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                DataSet dtDatos = clsSoliCred.CargarDatosSql("select count(*) total from nom_empleados where codigo_socio=" + sCodSocio + "and fecha_salida is null", out sError);

                if(sError.Length > 0)
                {
                    resp = -1;
                    return resp;
                }

                resp = int.Parse(dtDatos.Tables[0].Rows[0]["total"].ToString()) <= 0 ? 0 : 1;
                return resp;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex + "");
                resp = -1;
                return resp;
            }
        }
    }

}
