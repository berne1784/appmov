using CapaDatosTarjetasDeCredito.Modelos;
using System;
using System.Diagnostics;

namespace CapaDatosTarjetasDeCredito
{
    public class clsConsumeWSCaptec
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        #region CONSULTAR CLIENTE
        public RespVerificaCliente ConsultarClienteTarjeta(string URL, string sUsuario, string sContrasena, string sIdentificacion, out string sMensaje, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";
            sMensaje = "";

            string sRespuesta;

            try
            {
                RespVerificaCliente verificaCliente = null;
                (new clsWSCaptec())._ConsumirWebServices(URL + "servicio_tarjeta_principal.php?wsdl", sUsuario, sContrasena, "BuscaClientePrincipal", "cedula", sIdentificacion,
                                                         out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuesta.IndexOf("</return>");

                    sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '/' };
                    string[] words = sRespuesta.Split(delimiterChars);

                    char[] sChars = { '|' };
                    string[] sCharsVerificar = words[0].Split(sChars);

                    if (sCharsVerificar.Length != 1)
                    {
                        verificaCliente = new RespVerificaCliente();
                        if (sCharsVerificar[0].Length == 0)
                            sMensaje = "Código del cliente<br>";
                        else
                            verificaCliente.sCodCliente = sCharsVerificar[0];//--Codigo Cliente

                        if (sCharsVerificar[1].Length == 0)
                            sMensaje = sMensaje + "Estado del cliente<br>";
                        else
                            verificaCliente.sEstado = sCharsVerificar[1];//--Estado

                        if (sCharsVerificar[2].Length == 0)
                            sMensaje = sMensaje + "Tipo identificación<br>";
                        else
                            verificaCliente.sTipoIdentificacion = sCharsVerificar[2];//--Tipo Identificacion

                        if (sCharsVerificar[3].Length == 0)
                            sMensaje = sMensaje + "Número de identificación<br>";
                        else
                            verificaCliente.sNumeroIdentificacion = sCharsVerificar[3];//--Numero Identificacion

                        if (sCharsVerificar[4].Length == 0)
                            sMensaje = sMensaje + "Primer nombre<br>";
                        else
                            verificaCliente.sPrimerNombre = sCharsVerificar[4];//--Primer Nombre

                        if (sCharsVerificar[5].Length == 0)
                            sMensaje = sMensaje + "Segundo nombre<br>";
                        else
                            verificaCliente.sSegundoNombre = sCharsVerificar[5];//--Segundo Nombre

                        if (sCharsVerificar[6].Length == 0)
                            sMensaje = sMensaje + "Primer apellido<br>";
                        else
                            verificaCliente.sPrimerApellido = sCharsVerificar[6];//--Primer Apellido

                        if (sCharsVerificar[7].Length == 0)
                            sMensaje = sMensaje + "Segundo apellido<br>";
                        else
                            verificaCliente.sSegundoApellido = sCharsVerificar[7];//--Segundo Apellido

                        try
                        {
                            if (sCharsVerificar[8].Length == 0)
                                sMensaje = sMensaje + "Genero<br>";
                            else
                                verificaCliente.sGenero = sCharsVerificar[8];//--Genero
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código del genero no existe o es incorrecto Codigo: " + sCharsVerificar[8] + "<br>";
                        }

                        if (sCharsVerificar[9].Length == 0)
                            sMensaje = sMensaje + "Fecha nacimiento<br>";
                        else
                            verificaCliente.sFechaNacimiento = sCharsVerificar[9];//--Fecha Nacimiento

                        try
                        {
                            if (sCharsVerificar[10].Length == 0)
                                sMensaje = sMensaje + "Estado Civil<br>";
                            else
                                verificaCliente.sCodEstadoCivil = sCharsVerificar[10];//--Codigo Estado Civil
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código del estado civil no existe o es incorrecto. Codigo: " + sCharsVerificar[10] + "<br>";
                        }


                        if (sCharsVerificar[11].Length == 0)
                            sMensaje = sMensaje + "Correo electrónico<br>";
                        else
                            verificaCliente.sCorreoElectronico = sCharsVerificar[11];//--Correo electronico

                        try
                        {
                            if (sCharsVerificar[12].Length == 0)
                                sMensaje = sMensaje + "Profesión<br>";
                            else
                                verificaCliente.sCodProfesion = sCharsVerificar[12];//--Codigo Profesion
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código de profesión no existe o es incorrecto. Codigo: " + sCharsVerificar[12] + "<br>";
                        }


                        try
                        {
                            if (sCharsVerificar[13].Length == 0)
                                sMensaje = sMensaje + "Nivel academico<br>";
                            else
                                verificaCliente.sCodNivelAcademico = sCharsVerificar[13];//--Codigo Nivel Academico
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código del nivel academico no existe o es incorrecto. Codigo: " + sCharsVerificar[13] + "<br>";
                        }


                        try
                        {
                            if (sCharsVerificar[14].Length == 0)
                                sMensaje = sMensaje + "Situacion actual<br>";
                            else
                                verificaCliente.sCodSituacionActual = sCharsVerificar[14];//--Codigo Situacion Actual
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código de situación actual no existe o es incorrecto. Codigo: " + sCharsVerificar[14] + "<br>";
                        }

                        try
                        {
                            if (sCharsVerificar[15].Trim().Length == 0)
                                sMensaje = sMensaje + "Actividad económica<br>";
                            else
                                verificaCliente.sCodActividadEconomica = sCharsVerificar[15];//--Codigo actividad economica
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código de actividad económica no existe o es incorrecto. Codigo: " + sCharsVerificar[15] + "<br>";
                        }

                        try
                        {
                            if (sCharsVerificar[16].Trim().Length == 0)
                                sMensaje = sMensaje + "Nacionalidad<br>";
                            else
                                verificaCliente.sCodNacionalidad = sCharsVerificar[16];//--Codigo Nacionalidad
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código de nacionalidad no existe o es incorrecto. Codigo: " + sCharsVerificar[15] + "<br>";
                        }


                        try
                        {
                            if (sCharsVerificar[17].Length == 0)
                                sMensaje = sMensaje + "País<br>";
                            else
                                verificaCliente.sCodPais = sCharsVerificar[17];//--Codigo Pais
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código de país no existe o es incorrecto. Codigo: " + sCharsVerificar[16] + "<br>";
                        }

                        try
                        {
                            if (sCharsVerificar[18].Length == 0)
                                sMensaje = sMensaje + "Provincia<br>";
                            else
                                verificaCliente.sCodProvincia = sCharsVerificar[18];//--Codigo Provincia
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código de provincia no existe o es incorrecto. Codigo: " + sCharsVerificar[17] + "<br>";
                        }

                        try
                        {
                            if (sCharsVerificar[19].Length == 0)
                                sMensaje = sMensaje + "Ciudad<br>";
                            else
                                verificaCliente.sCodCiudad = sCharsVerificar[19];//--Codigo Ciudad
                        }
                        catch (Exception ex)
                        {
                            sMensaje = sMensaje + "El código de ciudad no existe o es incorrecto. Codigo: " + sCharsVerificar[18] + "<br>";
                        }
                        return verificaCliente;
                    }
                    else
                    {
                        sMensajeError = sRespuesta;
                        return verificaCliente;
                    }
                }
                else
                {
                    return verificaCliente;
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

                sEtiqueta = "EXCEPTION WS CAPTEC : CONSULTAR CLIENTE";
                sMensajeError = "Ha ocurrido un error al momento de procesar la información.";
                string sMensajeErrorLog = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
                log.Error(sEtiqueta + "\n" + sMensajeErrorLog);
                return null;
            }
        }
        #endregion

        public static String LogRequest(string codigoSocio, string sSoapAction, string sTipoElemento, string sDatos, string sError)
        {
            String request = String.Format("REQUEST:----------> |CODIGO_SOCIO: {0}::SOAPACTION: {1}::TIPO_ELEMENTO: {2}::DATA: {3}::ERROR: {4}\n",
                codigoSocio, sSoapAction, sTipoElemento, sDatos, sError);
            return request;
        }

        public static String LogResponse(string codigoSocio, string sSoapAction, string sTipoElemento, string sMsgResponse, string sError)
        {
            String request = String.Format("RESPONSE:----------> |CODIGO_SOCIO: {0}::SOAPACTION: {1}::TIPO_ELEMENTO: {2}::DATA: {3}::ERROR: {4}\n",
               codigoSocio, sSoapAction, sTipoElemento, sMsgResponse, sError);
            return request;

        }
    }
}
