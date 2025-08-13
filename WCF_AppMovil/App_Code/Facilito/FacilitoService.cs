using CapaModelo;
using CapaSeguridades;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.ServiceModel.Activation;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class FacilitoService : IFacilitoService
{
    clsRespuesta sRespuestaWCF = new clsRespuesta();
    RecursosSmart sRecursosSmart = new RecursosSmart();
    CultureInfo culture = new CultureInfo("es-MX");
    Usuario user = new Usuario();
    string sError, sPVError, sPV_Error, sCodigoMensaje, sMensaje;

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsFacilitoJSON GuardarConsultaMoronaV2(string idProducto, string sCodigoProducto, string sNumeroCelular)
    {
        clsFacilitoJSON sDatoSalida = new clsFacilitoJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sNumeroSecuencia, sCodigoError, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoTransaccionProd = "", sDatoFactura = "";

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, mensajeError;

        try
        {
            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al consultar informacion de pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede realizar la Consulta debido a que no existe la secuencia.";

                    sDatoSalida.sRespuesta = sRespuesta;
                    return sDatoSalida;
                }
            }
            else
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al consultar informacion de pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sCodigoTransaccionProd = sTipoTrxConsulta;
                sDatoFactura = sIdAuxiliar;
            }
            else
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al consultar informacion de pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.GuardarConsultaV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, "", "", int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sCodigoTransaccionProd,
                             sDatoFactura, "0", "", DateTime.Now.ToString("yyyyMMdd"), DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(sOperadora),
                             sCodigoProducto.Substring(0, 10), sNumeroCelular, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), 0, 0, 0, "3", "1", "1", "1", "1", "C", "",

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("< ", "<");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace(" >", ">");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("</ ", "</");

                int iposXPRIO = 0, iposXPER = 0, iposXDES = 0, iposXMED = 0, iposXVALPAG = 0, iposXIDPAG = 0, iposXMESPAG = 0, iposXINFTRA = 0, iposXINFTRASAL = 0, iposXINFTRAFIR = 0;
                int iposYPRIO = 0, iposYPER = 0, iposYDES = 0, iposYMED = 0, iposYVALPAG = 0, iposYIDPAG = 0, iposYMESPAG = 0, iposYINFTRA = 0, iposYINFTRASAL = 0, iposYINFTRAFIR = 0;

                int aux1 = 0;
                string[] sRubros = sXML_DATA_OUT.Split(new String[] { "<RUBRO>" }, StringSplitOptions.None);

                aux1 = sRubros.Length - 1;
                for (int i = 0; i < sRubros.Length; i++)
                {
                    if (aux1 == i)
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i];
                    else
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i] + "</XML_DATA>";
                }

                sDatoSalida.ListaRubrosGadMorona = new List<RubroGadMorona>();

                for (int i = 0; i < sRubros.Length; i++)
                {
                    iposXPRIO = sRubros[i].IndexOf("<PRIORIDAD>") + 11;
                    iposYPRIO = sRubros[i].IndexOf("</PRIORIDAD>");
                    if (iposYPRIO == -1)
                    {
                        iposXPRIO = 0;
                        iposYPRIO = 0;
                    }

                    iposXPER = sRubros[i].IndexOf("<PERIODO>") + 9;
                    iposYPER = sRubros[i].IndexOf("</PERIODO>");
                    if (iposYPER == -1)
                    {
                        iposYPER = 0;
                        iposXPER = 0;
                    }

                    iposXDES = sRubros[i].IndexOf("<DESCRIPCION>") + 13;
                    iposYDES = sRubros[i].IndexOf("</DESCRIPCION>");
                    if (iposYDES == -1)
                    {
                        iposYDES = 0;
                        iposXDES = 0;
                    }

                    iposXMED = sRubros[i].IndexOf("<MEDIDOR>") + 9;
                    iposYMED = sRubros[i].IndexOf("</MEDIDOR>");
                    if (iposYMED == -1)
                    {
                        iposYMED = 0;
                        iposXMED = 0;
                    }

                    iposXVALPAG = sRubros[i].IndexOf("<VALOR_PAGADO>") + 14;
                    iposYVALPAG = sRubros[i].IndexOf("</VALOR_PAGADO>");
                    if (iposYVALPAG == -1)
                    {
                        iposYVALPAG = 0;
                        iposXVALPAG = 0;
                    }

                    iposXIDPAG = sRubros[i].IndexOf("<ID_PAGO>") + 9;
                    iposYIDPAG = sRubros[i].IndexOf("</ID_PAGO>");
                    if (iposYIDPAG == -1)
                    {
                        iposYIDPAG = 0;
                        iposXIDPAG = 0;
                    }

                    iposXMESPAG = sRubros[i].IndexOf("<MES_PAGO>") + 10;
                    iposYMESPAG = sRubros[i].IndexOf("</MES_PAGO>");
                    if (iposYMESPAG == -1)
                    {
                        iposYMESPAG = 0;
                        iposXMESPAG = 0;
                    }

                    iposXINFTRA = sRubros[i].IndexOf("<INFO_TRAMA>") + 12;
                    iposYINFTRA = sRubros[i].IndexOf("</INFO_TRAMA>");
                    if (iposYINFTRA == -1)
                    {
                        iposYINFTRA = 0;
                        iposXINFTRA = 0;
                    }

                    iposXINFTRASAL = sRubros[i].IndexOf("<INFO_TRAMA_SALT>") + 17;
                    iposYINFTRASAL = sRubros[i].IndexOf("</INFO_TRAMA_SALT>");
                    if (iposYINFTRASAL == -1)
                    {
                        iposYINFTRASAL = 0;
                        iposXINFTRASAL = 0;
                    }

                    iposXINFTRAFIR = sRubros[i].IndexOf("<INFO_TRAMA_FIRMA>") + 18;
                    iposYINFTRAFIR = sRubros[i].IndexOf("</INFO_TRAMA_FIRMA>");
                    if (iposYINFTRAFIR == -1)
                    {
                        iposYINFTRAFIR = 0;
                        iposXINFTRAFIR = 0;
                    }

                    sDatoSalida.ListaRubrosGadMorona.Add(new RubroGadMorona
                    {
                        Prioridad = sRubros[i].Substring(iposXPRIO, iposYPRIO - iposXPRIO),
                        Periodo = sRubros[i].Substring(iposXPER, iposYPER - iposXPER),
                        Descripcion = sRubros[i].Substring(iposXDES, iposYDES - iposXDES),
                        Medidor = sRubros[i].Substring(iposXMED, iposYMED - iposXMED),
                        ValorPagado = Convert.ToDecimal(sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG).Length == 0 ? "0" : sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG), new CultureInfo("en-US")),
                        IdPago = sRubros[i].Substring(iposXIDPAG, iposYIDPAG - iposXIDPAG),
                        MesPago = sRubros[i].Substring(iposXMESPAG, iposYMESPAG - iposXMESPAG),
                        InfoTrama = sRubros[i].Substring(iposXINFTRA, iposYINFTRA - iposXINFTRA),
                        InfoTramaSalt = sRubros[i].Substring(iposXINFTRASAL, iposYINFTRASAL - iposXINFTRASAL),
                        InfoTramaFirma = sRubros[i].Substring(iposXINFTRAFIR, iposYINFTRAFIR - iposXINFTRAFIR),
                        Xml = sRubros[i]
                    });
                }

                sDatoSalida.SecuenciaConsulta = sSECUENCIA_ADQUIRENTE;
                sDatoSalida.NombreDuenio = sNOMBRE;
                sDatoSalida.CedulaRUCDuenio = sCEDULARUC;
                sDatoSalida.ValorPagado = sVALOR_TOTAL;
                sDatoSalida.ValorComision = sCOMISION;
                sDatoSalida.XMLDATA = sXML_DATA_OUT;

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }
            else
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al consultar informacion de pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al consultar informacion de pago.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sDatoSalida.sRespuesta = sRespuesta;
            return sDatoSalida;
        }
    }

    public clsFacilitoGuardarPago RegistrarPagoMoronaV2(string idProducto, string sCodigoProducto, string sXML_DATA, string sTipoServicio, string sCedula,
                                                string sNombreDuenio, string sNumeroCelular, decimal sValorPagado, decimal sValorComision,
                                                decimal sValorTotal, string sSecuenciaAdquiConsul, string sNombreProducto, string sNumCuentaDepositoSocio,
                                                string sServicio, string sPlataforma, string sCodigoMaquina)
    {
        clsFacilitoGuardarPago sRespuestaPago = new clsFacilitoGuardarPago();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        var recursosJWT = new RecursosJWT();
        var ctaValida = recursosSocios.ValidarCuentaSocio(sNumCuentaDepositoSocio, "1", recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVError);
        if (!ctaValida)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = sPVError;
            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }

        if (sValorPagado < 0 || sValorComision < 0 || sValorTotal < 0)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = "Los valores del pago no deben ser negativos";
            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoError;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string mensajeError;

        bool envioMail;

        try
        {
            if (sCedula == null || sCedula.Length == 0)
            {
                // Si no hay cedula se agrega la cedula del socio.
                sCedula = recursosJWT.ObtenerDatosJWT().Id;
            }

            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al realizar el pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;

                return sRespuestaPago;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede registrar el pago debido a que no existe la secuencia.";

                    sRespuestaPago.sRespuesta = sRespuesta;
                    return sRespuestaPago;
                }
            }
            else
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al realizar el pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensaje;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al realizar el pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }


            //****incluir esta validacion en la APP
            if (sTipoServicio == "1") //--1 recargas 2 Planes 3 Etapa 4 Empresa Electrica 99 Etafashion
            {
                sXML_DATA = null;
                sValorPagado = sValorTotal;
                sValorComision = 0;
            }

            if (sCodigoProductoTRX.Length == 0 || sCodigoTransaccionTRX.Length == 0 || sCodigoConceptoTRX.Length == 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "Mensaje";
                sRespuesta.DescripcionError = "" + "No existe configurado las transacciones para realizar el pago.";

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }


            //*************OBTENEMOS EL CODIGO DE AL SUCURSAL DEL SOCIO****
            string sCodigoSucursal = recursosJWT.ObtenerDatosJWT().CodigoSucursal.ToString();
            if (sCodigoSucursal.Length == 0)
                sCodigoSucursal = "1";

            //  Socio socio = new RecursosSocios().ObtenerDatosSocio(sCodigoSocio.ToString());
            ///  EnvioMail enviomail = UtilsFacilito.ObtenerDatosEmail(sNumeroSecuencia.ToString(), sCodigoSocio.ToString());

            UtilsFacilito.GuardarPagoReversoV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, "", sXML_DATA, int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sTipoTrxPago, sTipoTrxReverso,
                             sIdAuxiliar, "0", "", DateTime.Now.ToString("yyyyMMdd"), DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", sNombreDuenio, "0", "0", int.Parse(sOperadora),
                             sCodigoProducto.Substring(0, 10), sNumeroCelular, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), sValorPagado, sValorComision, sValorTotal,
                             "3", "1", sCodigoSucursal, "1", "APP", "P", sSecuenciaAdquiConsul, "",

                             sServicio, sPlataforma, sCodigoMaquina, decimal.Parse(recursosJWT.ObtenerDatosJWT().CodigoSocio),

                             // socio.Email, socio.Nombres + socio.Apellidos, socio.Id, socio.Celular, enviomail.NombreProducto, enviomail.FechaIngreso, enviomail.secuencia_switch_ret,

                             //---Datos Transacciones
                             "1", "1", sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX,
                             "", sNumCuentaDepositoSocio, sCedula, "SERVICIO-TRAMA-APP" + sNumeroSecuencia, sValorTotal,
                             "0", "Servicio:" + sCodigoProducto + "-" + sNombreProducto + "Nombre: " + sNombreDuenio + "Id:" + sCedula + "Ref:" + sNumeroCelular + "-" + "Id-Trama:" + sNumeroSecuencia, sCedula, sNombreDuenio,
                             "0", null, null,
                             out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                             //-----

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                envioMail = UtilsFacilito.enviarSmsMail(sNumeroSecuencia, recursosJWT.ObtenerDatosJWT().CodigoSocio, idProducto, XML_REPLY_PAGOS);

                if (!envioMail)
                {
                    log.Error("Fallo en el envio de mensaje pero el pago se realizo con exito, verificar en los logs");

                }
                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }
            else
            {
                mensajeError = "sMensajeError : Ha ocurrido un problema al realizar el pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Exception : Ha ocurrido un problema al realizar el pago.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }
    }

    public clsFacilitoJSON ListaValoresRecargas(string sIdProducto)
    {
        return UtilsFacilito.ListaValoresRecargas(sIdProducto);
    }

    public clsFacilitoJSON ListaProductos(string sServicio)
    {
        return UtilsFacilito.ListaProductos(sServicio);
    }

    public clsFacilitoJSON ListaProductos2(string sServicio)
    {
        return UtilsFacilito.ListaProductos2(sServicio);
    }

    public clsFacilitoJSON GuardarConsultaV2(string idProducto, string sCodigoProducto, string sNumeroCelular)
    {
        clsFacilitoJSON sDatoSalida = new clsFacilitoJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sNumeroSecuencia, sCodigoError, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoTransaccionProd = "", sDatoFactura = "";

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX;
        string mensajeError;

        try
        {
            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "Datos Empresa : Ha ocurrido un problema al listar datos de empresa";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede realizar la Consulta debido a que no existe la secuencia.";

                    sDatoSalida.sRespuesta = sRespuesta;
                    return sDatoSalida;
                }
            }
            else
            {
                mensajeError = "Secuencia : Ha ocurrido un problema al generar la secuencia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sCodigoTransaccionProd = sTipoTrxConsulta;
                sDatoFactura = sIdAuxiliar;
            }
            else
            {
                mensajeError = "Info. Productos : Ha ocurrido un problema al cargar informacion de productos.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.GuardarConsultaV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, "", "", int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sCodigoTransaccionProd,
                             sDatoFactura, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(sOperadora),
                             sCodigoProducto, sNumeroCelular, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), 0, 0, 0, "3", "1", "1", "1", "1", "C", "",

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                sDatoSalida.SecuenciaConsulta = sSECUENCIA_ADQUIRENTE;
                sDatoSalida.NombreDuenio = sNOMBRE;
                sDatoSalida.CedulaRUCDuenio = sCEDULARUC;
                sDatoSalida.ValorPagado = sVALOR_TOTAL;
                sDatoSalida.ValorComision = sCOMISION;
                sDatoSalida.XMLDATA = sXML_DATA_OUT;

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }
            else
            {
                mensajeError = "Consulta Pagos : Ha ocurrido un problema al grabar consulta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "Consulta Pagos Exception : Ha ocurrido un problema al grabar consulta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sDatoSalida.sRespuesta = sRespuesta;
            return sDatoSalida;
        }
    }

    public clsFacilitoJSON GuardarConsultaRise(string idProducto, string sCodigoProducto, string sNumeroCelular, string sTipoServicio, string sTipoRubro)
    {
        clsFacilitoJSON sDatoSalida = new clsFacilitoJSON(); // A LA FECHA - GLOBAL
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sNumeroSecuencia, sCodigoError, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoTransaccionProd = "", sDatoFactura = "";

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX;

        string sRubro = "", sRubro1, sRubro2, sTtipoRubroInt, sValorTotal = "", mensajeError;
        string[] sRubros = new string[2];

        try
        {
            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "Datos empresa : Ha ocurrido un problema al obtener datos de empresa";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede realizar la Consulta debido a que no existe la secuencia.";

                    sDatoSalida.sRespuesta = sRespuesta;
                    return sDatoSalida;
                }
            }
            else
            {
                mensajeError = "Secuencia : Ha ocurrido un problema al generar secuencia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sCodigoTransaccionProd = sTipoTrxConsulta;
                sDatoFactura = sIdAuxiliar;
            }
            else
            {
                mensajeError = "Info. Producto : Ha ocurrido un problema al obtener informacion de producto.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            sCodigoProducto = sCodigoProducto.Substring(0, 10);

            UtilsFacilito.GuardarConsultaV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, "", "", int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sCodigoTransaccionProd,
                             sDatoFactura, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(sOperadora),
                             sCodigoProducto, sNumeroCelular, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), 0, 0, 0, "3", "1", "1", "1", "1", "C", "",

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                if (sTipoServicio == "6" && sCodigoProducto != "0010191011")//--- Produccion 6 cuando es RISE A LA FECHA O GLOBAL
                {
                    sXML_DATA_OUT = sXML_DATA_OUT.Replace("< ", "<");
                    sXML_DATA_OUT = sXML_DATA_OUT.Replace(" >", ">");
                    sXML_DATA_OUT = sXML_DATA_OUT.Replace("</ ", "</");

                    int iposY = 0;
                    int iposX = 0;
                    int iPosIniR1 = 0;

                    iposX = sXML_DATA_OUT.IndexOf("<RUBRO>") + 7;
                    iposY = sXML_DATA_OUT.IndexOf("</RUBRO>");

                    iPosIniR1 = iposY - iposX;

                    sRubro1 = sXML_DATA_OUT.Substring(iposX, iposY - iposX);

                    iposX = sXML_DATA_OUT.IndexOf("</RUBRO>\r\n  <RUBRO>") + 19;
                    iposY = sXML_DATA_OUT.IndexOf("</RUBRO>\r\n</XML_DATA>");

                    sRubro2 = sXML_DATA_OUT.Substring(iposX, iposY - iposX);

                    sRubros[0] = sRubro1;
                    sRubros[1] = sRubro2;

                    for (int i = 0; i < sRubros.Length; i++)
                    {
                        iposX = sRubros[i].IndexOf("<TIPO>") + 6;
                        iposY = sRubros[i].IndexOf("</TIPO>");

                        sTtipoRubroInt = sRubros[i].Substring(iposX, iposY - iposX);

                        if (sTtipoRubroInt == sTipoRubro)
                        {
                            sRubro = sRubros[i];
                            iposX = sRubros[i].IndexOf("<VALOR_PAGADO>") + 14;
                            iposY = sRubros[i].IndexOf("</VALOR_PAGADO>");

                            sValorTotal = sRubros[i].Substring(iposX, iposY - iposX);
                        }
                    }

                    sDatoSalida.SecuenciaConsulta = sSECUENCIA_ADQUIRENTE;
                    sDatoSalida.NombreDuenio = sNOMBRE;
                    sDatoSalida.CedulaRUCDuenio = sCEDULARUC;
                    sDatoSalida.ValorPagado = Convert.ToDecimal(sValorTotal, culture);
                    sDatoSalida.ValorComision = sCOMISION;
                    sDatoSalida.XMLDATA = "<XML_DATA><RUBRO>" + sRubro + "</RUBRO></XML_DATA>";
                }
                else
                {
                    sDatoSalida.SecuenciaConsulta = sSECUENCIA_ADQUIRENTE;
                    sDatoSalida.NombreDuenio = sNOMBRE;
                    sDatoSalida.CedulaRUCDuenio = sCEDULARUC;
                    sDatoSalida.ValorPagado = sVALOR_TOTAL;
                    sDatoSalida.ValorComision = sCOMISION;
                    sDatoSalida.XMLDATA = sXML_DATA_OUT;
                }

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }
            else
            {
                mensajeError = "GRABAR CONSULTA : Ha ocurrido un problema al guardar la consulta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

        }
        catch (Exception ex)
        {
            mensajeError = "EXCEPTION CONSULTA : Ha ocurrido un problema al guardar la consulta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sDatoSalida.sRespuesta = sRespuesta;
            return sDatoSalida;
        }
    }

    public clsFacilitoJSON GuardarConsultaIESS(string idProducto, string sCodigoProducto, string sReferencia)
    {
        clsFacilitoJSON sDatoSalida = new clsFacilitoJSON();
        List<clsListaRubrosIESS> sListaRubrosIESS;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sNumeroSecuencia, sCodigoError, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoTransaccionProd = "", sDatoFactura = "";

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, mensajeError;

        try
        {
            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "DATOS EMPRESA : Ha ocurrido un problema al obtener datos de empresa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede realizar la Consulta debido a que no existe la secuencia.";

                    sDatoSalida.sRespuesta = sRespuesta;
                    return sDatoSalida;
                }
            }
            else
            {
                mensajeError = "Secuencia : Ha ocurrido un problema al generar secuencia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sCodigoTransaccionProd = sTipoTrxConsulta;
                sDatoFactura = sIdAuxiliar;
            }
            else
            {
                mensajeError = "Info. Producto : Ha ocurrido un problema al obtener informacion de producto.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            sCodigoProducto = sCodigoProducto.Substring(0, 10);

            UtilsFacilito.GuardarConsultaV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, "", "", int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sCodigoTransaccionProd,
                             sDatoFactura, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(sOperadora),
                             sCodigoProducto, sReferencia, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), 0, 0, 0, "3", "1", "1", "1", "1", "C", "",

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("< ", "<");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace(" >", ">");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("</ ", "</");

                int iposYPRIO = 0, iposYPER = 0, iposYMED = 0, iposYTIP = 0, iposYFVEN = 0, iposYVALPAG = 0, iposYIDPAG = 0, iposYSECPAG = 0,
                    iposYPAGPAR = 0, iposYACC = 0, iposYCON = 0;
                int iposXPRIO = 0, iposXPER = 0, iposXMED = 0, iposXTIP = 0, iposXFVEN = 0, iposXVALPAG = 0, iposXIDPAG = 0, iposXSECPAG = 0,
                    iposXPAGPAR = 0, iposXACC = 0, iposXCON = 0;
                int aux1 = 0;
                string[] sRubros = sXML_DATA_OUT.Split(new String[] { "<RUBRO>" }, StringSplitOptions.None);

                sListaRubrosIESS = new List<clsListaRubrosIESS>();

                aux1 = sRubros.Length - 1;
                for (int i = 0; i < sRubros.Length; i++)
                {
                    if (aux1 == i)
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i];
                    else
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i] + "</XML_DATA>";
                }

                for (int i = 0; i < sRubros.Length; i++)
                {
                    iposXPRIO = sRubros[i].IndexOf("<PRIORIDAD>") + 11;
                    iposYPRIO = sRubros[i].IndexOf("</PRIORIDAD>");
                    if (iposYPRIO == -1)
                    {
                        iposXPRIO = 0;
                        iposYPRIO = 0;
                    }

                    iposXPER = sRubros[i].IndexOf("<PERIODO>") + 9;
                    iposYPER = sRubros[i].IndexOf("</PERIODO>");
                    if (iposYPER == -1)
                    {
                        iposYPER = 0;
                        iposXPER = 0;
                    }

                    iposXMED = sRubros[i].IndexOf("<MEDIDOR>") + 9;
                    iposYMED = sRubros[i].IndexOf("</MEDIDOR>");
                    if (iposYMED == -1)
                    {
                        iposYMED = 0;
                        iposXMED = 0;
                    }

                    iposXTIP = sRubros[i].IndexOf("<TIPO>") + 6;
                    iposYTIP = sRubros[i].IndexOf("</TIPO>");
                    if (iposYTIP == -1)
                    {
                        iposYTIP = 0;
                        iposXTIP = 0;
                    }

                    iposXFVEN = sRubros[i].IndexOf("<FECHA_VENCIMIENTO>") + 19;
                    iposYFVEN = sRubros[i].IndexOf("</FECHA_VENCIMIENTO>");
                    if (iposYFVEN == -1)
                    {
                        iposYFVEN = 0;
                        iposXFVEN = 0;
                    }

                    iposXVALPAG = sRubros[i].IndexOf("<VALOR_PAGADO>") + 14;
                    iposYVALPAG = sRubros[i].IndexOf("</VALOR_PAGADO>");
                    if (iposYVALPAG == -1)
                    {
                        iposYVALPAG = 0;
                        iposXVALPAG = 0;
                    }

                    iposXIDPAG = sRubros[i].IndexOf("<ID_PAGO>") + 9;
                    iposYIDPAG = sRubros[i].IndexOf("</ID_PAGO>");
                    if (iposYIDPAG == -1)
                    {
                        iposYIDPAG = 0;
                        iposXIDPAG = 0;
                    }

                    iposXSECPAG = sRubros[i].IndexOf("<SEC_PAGO>") + 10;
                    iposYSECPAG = sRubros[i].IndexOf("</SEC_PAGO>");
                    if (iposYSECPAG == -1)
                    {
                        iposYSECPAG = 0;
                        iposXSECPAG = 0;
                    }

                    iposXPAGPAR = sRubros[i].IndexOf("<PAGOPARCIAL>") + 13;
                    iposYPAGPAR = sRubros[i].IndexOf("</PAGOPARCIAL>");
                    if (iposYPAGPAR == -1)
                    {
                        iposYPAGPAR = 0;
                        iposXPAGPAR = 0;
                    }

                    iposXACC = sRubros[i].IndexOf("<ACCIONES>") + 10;
                    iposYACC = sRubros[i].IndexOf("</ACCIONES>");
                    if (iposYACC == -1)
                    {
                        iposYACC = 0;
                        iposXACC = 0;
                    }

                    iposXCON = sRubros[i].IndexOf("<CONCEPTO>") + 10;
                    iposYCON = sRubros[i].IndexOf("</CONCEPTO>");
                    if (iposYCON == -1)
                    {
                        iposYCON = 0;
                        iposXCON = 0;
                    }

                    sListaRubrosIESS.Add(new clsListaRubrosIESS()
                    {
                        sPrioridad = sRubros[i].Substring(iposXPRIO, iposYPRIO - iposXPRIO),
                        sPeriodo = sRubros[i].Substring(iposXPER, iposYPER - iposXPER),
                        sMedidor = sRubros[i].Substring(iposXMED, iposYMED - iposXMED),
                        sTipo = sRubros[i].Substring(iposXTIP, iposYTIP - iposXTIP),
                        sFechaVencimiento = sRubros[i].Substring(iposXFVEN, iposYFVEN - iposXFVEN),
                        sValorPagado = Convert.ToDecimal(sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG).Length == 0 ? "0" : sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG), culture),
                        sIdPago = sRubros[i].Substring(iposXIDPAG, iposYIDPAG - iposXIDPAG),
                        sSecPago = sRubros[i].Substring(iposXSECPAG, iposYSECPAG - iposXSECPAG),
                        sPagoParcial = sRubros[i].Substring(iposXPAGPAR, iposYPAGPAR - iposXPAGPAR),
                        sAcciones = sRubros[i].Substring(iposXACC, iposYACC - iposXACC),
                        sConcepto = sRubros[i].Substring(iposXCON, iposYCON - iposXCON),
                        sXML = sRubros[i]
                    });
                    sDatoSalida.ListaRubrosIESS = sListaRubrosIESS;
                }

                sDatoSalida.SecuenciaConsulta = sSECUENCIA_ADQUIRENTE;
                sDatoSalida.NombreDuenio = sNOMBRE;
                sDatoSalida.CedulaRUCDuenio = sCEDULARUC;
                sDatoSalida.ValorPagado = sVALOR_TOTAL;
                sDatoSalida.ValorComision = sCOMISION;
                sDatoSalida.XMLDATA = sXML_DATA_OUT;

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }
            else
            {
                mensajeError = "CONSULTA : Ha ocurrido un problema al grabar la consulta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

        }
        catch (Exception ex)
        {
            mensajeError = "Excpetion CONSULTA : Ha ocurrido un problema al grabar la consulta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sDatoSalida.sRespuesta = sRespuesta;
            return sDatoSalida;
        }
    }

    public clsFacilitoJSON GuardarConsultaETAFASHION(string idProducto, string sCodigoProducto, string sReferencia)
    {
        clsFacilitoJSON sDatoSalida = new clsFacilitoJSON();
        List<clsListaRubrosETAFASHION> sListaRubrosETAFASHION;
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sNumeroSecuencia, sCodigoError, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoTransaccionProd = "", sDatoFactura = "";

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, mensajeError;

        try
        {
            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "DATOS EMPRESA : Ha ocurrido un problema al obtener datos empresa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede realizar la Consulta debido a que no existe la secuencia.";

                    sDatoSalida.sRespuesta = sRespuesta;
                    return sDatoSalida;
                }
            }
            else
            {
                mensajeError = "Secuencia : Ha ocurrido un problema al generar secuencia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sCodigoTransaccionProd = sTipoTrxConsulta;
                sDatoFactura = sIdAuxiliar;
            }
            else
            {
                mensajeError = "Info. Producto : Ha ocurrido un problema al obtener informacion de producto.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            sCodigoProducto = sCodigoProducto.Substring(0, 10);

            UtilsFacilito.GuardarConsultaV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, "", "", int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sCodigoTransaccionProd,
                             sDatoFactura, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(sOperadora),
                             sCodigoProducto, sReferencia, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), 0, 0, 0, "3", "1", "1", "1", "1", "C", "",

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("< ", "<");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace(" >", ">");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("</ ", "</");

                int iposYPRIO = 0, iposYPER = 0, iposYMED = 0, iposYTIP = 0, iposYVALPAG = 0, iposYIDPAG = 0,
                    iposYPAGPAR = 0;
                int iposXPRIO = 0, iposXPER = 0, iposXMED = 0, iposXTIP = 0, iposXVALPAG = 0, iposXIDPAG = 0,
                    iposXPAGPAR = 0;
                int aux1 = 0;
                string[] sRubros = sXML_DATA_OUT.Split(new String[] { "<RUBRO>" }, StringSplitOptions.None);

                sListaRubrosETAFASHION = new List<clsListaRubrosETAFASHION>();

                aux1 = sRubros.Length - 1;
                for (int i = 0; i < sRubros.Length; i++)
                {
                    if (aux1 == i)
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i];
                    else
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i] + "</XML_DATA>";
                }

                for (int i = 0; i < sRubros.Length; i++)
                {
                    iposXPRIO = sRubros[i].IndexOf("<PRIORIDAD>") + 11;
                    iposYPRIO = sRubros[i].IndexOf("</PRIORIDAD>");
                    if (iposYPRIO == -1)
                    {
                        iposXPRIO = 0;
                        iposYPRIO = 0;
                    }

                    iposXPER = sRubros[i].IndexOf("<PERIODO>") + 9;
                    iposYPER = sRubros[i].IndexOf("</PERIODO>");
                    if (iposYPER == -1)
                    {
                        iposYPER = 0;
                        iposXPER = 0;
                    }

                    iposXMED = sRubros[i].IndexOf("<MEDIDOR>") + 9;
                    iposYMED = sRubros[i].IndexOf("</MEDIDOR>");
                    if (iposYMED == -1)
                    {
                        iposYMED = 0;
                        iposXMED = 0;
                    }

                    iposXTIP = sRubros[i].IndexOf("<TIPO>") + 6;
                    iposYTIP = sRubros[i].IndexOf("</TIPO>");
                    if (iposYTIP == -1)
                    {
                        iposYTIP = 0;
                        iposXTIP = 0;
                    }

                    iposXVALPAG = sRubros[i].IndexOf("<VALOR_PAGADO>") + 14;
                    iposYVALPAG = sRubros[i].IndexOf("</VALOR_PAGADO>");
                    if (iposYVALPAG == -1)
                    {
                        iposYVALPAG = 0;
                        iposXVALPAG = 0;
                    }

                    iposXIDPAG = sRubros[i].IndexOf("<ID_PAGO>") + 9;
                    iposYIDPAG = sRubros[i].IndexOf("</ID_PAGO>");
                    if (iposYIDPAG == -1)
                    {
                        iposYIDPAG = 0;
                        iposXIDPAG = 0;
                    }

                    iposXPAGPAR = sRubros[i].IndexOf("<PAGOPARCIAL>") + 13;
                    iposYPAGPAR = sRubros[i].IndexOf("</PAGOPARCIAL>");
                    if (iposYPAGPAR == -1)
                    {
                        iposYPAGPAR = 0;
                        iposXPAGPAR = 0;
                    }

                    sListaRubrosETAFASHION.Add(new clsListaRubrosETAFASHION()
                    {
                        sPrioridad = sRubros[i].Substring(iposXPRIO, iposYPRIO - iposXPRIO),
                        sPeriodo = sRubros[i].Substring(iposXPER, iposYPER - iposXPER),
                        sMedidor = sRubros[i].Substring(iposXMED, iposYMED - iposXMED),
                        sTipo = sRubros[i].Substring(iposXTIP, iposYTIP - iposXTIP),
                        sValorPagado = Convert.ToDecimal(sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG).Length == 0 ? "0" : sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG), culture),
                        sIdPago = sRubros[i].Substring(iposXIDPAG, iposYIDPAG - iposXIDPAG),
                        sPagoParcial = sRubros[i].Substring(iposXPAGPAR, iposYPAGPAR - iposXPAGPAR),
                        sXML = sRubros[i]
                    });
                    sDatoSalida.ListaRubrosETAFASHION = sListaRubrosETAFASHION;
                }

                sDatoSalida.SecuenciaConsulta = sSECUENCIA_ADQUIRENTE;
                sDatoSalida.NombreDuenio = sNOMBRE;
                sDatoSalida.CedulaRUCDuenio = sCEDULARUC;
                sDatoSalida.ValorPagado = sVALOR_TOTAL;
                sDatoSalida.ValorComision = sCOMISION;
                sDatoSalida.XMLDATA = sXML_DATA_OUT;

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }
            else
            {
                mensajeError = "GRABAR CONSULTA : Ha ocurrido un problema al grabar consulta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

        }
        catch (Exception ex)
        {
            mensajeError = "GRABAR CONSULTA Exception : Ha ocurrido un problema al grabar consulta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sDatoSalida.sRespuesta = sRespuesta;
            return sDatoSalida;
        }
    }

    public clsFacilitoJSON GuardarConsultaPENSIONESALIMENTICIAS(string idProducto, string sCodigoProducto, string sReferencia, string sNumeroCuotasPenAli, string sIDOrdenPenAli)
    {
        clsFacilitoJSON sDatoSalida = new clsFacilitoJSON();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        string sNumeroSecuencia, sCodigoError, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoTransaccionProd = "", sDatoFactura = "", sXMLADD = "";

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, mensajeError;

        try
        {
            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "DATOS EMPRESA : Ha ocurrido un problema al obtener datos empresa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "2";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede realizar la Consulta debido a que no existe la secuencia.";

                    sDatoSalida.sRespuesta = sRespuesta;
                    return sDatoSalida;
                }
            }
            else
            {
                mensajeError = "Secuencia : Ha ocurrido un problema al generar secuencia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sCodigoTransaccionProd = sTipoTrxConsulta;
                sDatoFactura = sIdAuxiliar;
            }
            else
            {
                mensajeError = "Info. Producto : Ha ocurrido un problema al obtener informacion producto.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

            sXMLADD = "<XML_ADD>" +
                                "<NUM_CUOTAS>" + sNumeroCuotasPenAli + "</NUM_CUOTAS>" +
                                "<ID_ORDEN>" + sIDOrdenPenAli + "</ID_ORDEN>" +
                                "<TIPO_PAGO>23</TIPO_PAGO>" +
                     "</XML_ADD>";


            UtilsFacilito.GuardarConsultaV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, sXMLADD, "", int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sCodigoTransaccionProd,
                             sDatoFactura, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(sOperadora),
                             sCodigoProducto.Substring(0, 10), sReferencia, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), 0, 0, 0, "3", "1", "1", "1", "1", "C", "",

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                sDatoSalida.SecuenciaConsulta = sSECUENCIA_ADQUIRENTE;
                sDatoSalida.NombreDuenio = sNOMBRE;
                sDatoSalida.CedulaRUCDuenio = sCEDULARUC;
                sDatoSalida.ValorPagado = sVALOR_TOTAL;
                sDatoSalida.ValorComision = sCOMISION;
                sDatoSalida.XMLDATA = sXML_DATA_OUT;

                sRespuesta.CodigoError = "0";
                sRespuesta.TipoError = "";
                sRespuesta.DescripcionError = "";

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }
            else
            {
                mensajeError = "GRABAR CONSULTA : Ha ocurrido un problema al grabar consulta.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sDatoSalida.sRespuesta = sRespuesta;
                return sDatoSalida;
            }

        }
        catch (Exception ex)
        {
            mensajeError = "GRABAR CONSULTA Exception : Ha ocurrido un problema al grabar consulta.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sDatoSalida.sRespuesta = sRespuesta;
            return sDatoSalida;
        }
    }

    public clsFacilitoGuardarPago RegistrarPago(string idProducto, string sCodigoProducto, string sXML_DATA, string sTipoServicio, string sCedula,
                                                string sNombreDuenio, string sNumeroCelular, decimal sValorPagado, decimal sValorComision,
                                                decimal sValorTotal, string sSecuenciaAdquiConsul, string sNombreProducto, string sNumCuentaDepositoSocio,
                                                string sServicio, string sPlataforma, string sCodigoMaquina)
    {
        clsFacilitoGuardarPago sRespuestaPago = new clsFacilitoGuardarPago();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        var recursosJWT = new RecursosJWT();
        var ctaValida = recursosSocios.ValidarCuentaSocio(sNumCuentaDepositoSocio, "1", recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVError);
        if (!ctaValida)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = sPVError;
            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }

        if(sValorPagado < 0 || sValorComision < 0 || sValorTotal < 0)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = "Los valores del pago no deben ser negativos";
            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoError;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string mensajeError;

        bool envioMail;

        try
        {
            if (sCedula == null || sCedula.Length == 0)
            {
                string sTipoError = "";
                UtilsFacilito.sObtieneCedulaSocio(recursosJWT.ObtenerDatosJWT().CodigoSocio, out sCedula, out sCodigoError, out sMensajeError, out sTipoError);
                if (sMensajeError.Length != 0)
                {
                    mensajeError = "CEDULA SOCIO : Ha ocurrido un problema al obtener cedula socio.";
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "WS_GENERAL",
                        Mensaje = mensajeError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sMensajeError
                    });

                    sRespuesta.CodigoError = sCodigoError;
                    sRespuesta.DescripcionError = sMensajeError;
                    sRespuesta.TipoError = sTipoError;

                    sRespuestaPago.sRespuesta = sRespuesta;
                    return sRespuestaPago;
                }
            }

            /*if (sValorPagado <= 0 || sValorComision<=0)
			{
				mensajeError = "Valor del servicio..";
				LogError.LogFile(new ErrorParams
				{
					CodigoSocio = "0",
					Forma = "WS_GENERAL",
					Mensaje = mensajeError,
					IdDispositivo = "APP",
					Plataforma = "APP",
					Error = "El valor del servicio tiene que ser mayo a cero(0) Valor: " + sValorPagado + " - comision: " + sValorComision
				}) ;

				sRespuesta.CodigoError = "1";
				sRespuesta.DescripcionError = "El valor del servicio tiene que ser mayo a cero(0) Valor: " + sValorPagado + " - comision: " + sValorComision;
				sRespuesta.TipoError = "VALIDA DATOS";

				sRespuestaPago.sRespuesta = sRespuesta;
				return sRespuestaPago;
			}*/

            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "DATOS EMPRESA : Ha ocurrido un problema al obtener datos empresa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;

                return sRespuestaPago;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede registrar el pago debido a que no existe la secuencia.";

                    sRespuestaPago.sRespuesta = sRespuesta;
                    return sRespuestaPago;
                }
            }
            else
            {
                mensajeError = "SECUENCIA : Ha ocurrido un problema al generar secuencia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "Info. Producto : Ha ocurrido un problema al obtener informacion de producto.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }


            //****incluir esta validacion en la APP
            if (sTipoServicio == "1") //--1 recargas 2 Planes 3 Etapa 4 Empresa Electrica 99 Etafashion
            {
                sXML_DATA = null;
                sValorPagado = sValorTotal;
                sValorComision = 0;
            }

            if (sCodigoProductoTRX.Length == 0 || sCodigoTransaccionTRX.Length == 0 || sCodigoConceptoTRX.Length == 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "Mensaje";
                sRespuesta.DescripcionError = "" + "No existe configurado las transacciones para realizar el pago.";

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }


            //*************OBTENEMOS EL CODIGO DE AL SUCURSAL DEL SOCIO****
            string sCodigoSucursal = recursosJWT.ObtenerDatosJWT().CodigoSucursal.ToString();
            if (sCodigoSucursal.Length == 0)
                sCodigoSucursal = "1";

            UtilsFacilito.GuardarPagoReversoV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, "", sXML_DATA, int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sTipoTrxPago, sTipoTrxReverso,
                             sIdAuxiliar, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", sNombreDuenio, "0", "0", int.Parse(sOperadora),
                             sCodigoProducto, sNumeroCelular, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), sValorPagado, sValorComision, sValorTotal,
                             "3", "1", sCodigoSucursal, "1", "APP", "P", sSecuenciaAdquiConsul, "",

                             sServicio, sPlataforma, sCodigoMaquina, decimal.Parse(recursosJWT.ObtenerDatosJWT().CodigoSocio),

                             //---Datos Transacciones
                             "1", "1", sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX,
                             "", sNumCuentaDepositoSocio, sCedula, "SERVICIO-TRAMA-APP" + sNumeroSecuencia, sValorTotal,
                             "0", "Servicio:" + sCodigoProducto + "-" + sNombreProducto + "Nombre: " + sNombreDuenio + "Id:" + sCedula + "Ref:" + sNumeroCelular + "-" + "Id-Trama:" + sNumeroSecuencia, sCedula, sNombreDuenio,
                             "0", null, null,
                             out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                             //-----

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                envioMail = UtilsFacilito.enviarSmsMail(sNumeroSecuencia, recursosJWT.ObtenerDatosJWT().CodigoSocio, idProducto, XML_REPLY_PAGOS);

                if (!envioMail)
                {
                    log.Error("Fallo en el envio de mensaje pero el pago se realizo con exito, verificar en los logs");

                }
                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                sRespuestaPago.dataPago = XML_REPLY_PAGOS;
                return sRespuestaPago;
            }
            else
            {
                mensajeError = "GRABAR PAGO : Ha ocurrido un problema al realizar el pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "GRABAR PAGO Exception : Ha ocurrido un problema al realizar el pago.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }
    }

    public clsFacilitoGuardarPago RegistrarPagoPENSIONESALIMEN(string idProducto, string sCodigoProducto, string sXML_DATA, string sTipoServicio, string sCedula,
                                                               string sNombreDuenio, string sNumeroCelular, decimal sValorPagado, decimal sValorComision,
                                                               decimal sValorTotal, string sSecuenciaAdquiConsul, string sNombreProducto, string sNumCuentaDepositoSocio,
                                                               string sServicio, string sPlataforma, string sCodigoMaquina, string sNumeroCuotasPenAli,
                                                               string sIDOrdenPenAli)
    {
        clsFacilitoGuardarPago sRespuestaPago = new clsFacilitoGuardarPago();
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();

        // Validacion cuenta socio
        var recursosSocios = new RecursosSocios();
        var recursosJWT = new RecursosJWT();
        var ctaValida = recursosSocios.ValidarCuentaSocio(sNumCuentaDepositoSocio, "1", recursosJWT.ObtenerDatosJWT().CodigoSocio, out sPVError);
        if (!ctaValida)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = sPVError;
            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }

        if (sValorPagado < 0 || sValorComision < 0 || sValorTotal < 0)
        {
            sRespuesta.CodigoError = "1";
            sRespuesta.DescripcionError = "Los valores del pago no deben ser negativos";
            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }

        string sTrace_SW, sToken_Data, sAba_Adquiriente, sCodigo_Terminal, sOperadora, sSbd_Password, outsSbd_Usuario;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoError;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO, sXMLADD;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS; string sNumCuentaDeposito; string sTipoRecaudacion; string sServicioBancario;
        string sTimeout;

        string sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string mensajeError;

        bool envioMail;

        try
        {
            UtilsFacilito.DatosEmpresa(out sTrace_SW, out sToken_Data, out sAba_Adquiriente, out sCodigo_Terminal, out sOperadora, out sSbd_Password, out outsSbd_Usuario,
                out sNumCuentaDeposito, out sTipoRecaudacion, out sServicioBancario, out sCodigoError, out sTimeout, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "DATOS EMPRESA : Ha ocurrido un problema al obtener datos empresa.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;

                return sRespuestaPago;
            }

            //*****Obtenemos la secuencia
            UtilsFacilito.SecuenciaNum(out sNumeroSecuencia, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    sRespuesta.CodigoError = "1";
                    sRespuesta.TipoError = "ERROR DE INFORMACION";
                    sRespuesta.DescripcionError = "" + "No se puede registrar el pago debido a que no existe la secuencia.";

                    sRespuestaPago.sRespuesta = sRespuesta;
                    return sRespuestaPago;
                }
            }
            else
            {
                mensajeError = "SECUENCIA : Ha ocurrido un problema al generar la secuencia.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }

            UtilsFacilito.InfoProductosRecargaV2(idProducto, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX,
                                 out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                mensajeError = "Info. Producto : Ha ocurrido un problema al obtener informacion de producto.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }


            //****incluir esta validacion en la APP
            if (sTipoServicio == "1") //--1 recargas 2 Planes 3 Etapa 4 Empresa Electrica
            {
                sXML_DATA = null;
                sValorPagado = sValorTotal;
                sValorComision = 0;
            }

            if (sCodigoProductoTRX.Length == 0 || sCodigoTransaccionTRX.Length == 0 || sCodigoConceptoTRX.Length == 0)
            {
                sRespuesta.CodigoError = "1";
                sRespuesta.TipoError = "Mensaje";
                sRespuesta.DescripcionError = "" + "No existe configurado las transacciones para realizar el pago.";

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }


            //*************OBTENEMOS EL CODIGO DE AL SUCURSAL DEL SOCIO****
            string sCodigoSucursal = recursosJWT.ObtenerDatosJWT().CodigoSucursal.ToString();
            if (sCodigoSucursal.Length == 0)
                sCodigoSucursal = "1";

            sXMLADD = "<XML_ADD>" +
                                "<NUM_CUOTAS>" + sNumeroCuotasPenAli + "</NUM_CUOTAS>" +
                                "<ID_ORDEN>" + sIDOrdenPenAli + "</ID_ORDEN>" +
                                "<TIPO_PAGO>23</TIPO_PAGO>" +
                     "</XML_ADD>";

            UtilsFacilito.GuardarPagoReversoV2(sTimeout, "GRABAR", idProducto, sTrace_SW, sToken_Data, sXMLADD, sXML_DATA, int.Parse(sAba_Adquiriente), "0", sCodigo_Terminal, sTipoTrxPago, sTipoTrxReverso,
                             sIdAuxiliar, "0", "", DateTime.Now.ToString("yyyyMMdd"), DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", sNombreDuenio, "0", "0", int.Parse(sOperadora),
                             sCodigoProducto.Substring(0, 10), sNumeroCelular, sSbd_Password, outsSbd_Usuario, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(sServicioBancario), sValorPagado, sValorComision, sValorTotal,
                             "3", "1", sCodigoSucursal, "1", "APP", "P", sSecuenciaAdquiConsul, "",

                             sServicio, sPlataforma, sCodigoMaquina, Convert.ToDecimal(recursosJWT.ObtenerDatosJWT().CodigoSocio),

                             //---Datos Transacciones
                             "1", "1", sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX,
                             "", sNumCuentaDepositoSocio, sCedula, "SERVICIO-TRAMA-APP" + sNumeroSecuencia, sValorTotal,
                             "0", "Servicio:" + sCodigoProducto + "-" + sNombreProducto + "Nombre: " + sNombreDuenio + "Id:" + sCedula + "Ref:" + sNumeroCelular + "-" + "Id-Trama:" + sNumeroSecuencia, sCedula, sNombreDuenio,
                             "0", null, null,
                             out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                             //-----

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sCodigoError, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                envioMail = UtilsFacilito.enviarSmsMail(sNumeroSecuencia, recursosJWT.ObtenerDatosJWT().CodigoSocio, idProducto, XML_REPLY_PAGOS);

                if (!envioMail)
                {
                    log.Error("Fallo en el envio de mensaje pero el pago se realizo con exito, verificar en los logs");

                }

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }
            else
            {
                mensajeError = "GRABAR PAGO : Ha ocurrido un problema al realizar el pago.";
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "WS_GENERAL",
                    Mensaje = mensajeError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                sRespuesta.CodigoError = sCodigoError;
                sRespuesta.TipoError = sEtiqueta;
                sRespuesta.DescripcionError = sMensajeError;

                sRespuestaPago.sRespuesta = sRespuesta;
                return sRespuestaPago;
            }
        }
        catch (Exception ex)
        {
            mensajeError = "GRABAR PAGO Exception : Ha ocurrido un problema al realizar el pago.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "WS_GENERAL",
                Mensaje = mensajeError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            sRespuesta.CodigoError = "3";
            sRespuesta.TipoError = "ERROR WEB SERVICES";
            sRespuesta.DescripcionError = mensajeError;

            sRespuestaPago.sRespuesta = sRespuesta;
            return sRespuestaPago;
        }
    }

    clsRespuestasJSON IFacilitoService.MantenimientoFavoritos(string sCodSocio, string sCodProd, string sNumRef, string sDescripcion, string sNumRefN, string sDescripcionN)
    {
        
        clsRespuestasJSON sRespuesta = new clsRespuestasJSON();
        string sCodigoError, sTipoError, sDescripcionError = "";
        UtilsFacilito.actualizarFavorito(sCodSocio, sCodProd, sNumRef, sDescripcion, sNumRefN, sDescripcionN, out sCodigoError, out sDescripcionError, out sTipoError);
        sRespuesta.CodigoError = sCodigoError;
        sRespuesta.DescripcionError = sDescripcionError;
        sRespuesta.TipoError = sTipoError;

        return sRespuesta;
    }
} 