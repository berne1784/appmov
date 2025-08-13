using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CapaDeDatosExtremeMediator
{
	public class clsPagoDirectoWS
	{
		log4net.ILog log = log4net.LogManager.GetLogger(typeof(clsPagoDirectoWS));

		public void realizarPagoDirecto(string terminal, string codTransaccion,
									//data
									string codSocio,
									string nomSocio, string cedSocio, string nomRec, string cedRec, string telSocio, string servicio,
									string ipmaquina, string senderord, string senderrec, string secuenciaPagoDirecto, string valorTransfer,
									string numCuentaOrd, string numCuentaRec, string tipoCuentaRec, string ciudadOrd, string codUsuario,
									string telefonoRec, string codEndToEndId, string idMgeOrg, string obervacion,
									//respuesta
									out string sRetCode, out string sMensajeCore, out string sMappedRespCode, out string sMsgErr,
									out string sRespuestaReverso, out string sNumTrans, out string sCodTRansaccion, out string sNomRec,
									out string sPhoneRec, out string sOrgnEndToEndId, out string sIdMgeOrg, out string idNotification)
		{
			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			string dateLimit = DateTime.Now.ToString("yyyyMMdd");

			string fechaOpe = DateTime.Now.ToString("yyyyMMddhhmmss");

			//double valortransferir = double.Parse(svalorTransfer);

			WSPagoDeServicios.Service1Client wsConsulta = new WSPagoDeServicios.Service1Client();

		/*	ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
			System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
			{
				return true; // **** Always accept
			};
			ServicePointManager.Expect100Continue = true;
			// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;*/

			//WSDebugEM.Service1Client wsDebug = new WSDebugEM.Service1Client();
			XmlDocument SOAPReqBody = new XmlDocument();

			SOAPReqBody.LoadXml(@"<ExtremeMsg>  
									<Header>
										<HField name=""TraceId"" value=""0"" type=""i64"" />
            							<HField name=""EntityId"" value=""1"" type=""i16"" />
            							<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
            							<HField name=""ChannelId"" value=""5"" type=""i16"" />
            							<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
            							<HField name=""TerminalId"" value=""CanalAPP"" />
										<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
            							<HField name=""MsgType"" value=""1"" type=""i16"" />
										<HField name=""ValueTrn"" value=""" + valorTransfer + @""" type=""f"" />
            							<HField name=""TrnCode"" value=""" + codTransaccion + @""" />
            							<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
            							<HField name=""RetCode"" value=""0"" type=""i32"" />
										<HField name=""CardNumber"" value=""" + codSocio + @""" />
										<HField name=""AuthNumber"" value=""" + secuenciaPagoDirecto + @""" />
								  </Header>
								  <Data >
										<DField name=""typeTrx"" value=""Ord""/>
										<DField name=""app"" value=""MOVIL"" />
										<DField name=""servicio"" value=""" + servicio + @""" />
										<DField name=""OtherId"" value=""" + ipmaquina + @""" />
										<DField name=""sender"" value=""" + senderord + @""" />
										<DField name=""receiver"" value=""" + senderrec + @""" />
										<DField name=""opeDate"" value=""" + fechaOpe + @""" />
										<DField name=""TxId"" value=""" + secuenciaPagoDirecto + @""" />
										<DField name=""cityRef"" value=""" + ciudadOrd + @""" />
										<DField name=""valTrx"" value=""" + valorTransfer + @""" />
										<DField name=""revRsn"" value="""" />
										<DField name=""dateLimit"" value=""" + dateLimit + @"""/>
										<DField name=""nomOrd"" value=""" + nomSocio + @""" />
										<DField name=""cedOrd"" value=""" + cedSocio + @""" />
										<DField name=""phoneOrd"" value=""" + telSocio + @""" />
										<DField name=""dbtrAcct"" value=""" + numCuentaOrd + @""" />
										<DField name=""typeAcctOrd"" value=""ca"" />
										<DField name=""nomRec"" value=""" + nomRec + @""" />
										<DField name=""cedRec"" value=""" + cedRec + @""" />
										<DField name=""cdtrAcct"" value=""" + numCuentaRec + @""" />
										<DField name=""phoneRec"" value=""" + telefonoRec + @""" />
										<DField name=""typeAcctRec"" value=""" + tipoCuentaRec + @""" />
										<DField name=""codUsuario"" value=""" + codUsuario + @""" />
										<DField name=""IpOrdenante"" value=""" + terminal + @""" />
										<DField name=""orgnlEndToEndId"" value="""+ codEndToEndId + @""" />
										<DField name=""idMgeOrg"" value=""" + idMgeOrg + @""" />
										<DField name=""respCodeRec"" value="""" />
										<DField name=""respDesRec"" value="""" />
										<DField name=""fcontable"" value="""" />
										<DField name=""observacion"" value="""+ obervacion + @""" />
							  </Data >
							</ExtremeMsg > ");

			string respuesta = wsConsulta.Execute(SOAPReqBody.InnerXml);
			log.Info("Respuesta de Pago Directo: " + respuesta);
			obtenerJsonPD(respuesta, out sRetCode, out sMensajeCore, out sMappedRespCode, out sMsgErr, out sRespuestaReverso, 
				out sNumTrans, out sCodTRansaccion, out sNomRec, out sPhoneRec, out sOrgnEndToEndId, out sIdMgeOrg, out idNotification);
		}

		
		public void obtenerJsonPD(string xml, out string RetCode, out string MensajeCore, out string MappedRespCode, out string MsgErr,
										out string RespuestaReverso, out string NumTrans, out string CodTRansaccion, out string nombreReceptor,
										out string telefonoReceptor, out string orgnEndToEndId, out string idMgeOrg, out string idNotificacion)
		{

			XmlDocument xmlDoc = new XmlDocument();
			RetCode = ""; MappedRespCode = ""; MensajeCore = ""; MsgErr = ""; RespuestaReverso = ""; NumTrans = ""; 
			CodTRansaccion = ""; nombreReceptor = ""; telefonoReceptor = ""; orgnEndToEndId = ""; idMgeOrg = ""; idNotificacion = "";

			xmlDoc.LoadXml(xml);

			XmlNodeList respuestaCode = xmlDoc.GetElementsByTagName("HField");

			for (int i = 0; i < respuestaCode.Count; i++)
			{
				if (respuestaCode[i].Attributes.GetNamedItem("name").InnerText == "RetCode")
				{
					RetCode = respuestaCode[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuestaCode[i].Attributes.GetNamedItem("name").InnerText == "Reverse")
				{
					RespuestaReverso = respuestaCode[i].Attributes.GetNamedItem("value").InnerText;
				}
			}

			XmlNodeList respuesta = xmlDoc.GetElementsByTagName("DField");
			for (int i = 0; i < respuesta.Count; i++)
			{
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MensajeCore")
				{
					MensajeCore = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MappedRespCode")
				{
					MappedRespCode = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MsgErr")
				{
					MsgErr = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "sNumTrans")
				{
					NumTrans = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "RetCodBR")
				{
					CodTRansaccion = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "nomRec")
				{
					nombreReceptor = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "phoneRec")
				{
					telefonoReceptor = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "orgnlEndToEndId")
				{
					orgnEndToEndId = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "idMgeOrg")
				{
					idMgeOrg = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "idNotification")
				{
					idNotificacion = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
			}
		}
	}

}
