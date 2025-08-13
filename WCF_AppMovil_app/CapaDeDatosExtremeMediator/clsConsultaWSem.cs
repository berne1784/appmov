using System;
using System.Collections.Generic;
using System.Xml;
using CapaDeDatosExtremeMediator.Modelos;
using System.Web.Script.Serialization;
using System.Net;


namespace CapaDeDatosExtremeMediator
{

    public class clsConsultaWSem
	{

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


        public void consultaPago(string terminal, string codTransaccion, string tipoServicio,
			string tipoConsulta, string referencia, string codSocio,
			out string RetCode, out string MsgErr, out string MappedRespCode, out string Respuesta)
		{
			// out RespuestaConsultaMacas res, out string MsgErr, out string MappedRespCode, out string Respuesta)
			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();

			/*ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

			XmlDocument SOAPReqBody = new XmlDocument();

			SOAPReqBody.LoadXml(@"<ExtremeMsg>
									<Header>
										<HField name=""TraceId"" value=""0"" type=""i64"" />
										<HField name=""EntityId"" value=""1"" type=""i16"" />
										<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
										<HField name=""ChannelId"" value=""5"" type=""i16"" />
										<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
										<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
										<HField name=""TerminalId"" value="""+ terminal + @""" />
										<HField name=""MsgType"" value=""1"" type=""i16"" />
										<HField name=""TrnCode"" value=""" + codTransaccion + @""" />
										<HField name=""ValueTrn"" value=""0"" type=""f"" />
										<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
										<HField name=""RetCode"" value=""1"" type=""i32"" />
										<HField name=""Reverse"" value=""0"" type=""b"" />
										<HField name=""CardNumber"" value=""" + codSocio + @""" />
										<HField name=""AuthNumber"" value="""+ codTransaccion + @""" />
									</Header>
									<Data>
										<DField name=""ChannelName"" value=""APP"" />
										<DField name=""TypeService"" value=""" + tipoServicio + @""" />
										<DField name=""TypeConsult"" value=""" + tipoConsulta + @""" />
										<DField name=""REFERENCIA"" value=""" + referencia + @""" />
										<DField name=""ChannelName"" value=""APP"" />
										<DField name=""ReferenceInput"" value=""" + referencia + @""" />
									</Data>
								</ExtremeMsg>");

            string respuesta = wsConsulta.Execute(SOAPReqBody.InnerXml);

            obtenerJsonConsulta(respuesta, out RetCode, out MsgErr, out MappedRespCode, out Respuesta);
		}

		public void guardarPago(DatosTransaRevePago datosTransaRevePago, DatosComision datosComision, DatosNotaCredito datosNotaCredito,
			DatosTransaccion datosTransaccion, string TrnCode, string secuenciaTran, List<Rubros> rubros, string sParametrosServicio,
			out string respCode, out string mappedRespCode, out string respuesta, out string secuenciaPago, out string respuestaReverso)
		{
			string stringTransaRevePago = this.encriptarJson(datosTransaRevePago);
			string stringComision = this.encriptarJson(datosComision);
			string stringNotaCredito = this.encriptarJson(datosNotaCredito);
			string stringTransaccion = this.encriptarJson(datosTransaccion);
			sParametrosJSON sParametrosJSON = new sParametrosJSON();
			// para macas pendiente
			// List<Rubros> listrubros = new List<Rubros>();
			// listrubros.Add(rubros);
			// sParametrosJSON.rubros = listrubros;
			sParametrosJSON.rubros = rubros;
			string stringParametrosJSON = this.encriptarJson(sParametrosJSON);

			WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();

			/*ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");
			
			XmlDocument SOAPReqBody = new XmlDocument();
			// pendiente de validar campo ValueTrn
			SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""5"" type=""i16"" />
									<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
									<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
									<HField name=""TerminalId"" value=""CanalAPP"" />
									<HField name=""MsgType"" value=""1"" type=""i16"" />
									<HField name=""TrnCode"" value=""" + TrnCode + @""" />
									<HField name=""ValueTrn"" value=""0"" type=""f"" />
									<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
									<HField name=""RetCode"" value=""0"" type=""i32"" />
									<HField name=""Reverse"" value=""0"" type=""b"" />
									<HField name=""ValueTrn"" value=""" + datosTransaccion.sTotalPagar + @""" type=""f"" />
									<HField name=""CardNumber"" value=""" + datosTransaccion.sCodigoSocio + @""" />
									<HField name=""AuthNumber"" value=""" + secuenciaTran + @""" />
								</Header >
								<Data>
									<DField name=""TypeServiceCore"" value=""3000"" />
									<DField name=""TypeService"" value = ""2000"" />
									<DField name=""DatosTransaRevePago"" value=""" + stringTransaRevePago + @""" />
									<DField name=""DatosComision"" value=""" + stringComision + @""" />
									<DField name=""DatosNotaCredito"" value=""" + stringNotaCredito + @""" />
									<DField name=""DatosTransaccion"" value=""" + stringTransaccion + @""" />
									<DField name=""DatosReverso"" value="""" />
									<DField name=""DtSeries"" value="""" />
									<DField name=""DtDinero"" value="""" />
									<DField name=""sParametrosJSON"" value=""" + stringParametrosJSON + @""" />
									<DField name=""sSecuenciaPago"" value=""" + secuenciaTran + @""" />
									<DField name=""ChannelName"" value=""APP"" />
									<DField name=""ReferenceInput"" value=""" + rubros[0].DeudaId + @""" />
									<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
								</Data>
							</ExtremeMsg>");
			XmlDocument ds = SOAPReqBody;
			string sRespCode, sMappedRespCode, sRespuesta, sSecuenciaPago, sRespuestaReverso = "";
			//Console.WriteLine("EXTREME TRAMA: {0} |||| }", SOAPReqBody.InnerXml);
			string respues = wsConsulta.Execute(SOAPReqBody.InnerXml);
            log.Info("Trama Pago >>> Entidad " + datosTransaccion.sCodigoIP + " " + "ENTIDAD EXTERNA" + "\n" + respues);
            obtenerJsonPago(respues, out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso);
			respCode =  sRespCode;
			mappedRespCode = sMappedRespCode;
			respuesta =  sRespuesta;
			secuenciaPago = sSecuenciaPago;
			respuestaReverso = sRespuestaReverso;
		}





        public void guardarPagoGualaceo(DatosTransaRevePago datosTransaRevePago, DatosComision datosComision, DatosNotaCredito datosNotaCredito,
			DatosTransaccion datosTransaccion, string TrnCode, string secuenciaTran, List<Rubros> rubros, string sParametrosServicio,
			out string respCode, out string mappedRespCode, out string respuesta, out string secuenciaPago, out string respuestaReverso)
        {
            log.Info("llega metodo guaradar pago 2");
            string stringTransaRevePago = this.encriptarJson(datosTransaRevePago);
            string stringComision = this.encriptarJson(datosComision);
            string stringNotaCredito = this.encriptarJson(datosNotaCredito);
            string stringTransaccion = this.encriptarJson(datosTransaccion);
            sParametrosJSON sParametrosJSON = new sParametrosJSON();
            // para macas pendiente
            // List<Rubros> listrubros = new List<Rubros>();
            // listrubros.Add(rubros);
            // sParametrosJSON.rubros = listrubros;
            sParametrosJSON.rubros = rubros;
            string stringParametrosJSON = this.encriptarJson(sParametrosJSON);

            WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();

            /*ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

            string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
            string busDate = DateTime.Now.ToString("yyyyMMdd");

            XmlDocument SOAPReqBody = new XmlDocument();
            // pendiente de validar campo ValueTrn
            SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""4"" type=""i16"" />
									<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
									<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
									<HField name=""MsgType"" value=""1"" type=""i16"" />
									<HField name=""TrnCode"" value="""+ TrnCode + @""" />
									<HField name=""ValueTrn"" value=""0"" type=""f"" />
									<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
									<HField name=""RetCode"" value=""999"" type=""i32"" />
									<HField name=""Reverse"" value=""0"" type=""b"" />
									<HField name=""ValueTrn"" value=""" + datosTransaccion.sTotalPagar + @""" type=""f"" />
									<HField name=""TerminalId"" value=""CanalAPP"" />
									<HField name=""CardNumber"" value =""" + datosTransaccion.sCodigoSocio + @"""  />
									<HField name=""AuthNumber"" value = """ + secuenciaTran + @"""  />
								</Header >
								<Data>
									<DField name=""TypeServiceCore"" value=""3000"" />
									<DField name=""TypeService"" value = ""2000"" />
									<DField name=""DatosTransaRevePago"" value=""" + stringTransaRevePago + @""" />
									<DField name=""DatosComision"" value=""" + stringComision + @""" />
									<DField name=""DatosNotaCredito"" value=""" + stringNotaCredito + @""" />
									<DField name=""DatosTransaccion"" value=""" + stringTransaccion + @""" />
									<DField name=""DatosReverso"" value="""" />
									<DField name=""DtSeries"" value="""" />
									<DField name=""DtDinero"" value="""" />
									<DField name=""sParametrosJSON"" value=""" + stringParametrosJSON + @""" />
									<DField name=""sSecuenciaPago"" value=""" + secuenciaTran + @""" />
									<DField name=""ChannelName"" value=""APP"" />
									<DField name=""ReferenceInput"" value=""" + datosTransaccion.sIDPropietario + @""" />
									<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
								</Data>
							</ExtremeMsg>");


            //XmlDocument ds = SOAPReqBody;

            //string sSecuenciaPago;			
            string respuestaP = wsConsulta.Execute(SOAPReqBody.InnerXml);
            log.Info("Trama Pago >>> Entidad " + datosTransaccion.sCodigoIP +  "\n" + respuestaP);
            obtenerJsonPago(respuestaP, out respCode, out mappedRespCode, out respuesta, out secuenciaPago, out respuestaReverso);


        }





        /**
		 * Realizar pagos de empresas publicas   sIDPropietario
		 */
        public void guardarPagoEP(DatosTransaRevePago datosTransaRevePago, DatosComision datosComision, DatosNotaCredito datosNotaCredito,
			DatosTransaccion datosTransaccion, string TrnCode, string secuenciaTran, List<Rubros> rubros, string sParametrosServicio, string TypeServiceCore,
			out string respCode, out string mappedRespCode, out string respuesta, out string secuenciaPago, out string respuestaReverso)
		{
			string stringTransaRevePago = this.encriptarJson(datosTransaRevePago);
			string stringComision = this.encriptarJson(datosComision);
			string stringNotaCredito = this.encriptarJson(datosNotaCredito);
			string stringTransaccion = this.encriptarJson(datosTransaccion);
			sParametrosJSON sParametrosJSON = new sParametrosJSON();
			// para macas pendiente
			// List<Rubros> listrubros = new List<Rubros>();
			// listrubros.Add(rubros);
			// sParametrosJSON.rubros = listrubros;
			sParametrosJSON.rubros = rubros;
			string stringParametrosJSON = this.encriptarJson(sParametrosJSON);

			WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();

			/*ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			XmlDocument SOAPReqBody = new XmlDocument();
			// pendiente de validar campo ValueTrn
			SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""5"" type=""i16"" />
									<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
									<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
									<HField name=""TerminalId"" value=""CanalAPP"" />
									<HField name=""MsgType"" value=""1"" type=""i16"" />
									<HField name=""TrnCode"" value=""" + TrnCode + @""" />
									<HField name=""ValueTrn"" value=""0"" type=""f"" />
									<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
									<HField name=""RetCode"" value=""0"" type=""i32"" />
									<HField name=""Reverse"" value=""0"" type=""b"" />
									<HField name=""ValueTrn"" value=""" + datosTransaccion.sTotalPagar + @""" type=""f"" />
									<HField name=""CardNumber"" value=""" + datosTransaccion.sCodigoSocio + @""" />
									<HField name=""AuthNumber"" value=""" + secuenciaTran + @""" />
								</Header >
								<Data>
									<DField name=""TypeServiceCore"" value=""" + TypeServiceCore + @""" />
									<DField name=""TypeService"" value = ""2000"" />
									<DField name=""DatosTransaRevePago"" value=""" + stringTransaRevePago + @""" />
									<DField name=""DatosComision"" value=""" + stringComision + @""" />
									<DField name=""DatosNotaCredito"" value=""" + stringNotaCredito + @""" />
									<DField name=""DatosTransaccion"" value=""" + stringTransaccion + @""" />
									<DField name=""DatosReverso"" value="""" />
									<DField name=""DtSeries"" value="""" />
									<DField name=""DtDinero"" value="""" />
									<DField name=""sParametrosJSON"" value=""" + stringParametrosJSON + @""" />
									<DField name=""sSecuenciaPago"" value=""" + secuenciaTran + @""" />
									<DField name=""ChannelName"" value=""APP"" />
									<DField name=""ReferenceInput"" value=""" + rubros[0].DeudaId + @""" />
									<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
								</Data>
							</ExtremeMsg>");
			XmlDocument ds = SOAPReqBody;
			string sRespCode, sMappedRespCode, sRespuesta, sSecuenciaPago, sRespuestaReverso = "", ReverseCode;
			//Console.WriteLine("EXTREME TRAMA: {0} |||| }", SOAPReqBody.InnerXml);
			string respues = wsConsulta.Execute(SOAPReqBody.InnerXml);
			obtenerJsonPagoEP(respues, out ReverseCode, out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso);
			respCode = sRespCode;
			mappedRespCode = sMappedRespCode;
			respuesta = sRespuesta;
			secuenciaPago = sSecuenciaPago;
			respuestaReverso = ReverseCode;
		}

		public void guardarPagoTranvia(DatosTransaRevePago datosTransaRevePago, DatosComision datosComision, DatosNotaCredito datosNotaCredito,
			DatosTransaccion datosTransaccion, string TrnCode, string secuenciaTran, List<Rubros> rubros, string sParametrosServicio,string TypeServiceCore,
			out string respCode, out string mappedRespCode, out string respuesta, out string secuenciaPago, out string respuestaReverso)
		{
			string stringTransaRevePago = this.encriptarJson(datosTransaRevePago);
			string stringComision = this.encriptarJson(datosComision);
			string stringNotaCredito = this.encriptarJson(datosNotaCredito);
			string stringTransaccion = this.encriptarJson(datosTransaccion);
			sParametrosJSON sParametrosJSON = new sParametrosJSON();
			// para macas pendiente
			// List<Rubros> listrubros = new List<Rubros>();
			// listrubros.Add(rubros);
			// sParametrosJSON.rubros = listrubros;
			sParametrosJSON.rubros = rubros;
			string stringParametrosJSON = this.encriptarJson(sParametrosJSON);

			WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();

		/*	ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			XmlDocument SOAPReqBody = new XmlDocument();
			// pendiente de validar campo ValueTrn
			SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""5"" type=""i16"" />
									<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
									<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
									<HField name=""TerminalId"" value=""CanalAPP"" />
									<HField name=""MsgType"" value=""1"" type=""i16"" />
									<HField name=""TrnCode"" value=""" + TrnCode + @""" />
									<HField name=""ValueTrn"" value=""0"" type=""f"" />
									<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
									<HField name=""RetCode"" value=""0"" type=""i32"" />
									<HField name=""Reverse"" value=""0"" type=""b"" />
									<HField name=""ValueTrn"" value=""" + datosTransaccion.sTotalPagar + @""" type=""f"" />
									<HField name=""CardNumber"" value=""" + datosTransaccion.sCodigoSocio + @""" />
									<HField name=""AuthNumber"" value=""" + secuenciaTran + @""" />
								</Header >
								<Data>
									<DField name=""TypeServiceCore"" value=""" + TypeServiceCore + @""" />
									<DField name=""TypeService"" value = ""2000"" />
									<DField name=""DatosTransaRevePago"" value=""" + stringTransaRevePago + @""" />
									<DField name=""DatosComision"" value=""" + stringComision + @""" />
									<DField name=""DatosNotaCredito"" value=""" + stringNotaCredito + @""" />
									<DField name=""DatosTransaccion"" value=""" + stringTransaccion + @""" />
									<DField name=""DatosReverso"" value="""" />
									<DField name=""DtSeries"" value="""" />
									<DField name=""DtDinero"" value="""" />
									<DField name=""sParametrosJSON"" value=""" + stringParametrosJSON + @""" />
									<DField name=""sSecuenciaPago"" value=""" + secuenciaTran + @""" />
									<DField name=""ChannelName"" value=""APP"" />
									<DField name=""ReferenceInput"" value=""" + rubros[0].DeudaId + @""" />
									<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
								</Data>
							</ExtremeMsg>");
			XmlDocument ds = SOAPReqBody;
			string sRespCode, sMappedRespCode, sRespuesta, sSecuenciaPago, sRespuestaReverso = "";
			//Console.WriteLine("EXTREME TRAMA: {0} |||| }", SOAPReqBody.InnerXml);
			string respues = wsConsulta.Execute(SOAPReqBody.InnerXml);
			obtenerJsonPago(respues, out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso);
			respCode = sRespCode;
			mappedRespCode = sMappedRespCode;
			respuesta = sRespuesta;
			secuenciaPago = sSecuenciaPago;
			respuestaReverso = sRespuestaReverso;
		}

		public void ReversoPagoTranvia(DatosTransaRevePago datosTransaRevePago, DatosComision datosComision, DatosNotaCredito datosNotaCredito,
			DatosTransaccion datosTransaccion, string TrnCode, string secuenciaTran, List<Rubros> rubros, string sParametrosServicio,
			out string respCode, out string mappedRespCode, out string respuesta, out string secuenciaPago, out string respuestaReverso)
		{
			string stringTransaRevePago = this.encriptarJson(datosTransaRevePago);
			string stringComision = this.encriptarJson(datosComision);
			string stringNotaCredito = this.encriptarJson(datosNotaCredito);
			string stringTransaccion = this.encriptarJson(datosTransaccion);
			sParametrosJSON sParametrosJSON = new sParametrosJSON();
			// para macas pendiente
			// List<Rubros> listrubros = new List<Rubros>();
			// listrubros.Add(rubros);
			// sParametrosJSON.rubros = listrubros;
			sParametrosJSON.rubros = rubros;
			string stringParametrosJSON = this.encriptarJson(sParametrosJSON);

			WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();
			
			/*ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

			ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			XmlDocument SOAPReqBody = new XmlDocument();
			// pendiente de validar campo ValueTrn
			SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""5"" type=""i16"" />
									<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
									<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
									<HField name=""TerminalId"" value=""CanalAPP"" />
									<HField name=""MsgType"" value=""1"" type=""i16"" />
									<HField name=""TrnCode"" value=""" + TrnCode + @""" />
									<HField name=""ValueTrn"" value=""0"" type=""f"" />
									<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
									<HField name=""RetCode"" value=""0"" type=""i32"" />
									<HField name=""Reverse"" value=""0"" type=""b"" />
									<HField name=""ValueTrn"" value=""" + datosTransaccion.sTotalPagar + @""" type=""f"" />
									<HField name=""CardNumber"" value=""" + datosTransaccion.sCodigoSocio + @""" />
									<HField name=""AuthNumber"" value=""" + secuenciaTran + @""" />
								</Header >
								<Data>
									<DField name=""TypeServiceCore"" value=""5000"" />
									<DField name=""TypeService"" value = ""2000"" />
									<DField name=""DatosTransaRevePago"" value=""" + stringTransaRevePago + @""" />
									<DField name=""DatosComision"" value=""" + stringComision + @""" />
									<DField name=""DatosNotaCredito"" value=""" + stringNotaCredito + @""" />
									<DField name=""DatosTransaccion"" value=""" + stringTransaccion + @""" />
									<DField name=""DatosReverso"" value="""" />
									<DField name=""DtSeries"" value="""" />
									<DField name=""DtDinero"" value="""" />
									<DField name=""sParametrosJSON"" value=""" + stringParametrosJSON + @""" />
									<DField name=""sSecuenciaPago"" value=""" + secuenciaTran + @""" />
									<DField name=""ChannelName"" value=""APP"" />
									<DField name=""ReferenceInput"" value=""" + rubros[0].DeudaId + @""" />
									<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
								</Data>
							</ExtremeMsg>");
			XmlDocument ds = SOAPReqBody;
			string sRespCode, sMappedRespCode, sRespuesta, sSecuenciaPago, sRespuestaReverso = "";
			//Console.WriteLine("EXTREME TRAMA: {0} |||| }", SOAPReqBody.InnerXml);
			string respues = wsConsulta.Execute(SOAPReqBody.InnerXml);
			obtenerJsonPago(respues, out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso);
			respCode = sRespCode;
			mappedRespCode = sMappedRespCode;
			respuesta = sRespuesta;
			secuenciaPago = sSecuenciaPago;
			respuestaReverso = sRespuestaReverso;
		}

		public String encriptarJson(Object clase)
		{
			var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
			var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
			string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);
			return JsonDatosTransaccion;
		}

		public void obtenerJsonConsulta(string xml, out string RetCode, out string MsgErr, out string MappedRespCode, out string Respuesta)
		{
			XmlDocument xmlDoc = new XmlDocument();
			MsgErr = "";
			MappedRespCode = "";
			Respuesta = "";
			RetCode = "";

			xmlDoc.LoadXml(xml);

			XmlNodeList respuesta = xmlDoc.GetElementsByTagName("DField");
			for (int i = 0; i < respuesta.Count; i++)
			{
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Respuesta")
				{
					Respuesta = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MappedRespCode")
				{
					MappedRespCode = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MsgErr")
				{
					MsgErr = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
			}

			XmlNodeList headers = xmlDoc.GetElementsByTagName("HField");

			for (int j = 0; j < headers.Count; j++)
			{
				if (headers[j].Attributes.GetNamedItem("name").InnerText == "RetCode")
				{
					RetCode = headers[j].Attributes.GetNamedItem("value").InnerText;
				}
			}
		}

		public void obtenerJsonPago(string xml, out string RestCode, out string MappedRespCode, out string Respuesta,
			out string sSecuenciaPago, out string sRespuestaReverso)
		{
			XmlDocument xmlDoc = new XmlDocument();
			RestCode = ""; MappedRespCode = ""; Respuesta = ""; sSecuenciaPago = ""; sRespuestaReverso = "";

			xmlDoc.LoadXml(xml);

			XmlNodeList respuestahead = xmlDoc.GetElementsByTagName("HField");
			for (int i = 0; i < respuestahead.Count; i++)
			{
				if (respuestahead[i].Attributes.GetNamedItem("name").InnerText == "RetCode")
				{
					RestCode = respuestahead[i].Attributes.GetNamedItem("value").InnerText;
				}
			}

			XmlNodeList respuesta = xmlDoc.GetElementsByTagName("DField");

			for (int i = 0; i < respuesta.Count; i++)
			{
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Respuesta")
				{
					Respuesta = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MappedRespCode")
				{
					MappedRespCode = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "sSecuenciaPago")
				{
					sSecuenciaPago = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Reverso")
				{
					sRespuestaReverso = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
			}
		}

		public void obtenerJsonPagoEP(string xml, out string ReverseCode, out string RestCode, out string MappedRespCode, out string Respuesta,
			out string sSecuenciaPago, out string sRespuestaReverso)
		{
			XmlDocument xmlDoc = new XmlDocument();
			RestCode = ""; MappedRespCode = ""; Respuesta = ""; sSecuenciaPago = ""; sRespuestaReverso = ""; ReverseCode = "";

			xmlDoc.LoadXml(xml);

			XmlNodeList respuestahead = xmlDoc.GetElementsByTagName("HField");
			for (int i = 0; i < respuestahead.Count; i++)
			{
				if (respuestahead[i].Attributes.GetNamedItem("name").InnerText == "RetCode")
				{
					RestCode = respuestahead[i].Attributes.GetNamedItem("value").InnerText;
				}

				if (respuestahead[i].Attributes.GetNamedItem("name").InnerText == "Reverse")
				{
					ReverseCode = respuestahead[i].Attributes.GetNamedItem("value").InnerText;
				}

			}

			XmlNodeList respuesta = xmlDoc.GetElementsByTagName("DField");

			for (int i = 0; i < respuesta.Count; i++)
			{
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Respuesta")
				{
					Respuesta = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MappedRespCode")
				{
					MappedRespCode = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "sSecuenciaPago")
				{
					sSecuenciaPago = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Reverso")
				{
					sRespuestaReverso = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
			}
		}

		public void guardarPagoAgil(DatosTransaRevePago datosTransaRevePago, DatosComision datosComision, DatosNotaCredito datosNotaCredito,
			DatosTransaccion datosTransaccion, string TrnCode, string secuenciaTran, List<Rubros> rubros, string sParametrosServicio,
			out string respCode, out string mappedRespCode, out string respuesta, out string secuenciaPago, out string respuestaReverso)
		{
			string stringTransaRevePago = this.encriptarJson(datosTransaRevePago);
			string stringComision = this.encriptarJson(datosComision);
			string stringNotaCredito = this.encriptarJson(datosNotaCredito);
			string stringTransaccion = this.encriptarJson(datosTransaccion);
			sParametrosJSON sParametrosJSON = new sParametrosJSON();
			// para macas pendiente
			// List<Rubros> listrubros = new List<Rubros>();
			// listrubros.Add(rubros);
			// sParametrosJSON.rubros = listrubros;
			sParametrosJSON.rubros = rubros;
			string stringParametrosJSON = this.encriptarJson(sParametrosJSON);

			WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();

			/*ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			XmlDocument SOAPReqBody = new XmlDocument();
			// pendiente de validar campo ValueTrn
			SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""5"" type=""i16"" />
									<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
									<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
									<HField name=""MsgType"" value=""1"" type=""i16"" />
									<HField name=""TrnCode"" value=""" + TrnCode + @""" />
									<HField name=""ValueTrn"" value=""0"" type=""f"" />
									<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
									<HField name=""RetCode"" value=""999"" type=""i32"" />
									<HField name=""Reverse"" value=""0"" type=""b"" />
									<HField name=""ValueTrn"" value=""" + datosTransaccion.sTotalPagar + @""" type=""f"" />
									<HField name=""TerminalId"" value=""0"" />
									<HField name=""CardNumber"" value=""" + datosTransaccion.sCodigoSocio + @""" />
									<HField name=""AuthNumber"" value=""" + secuenciaTran + @""" />
								</Header >
								<Data>
									<DField name=""TypeServiceCore"" value=""3000"" />
									<DField name=""TypeService"" value = ""2000"" />
									<DField name=""DatosTransaRevePago"" value=""" + stringTransaRevePago + @""" />
									<DField name=""DatosComision"" value=""" + stringComision + @""" />
									<DField name=""DatosNotaCredito"" value=""" + stringNotaCredito + @""" />
									<DField name=""DatosTransaccion"" value=""" + stringTransaccion + @""" />
									<DField name=""DatosReverso"" value="""" />
									<DField name=""DtSeries"" value="""" />
									<DField name=""DtDinero"" value="""" />
									<DField name=""sParametrosJSON"" value=""" + stringParametrosJSON + @""" />
									<DField name=""ChannelName"" value=""APP"" />
									<DField name=""sSecuenciaPago"" value=""" + secuenciaTran + @""" />
									<DField name=""ReferenceInput"" value=""" + rubros[0].DeudaId + @""" />
									<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
								</Data>
							</ExtremeMsg>");
			XmlDocument ds = SOAPReqBody;
			string sRespCode, sMappedRespCode, sRespuesta, sSecuenciaPago, sRespuestaReverso = "";
			//Console.WriteLine("EXTREME TRAMA: {0} |||| }", SOAPReqBody.InnerXml);
			string respues = wsConsulta.Execute(SOAPReqBody.InnerXml);
			obtenerJsonPago(respues, out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso);
			respCode = sRespCode;
			mappedRespCode = sMappedRespCode;
			respuesta = sRespuesta;
			secuenciaPago = sSecuenciaPago;
			respuestaReverso = sRespuestaReverso;
		}

	}
}