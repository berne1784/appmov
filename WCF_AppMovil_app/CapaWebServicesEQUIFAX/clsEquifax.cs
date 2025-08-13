using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ServiceModel;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Channels;
using System.Diagnostics;
using CapaDatos;

namespace CapaWebServicesEQUIFAX
{
    public class clsEquifax
    {

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        string sError, sPVError;

        string[] datosConexionBD = new string[3];
        public void Conexion()
        {
            /*
             * datosConexionBD[0] --> sUsuario
             * datosConexionBD[1] --> sContrasena
             * datosConexionBD[2] --> sServer
             */
            clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
        }

        public void ObtenerInformacion(string sUsuario, string sClave, string sTipoDocumentoTitular, string sNumeroDocumentoTitular,
                                       string sTipoConsulta, decimal sIngresos, decimal sGastosHogar, decimal sGastosFinancieroInterno,
                                       string sTipoVivienda, string sTipoCredito, decimal sMonto, int sPlazo, string sTipoDocumentoConyuge,
                                       string sNumeroDocumentoConyuge, string tasa, string codigoSocio, decimal montoOrig, out DataSet ds,  out string sMensajeError, out int sIdConsulta,
                                       string codigoUsuario = "3", int codigoCanal = 1)
        {
            sMensajeError = "";
            string xmlRequest = "";
            string xmlResult = "";
            sIdConsulta = 0;
            ds = null;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            try
            {
                EQUIFAXObtenerReporte.wsCREA WS = new EQUIFAXObtenerReporte.wsCREA();
                EQUIFAXObtenerReporte.CabeceraCR DatosCabecera = new EQUIFAXObtenerReporte.CabeceraCR();


                DatosCabecera.Usuario = sUsuario;
                DatosCabecera.Clave = sClave;
                //sNumeroDocumentoTitular = "0103761987";

                WS.CabeceraCRValue = DatosCabecera;

                ds = WS.ObtenerReporte(DatosCabecera, sTipoDocumentoTitular, sNumeroDocumentoTitular,
                                               sTipoConsulta, sIngresos, sGastosHogar, sGastosFinancieroInterno,
                                               sTipoVivienda, sTipoCredito, sMonto, sPlazo, sTipoDocumentoConyuge,
                                               sNumeroDocumentoConyuge, tasa, out sIdConsulta, out sMensajeError,
                                               out xmlRequest, out xmlResult);

                string sScoreObtenido;
                string sSegmentacion;
                string sResultado;

                //Guarda la Consulta
                if (sMensajeError.Length == 0)
                {
                    Conexion();

                    sScoreObtenido = "0";
                    if (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("ScoreDeudor"))
                    {
                        sScoreObtenido = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreDeudor"].ToString().Trim().ToUpper() == "SIN SCORE" ? "0" : ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["ScoreDeudor"].ToString().Trim();
                    }

                    sSegmentacion = "";
                    if (ds.Tables["ResultadoSegmentacionCREA"].Columns.Contains("SegmentacionCliente"))
                    {
                        sSegmentacion = ds.Tables["ResultadoSegmentacionCREA"].Rows[0]["SegmentacionCliente"].ToString().Trim().ToUpper();
                    }

                    sResultado = sScoreObtenido == "0" ? "sPVError: Ha ocurrido un error al guardar la Información de EQUIFAX ":"OK|"+ sSegmentacion;

                    //Graba el resultado equifax antes de grabar todo el detalle
                    if (new clsProcedimientosEquifax(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarTablasEquifax("1", codigoSocio, montoOrig.ToString(), sPlazo.ToString(), sScoreObtenido,"APP", sResultado, out sError))
                    {
                       
                            sMensajeError = "";
                            if (sError.Length == 0)
                            {
                                sMensajeError = "";
                            }
                            else
                            {
                                sMensajeError = "sError : Ha ocurrido un error al momento de guardar la informacion de EQUIFAX ";
                                log.Error("|DOCUMENTO_TITULAR: " + sNumeroDocumentoTitular + " |ERROR: " + sError + " |TIPO_ERROR: ERROR AL GUARDAR");
                            }
                       
                    }
                    else
                    {
                        sMensajeError = "Ha ocurrido un error al guardar la Información de EQUIFAX ";
                    }

                    //Graba la consulta Equifax
                    if (new clsProcedimientosEquifax(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]).GuardarConsultaEquifaxCredito(
                        sIdConsulta.ToString(), xmlRequest, xmlResult, sMensajeError, sTipoDocumentoTitular, codigoUsuario, ds,
                        codigoCanal, out sPVError, out sError))
                    {
                        if (sPVError.Length == 0)
                        {
                            sMensajeError = "";
                            if (sError.Length == 0)
                            {
                                sMensajeError = "";
                            }
                            else
                            {
                                sMensajeError = "sError : Ha ocurrido un error al momento de guardar la informacion de EQUIFAX ";
                                log.Error("|DOCUMENTO_TITULAR: " + sNumeroDocumentoTitular + " |ERROR: " + sError + " |TIPO_ERROR: ERROR AL GUARDAR");
                            }
                        }
                        else
                        {
                            sMensajeError = "sPVError : Ha ocurrido un error al momento de guardar la informacion de EQUIFAX ";
                            log.Error("|DOCUMENTO_TITULAR: " + sNumeroDocumentoTitular + " |ERROR: " + sPVError + " |TIPO_ERROR: ERROR BD AL GUARDAR");
                        }

                    }
                    else
                    {
                        sMensajeError = "Ha ocurrido un error al guardar la Información de EQUIFAX ";
                    }
                }
                else
                {
                    sMensajeError = "Ha ocurrido un error al guardar la Información de EQUIFAX ";

                    if (sPVError.Length > 0)
                    {
                        log.Error("|DOCUMENTO_TITULAR: " + sNumeroDocumentoTitular + " |ERROR: " + sPVError + " |TIPO_ERROR: ERROR BD AL GUARDAR");
                    }

                    if (sError.Length > 0)
                    {
                        log.Error("|DOCUMENTO_TITULAR: " + sNumeroDocumentoTitular + " |ERROR: " + sError + " |TIPO_ERROR: ERROR AL GUARDAR");
                    }
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sMensajeError = "Exception :  CONSULTA EXQUIFAX WS" + "<br>" +
                                "Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }
    }
}
