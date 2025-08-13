using System;
using System.ServiceModel;
using System.ServiceModel.Web;
using CapaDatosRespuestas;
using CapaModelo;
using System.Collections.Generic;
using System.IO;
using CapaConsultas;
using CapaLicitudes;
using System.Data;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IService
{
    //*******************************SIMULADORES******************************
    //************************************************************************
    //************************************************************************
    #region
    //**************METODO DATOS SIMULADOR DE CREDITOS***
    [OperationContract]
    [WebInvoke(Method = "POST",
               ResponseFormat = WebMessageFormat.Json,
               RequestFormat = WebMessageFormat.Json,
               BodyStyle = WebMessageBodyStyle.Wrapped,
               UriTemplate = "sDatosSimulador")]
    clsDatosSimuladorCredito.clsRespuestaDatosSuimulador DatosTipoCredito(string sUsuario);


    //**************METODO DATOS RUBROS TABLA DE AMORTIZACION***
    [OperationContract]
    [WebInvoke(Method = "POST",
               ResponseFormat = WebMessageFormat.Json,
               RequestFormat = WebMessageFormat.Json,
               BodyStyle = WebMessageBodyStyle.Wrapped,
               UriTemplate = "sRubrosTablaAmortizacion")]
    clsTablas.clsRespuestaDatosTablas DatosRubrosTablaAmortizacion(string sCodigoSocio, decimal sTasaInteres, string sNumeroCuotas, string sDiasPlazo,
                                                                   string sPlazoMeses, string sCantidadSolicitada, string sCodigoProducto, string sMismoDia, string sNumDias, string sPeriodoGracia,
                                                                   string sTipoTablaAmortizacion, string sTotalRubros, string sTotalRubrosSV, string sFecha, string sUser);

    //***************METODO AHORRO PROGRAMDO***************
    [OperationContract]
    [WebInvoke(Method = "POST",
               ResponseFormat = WebMessageFormat.Json,
               RequestFormat = WebMessageFormat.Json,
               BodyStyle = WebMessageBodyStyle.Wrapped,
               UriTemplate = "sCalculaAhorroProgramado")]
    clsAhorroProgramado.clsRespuestaDatosAhProgramado DatosAhorroProgramado(string sCodigoProducto, string sCodigoAhProgramado,
                                                                            string sCodigoPeriodicidad, string sNumeroCuotas, string sAportePeriodico);

    //**************METODO CERTIFICADO PLAZO FIJO*************************
    [OperationContract]
    [WebInvoke(Method = "POST",
               ResponseFormat = WebMessageFormat.Json,
               RequestFormat = WebMessageFormat.Json,
               BodyStyle = WebMessageBodyStyle.Wrapped,
               UriTemplate = "sParametrosPlazoFijo")]
    clsPoliza.clsRespuestaPoliza ParamtrosPoliza(string sCapital, string sDiasPlazo, string sCodigoSocio);

    //****************VALIDA VALOR CRÉDITO****************************
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "sValidaValorCredito")]
    clsValidaValorCredito.clsRespuestaValorCredito ValidaValorCredito(string sCodigoGrupo, string sValorCredito, decimal sInputTasaInteres);
    #endregion
    //*****************************FIN SIMULADORES****************************
    //************************************************************************
    //************************************************************************


    //***********************Consulta Novacion
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credlinea/novacion/consulta")]
    clsConsultaNovacion ConsultarNovacion(string sCodSocio);


    //*************************ACTUALIZAR FOTO
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "updatePhoto")]
    FotoJSON UpdatePhoto(string sCodSocio);

    //*************************GRABAR ULTIMO ACCESO
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "ultacceso")]
    clsRespuestasJSON GrabarUltAcceso(string sUser, string Lat, string Lon, string Platform, string Device, string idDevice);

    //*************************CANTON/PARROQUIA
    [OperationContract]
    [WebGet(UriTemplate = "credilinea/parroquia",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    CantonesParroquias ObtenerCantonParroquia();

    //**************************VERIFICAR SI ES PERSONA JURIDICA O NATURAL
    [WebGet(UriTemplate = "credilinea/tipo/{sCodigoSocio}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsRespuestasJSON VerificarPersonaJuridicaNatural(string sCodigoSocio);

    //*************************INFO PERSONAL CREDILINEA
    [WebGet(UriTemplate = "credilinea/info/personal/{sCodigoSocio}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    InfoPersonalJSON ObtenerInfoPersonal(string sCodigoSocio);

    //*************************INFO CONTACTO CREDILINEA
    [WebGet(UriTemplate = "credilinea/info/contacto/{sCodigoSocio}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    InfoContactoJSON ObtenerInfoContacto(string sCodigoSocio);

    //*************************INFO TRABAJO ACTUAL CREDILINEA
    [WebGet(UriTemplate = "credilinea/info/trabajoactual/{sCodigoSocio}",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Wrapped)]
    InfoTrabajoActualJSON ObtenerTrabajoActual(string sCodigoSocio);

    //***********************AYUDAS SMART
    [WebGet(UriTemplate = "smart/infoAyudasSmart",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsSmartJSON<List<AyudasSmart>> InfoAyudasSmart();


    //***********************TABLA AMORTIZACION CREDILINEA
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credilinea/solicitudcredito/tablaamortizacion/v2")]
    TablaAmortizacionCredilinea ObtenerTablaAmortizacionCredilineaV2(string codigosocio, string codigoproducto, string monto, string plazonumcuotas, string tipoamortiza, string tipoGarantia, string referenciaGarantia, string codigoProductoGarantia, string fechaPrimerPago);

    //************************GRABAR CALIFICACION CREDITO NEGADO
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credilinea/grabarcalicrednegado")]
    clsRespuestasJSON GrabarCalificacionCreditoNegado(string codigo_socio, string nombre_socio, string codigo_producto, string telefono, string celular, string email, string motivo_no_cumple);

    //************************DESTINO ECONOMICO CREA EN LINEA
    [WebGet(UriTemplate = "credilinea/destinoeconomico/{codigogrupo}",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Wrapped)]
    DestinosEconomicos ObtenerDestinosEconomicos(string codigogrupo);

    //***********************DATOS POLIZAS GARANTIAS CREDILINEA
    [WebGet(UriTemplate = "credilinea/garantias/polizas/{codigosocio}/{plazo}",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Wrapped)]
    ListaPolizasGarantias ListarPolizasGarantia(string codigosocio, string plazo);

    //***********************VALIDACION GARANTIAS SOBRE POLIZA CREDILINEA    
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credilinea/garantias/polizas/validacion")]
    clsRespuestasJSON ValidarGarantiaPoliza(string codigosocio, string sMonto, string sNumPoliza, string sPlazo);

    //***********************CONSULTA EQUIFAX V2
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credilinea/consulta/equifax/v2")]
    clsRespuestasJSON<string> ConsultarEquifaxV2(string sCedula, string sMontoSolicitado, string sTasaInteres, string sCodProducto,
        string sTipoCredito, string sCodigoSocio, string sPlazoMeses, string plataforma);

    //**********************TIPOS DE CREDITOS
    [WebGet(UriTemplate = "credilinea/tiposcredito/{codigodestinoeconomico}",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Wrapped)]
    TiposCredito ObtenerTiposCredito(string codigodestinoeconomico);

    //*********************GENERAR CREDITO
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credilinea/generacioncredito/v3")]
    clsRespuestasJSON GenerarCreditoLineaV3(string sCodSucursal, string sTasaInteres, string sNombrePdf, string sNombreSocio, string sCedula, string CodigoSocio, string CodigoProducto, string CodigoDestino, string DescripcionDestino,
                                          string MontoSolicitado, string PlazoCuotas, string TipoAmortizacion, string ObservacionCalificacionRequisitos, string sNumCredAnterior1, string sNumCredAnterior2, string sIdDispositivo, string sPlataforma,
                                          string sCodigoPlazo, string fechaPrimerPago,string cuentaDesembolso);

    //*********************OBTENER CREDITOS CREDITO EN LINEA
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credilinea/creditos")]
    clsCreditosLineaCredito ObtenerCreditosCredLinea(string sCodigoSocio, string sFechaIni, string sFechaFin, string sTipoConsulta);

    //*********************OBTENER DOCUMENTOS CREDITO EN LINEA
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "credilinea/creditos/documento")]
    clsDocumentosCreditoLinea ObtenerDocumentoCreditoLinea(string sNumCredito, string sTipoDocumento);

    //*************************TIEMPO SEGURIDAD
    [OperationContract]
    [WebGet(UriTemplate = "tiempo/seguridad/{sOpcion}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsRespuestasJSON TiempoSeguridad(string sOpcion);
    

    //*************************CONFIGURACION WEB
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "ConfiguracionWeb")]
    clsConfiguracionWebJSON Contrato(string sCodigo);

    //*************************PREMIOS APP
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "Premios")]
    clsPremioJSON PremiosApp();

    //*************************PREMIOS CONDICIONES
    [OperationContract]
    [WebGet(UriTemplate = "Premios/condiciones",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsRespuestasJSON PremiosCondiciones();

    //************************PREMIOS EQUIVALENCIA
    [OperationContract]
    [WebGet(UriTemplate = "PremiosEquiv/{valor}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsPremioJSON PremiosEquivApp(string valor);

    //************************PREMIOS PARA CANJE
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "premios/disponible")]
    clsPremioJSON PremiosDisponibles(string[] puntos);


    //************************CANJE DE PREMIOS 2
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "premios/canjeV2")]
    clsRespuestasJSON CanjePremios2(string sCodigoPremio, string sPuntosPremio, string sPlataforma, string sCodigoSucursalRetiro,string sCantidad,string sDescripcion);


    //************************CONTACTOS
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "Contactos")]
    clsContactosJSON Contactos();

    //*************************PUNTAJE SOCIOS
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "Puntuacion")]
    Puntaje ListaPuntajeSocio(string sCodSocio);

    //*************************DIRECCIONES SUCURSALES
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "DirSucursales")]
    clsDirecciones DireccionSucursales();

    //*************************SUCURSALES CANJE
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "sucursales/canje")]
    clsDirecciones SucursalesCanje();

    //*************************DIRECCIONES ATMS
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "DirATMS")]
    clsDirecciones DireccionATMS();

    //*************************DIRECCIONES ATMS POR Provincias
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "DirATMSZona")]
    clsDirecciones DireccionATMSZonas();

    //***********************REGISTRO DE USUARIO WEB PRIMERA VEZ*************************
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "RegistroUsuarioWeb")]
    clsRespuestasJSON registroUsuarioNuevo(string sCodSocio, string sNumId, string sUsuarioWeb, string sClave, string sCodImg, string sPin);

    //**************OBTIENE LOS DATOS DEL USUARIO***
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "Login")]
    DatosUsuario LoginCipher(string sUser, string sPassword, string infoDispositivo, string sCanal, string datosIpString);

    //*****************ENVIA TOKEN
    [OperationContract]
    [WebInvoke(Method = "POST",
              ResponseFormat = WebMessageFormat.Json,
              RequestFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "Token")]
    string EnvioTokenVerificacion(string sCodSocio, string sUser, string sCondicion);

    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "ValidaCreaPinV2")]
    string CreaValidaPinV2(string sPin, string sUser, string sTienePin, string Lat, string Lon, string Platform, string Device, string idDevice, string validarpin);

    /// <summary>
    /// Metodo para grabar ultimo acceso mediante huella 
    /// </summary>
    /// <param name="sUser"></param>
    /// <param name="Lat"></param>
    /// <param name="Lon"></param>
    /// <param name="Platform"></param>
    /// <param name="Device"></param>
    /// <param name="idDevice"></param>
    /// <returns></returns>
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "GrabaUltAcceso")]
    string GrabaUltAcceso(string sUser, string Lat, string Lon, string Platform, string Device, string idDevice);

    //************************FUNCION PARA CREAR O VALIDAR PIN
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "ValidaToken/v2")]
    clsRespuestasJSON ValidaTokenV2(string sToken, string sUsuario, string sAccion, string sDispositivo);

    //************************FUNCION PARA OBTENER ULTIMO ACCESO PIN
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "UltimoAcceso")]
    clsUltimoAcceso ObtieneUltimoAcceso(string sUsuario);

    //*******************************FUNCION PARA REGISTRAR USUARIO
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "RegistraSocio")]
    clsRegistraSocio RegistraSocio(string sID, string sFechaNac, string sCuentaAh);

    //*******************************FUNCION PARA VERIFICAR EXISTENCIA DE USUARIO PARA CAMBIAR CONTRASENA
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "VerificaExistenciaSocio")]
    clsVerificacionUsuarioJSON VerificaSocio(string sId, string sFechaNac, string sCuenta);

    //*************************FUNCION PARA RECUPERAR CONTRASENA
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "RecuperaPassword")]
    clsRespuestasJSON RecuperaPass(string sCodSocio, string sClave, string sCodImagen, string sID);

    //*******************************FUNCION PARA VER INFORMACION DEL SOCIO
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "InfoSocio")]
    clsInfoSocioJSON InfoSocio(string sCodSocio);

    //******************************************************************************
    //*****************************CONSULTAS****************************************
    //******************************************************************************

    //*************************SALDOS GRAFICO
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "SaldosGrafico")]
    clsMovimientosSocios SaldosGraph(string CodigoSocio);

    //*************************ESTADO ECONOMICO DEL SOCIO
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "EstadoEcoSoc")]
    clsEstadoEconomico UsuarioEstadoEconomico(string CodigoSocio);

    //*************************CREDITOS AUTORIZADOS
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "CreditosAutorizar")]
    clsEstadoEconomico CreditosAuto(string sCodigoSocio);

    //*************************AUTORIZACION DE CREDITO
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "AutorizacionCredito")]
    clsRespuestasJSON AutorizarCredito(string sCodSocio, string sNumCredito, string sValorAutoriza,
                                           string sPlataforma, string sCodigoMaquina);

    //************************AUTORIZACION CAMBIO TASA CREDITO
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "AutorizacionCambioTasa")]
    clsRespuestasJSON AutorizarCambioTasa(string sCodSocio, string sNumCredito,
                                           string sPlataforma, string sCodigoMaquina);

    //*************************Movimientos
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "Movimiento")]
    clsMovimientosSocios MovimientosSocio(string sCodProducto, string sNumCuenta, string sFechaInicio, string sFechaFin, int mes);

    //************************DETALLES CREDITO
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "DetallesCredito")]
    clsDetalleCreditos DetalleCreditos(string sCodSocio, string sNumCredito);

    //******************************************************************************
    //*****************************TRANSFERENCIAS***********************************
    //******************************************************************************

    //**************************CUENTAS DESTINO SOCIOS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "CuentasDestinoSocios")]
    clsTransferenciaJSON CuentasDestinoInt(string sCodSocio, string codigoProducto);

    //**************************DATOS CUENTA DESTINO SOCIOS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "DatosCuentaDestinoSocios")]
    clsDatosCuentaDestinoSocio DatosDestinoSocio(string sNumCuenta, string sCodProd);

    //************************GUARDAR TRANSFERENCIAS INTERNAS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GrabarTransInterna")]
    clsRespuestaGrabaTransInt GrabarTransInt(string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                                    string sValTrans,
                                                    string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                    string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                                    string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                                    string sErrorDescripcion, string sCliIdentificacionDestino,
                                                    string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                                    string sCliCodigoCore, string sInOut, string sTipoTransferencia);

    //************************GUARDAR TRANSFERENCIAS INTERNAS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GrabarTransInternaBilletera")]
    clsRespuestaGrabaTransInt GrabarTransIntBilletera(string stipoPago, string sNumCuentaOri, string sCodProDes, string sCodNumCuenDes,
                                                    string sValTrans,
                                                    string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                    string sTranObservaciones, string sTranSubtipo, string sSerId, string sSerNombre,
                                                    string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                                    string sErrorDescripcion, string sCliIdentificacionDestino,
                                                    string sCliNombresCompletoDestino, string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                                    string sCliCodigoCore, string sInOut, string sTipoTransferencia, string strCodigoQr);

    //************************VALIDAR CUENTA DESTINO TRANSFERENCIAS INTERNAS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "ValidarCtaDestinoTI")]
    clsRespuestaValidaCtaDestinoTI ValidaCtaDestinoTI(string sNumCuenta, string sCodProd);

    //************************VALIDAR CUENTA DESTINO TRANSFERENCIAS INTERNAS VERSION 3
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "ValidarCtaDestinoTIV3")]
    clsRespuestaValidaCtaDestinoTI2 ValidaCtaDestinoTIV3(string sNumCuenta, string sCodProd);


    //************************GRABAR CUENTA DESTINO TRANSFERENCIAS INTERNAS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GrabarCtaDestinoTI")]
    clsRespuestasJSON GrabarCuentaDestinoTI(string sCodSocio, string sCodProducto, string sCodMoneda, string sAliasCuenta,
                                                   string sNumCuenta, string sEmail);

    //*********************************METODO PARA MODIFICAR CUENTAS DESTINO INTERNAS
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "ModificarCtaDestinoTI")]
    clsRespuestasJSON ModificarCuentaDestinoTI(string sCodSocio, string sCodProducto, string sCodMoneda, string sAliasCuenta,
                                                   string sNumCuenta, string sEmail);
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "EliminarCtaDestinoTI")]
    clsRespuestasJSON EliminarCuentaDestinoTI(string sCodSocio, string sCodProducto, string sCodMoneda, string sNumCuenta);

    //*********************************METODO PARA ELIMINAR CUENTAS DESTINO INTERNAS


    //******************************************************************************
    //*****************************TRANSFERENCIAS SPI*******************************
    //******************************************************************************

    //*****METODO PARA LISTAR LOS TIPOS DE INSTITUCIONES FINANCIERAS****************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "TiposInstitucionesFin")]
    clsTransferenciaJSON ListaTiposInstitucionesFinancieras();

    //******************METODO PARA LISTAR INSTITUCIONES FINANCIERAS****************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "InstitucionesFin")]
    clsTransferenciaJSON ListaInstitucionesFin(string sCodInstitucion);

    //******************METODO PARA LISTAR TIPOS DE CUENTAS SPI*********************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "TiposCuentasSPI")]
    clsTransferenciaJSON ListaTiposCuentasSPI();

    //********************METODO PARA LISTAR LAS CUENTAS DE DESTINO SPI*************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "CuentasDestinoSPI")]
    clsTransferenciaJSON ListarCuentasDestinoSPI(string sCodSocio, string sTipo);

    //********************METODO PARA GRABAR LAS CUENTAS DE DESTINO SPI*************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GrabaCuentasDestinoSPI")]
    clsRespuestasJSON GrabaCuentaDestinoSPI(string sCodSocio, string sTipo, string sAliasCuentaDest, string sTipoInstExt, string sNomInstExt,
                                             string sNomBeneficiario, string sTipoIdBenefi, string sIdBenefi, string sTipoCtaBenefi,
                                             string sNumCuentaBenefi, string sEmail, string sNumCuentaFin, string sTelefono);

    

    //********************METODO PARA EDITAR CUENTA DE DESTINO SPI*******************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "ModificaCuentasDestinoSPI")]
    clsRespuestasJSON EditarCuentaDestinoSPI(string sCodSocio, string sTipo, string sAliasCuentaDest, string sTipoInstExt, string sNomInstExt,
                                             string sNomBeneficiario, string sTipoIdBenefi, string sIdBenefi, string sTipoCtaBenefi,
                                             string sNumCuentaBenefi, string sEmail, string sNumCuentaFin, string sNumId, string sTelefono);

    //********************METODO PARA ELIMINAR CUENTA DE DESTINO SPI*****************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "EliminaCuentasDestinoSPI")]
    clsRespuestasJSON EliminarCuentaDestinoSPI(string sCodSocio, string sNumId);

    //******************METODO PARA GUARDAR TRANSFERENCIAS SPI**********************
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GrabarSPI")]
    clsRespuestaGrabaTransSPI GrabaTransferenciaSPI(string sNumCuentaOrigen, string sNumeroCedulaOrigen, string sValorTransferencia,
                                                           string sObservaciones, string sCuentaInsFinanciera, string sNombreDestinatario,
                                                           string sNumCuentaBanco, string sCodigoTipoCuenta, string sNumeroCedulaDestino,
                                                           string sCodigoSocio, string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                           string sTransReferencia, string sCliIdentificacion, string sTranSubTipo);
    /*
     * FUNCIONES PARA RETIROS
     */

    //**************METODO PARA LISTAR CUENTAS ORIGEN PARA EL RETIRO****************
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "CuentasOrigen")]
    clsTransferenciaJSON CuentasOrigenRetiro(string sCodSocio, string sTipo);

    //**************METODO PARA LISTAR CUENTAS ORIGEN PARA EL RETIRO EN DESEMBOLSO ****************
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "CuentasOrigenDesembolso")]
    clsTransferenciaJSON CuentasOrigenDesembolso(string sCodSocio, string sTipo);

    //**************METODO PARA GENERAR LA ORDEN DE RETIRO*************************
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "GeneraOrdenRetiro/v2")]
    clsRespuestasJSON RealizarOrdenRetiroV2(string sNumCuenta, string sCodActFinan, string sCodTransa, string sCodConcepto, string sTotalTransa,
                                           string sMoviObservacion, string sNomBenefi, string sCedulaBenefi, string sEstado,
                                           string sDispositivo, string sLatitud, string sLongitud, string sPlataforma,
                                           string sIdDispositivo, string sCelular, string sEmail, string sLugarTransa);

    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.WrappedRequest,
           UriTemplate = "GeneraOrdenRetiro/v3")]
    clsRespuestasJSON RealizarOrdenRetiroV3(string sNumCuenta, string sCodActFinan, string sCodTransa, string sCodConcepto, string sTotalTransa,
                                           string sMoviObservacion, string sNomBenefi, string sCedulaBenefi, string sEstado,
                                           string sDispositivo, string sLatitud, string sLongitud, string sPlataforma,
                                           string sIdDispositivo, string sCelular, string sEmail, string sLugarTransa);


    //**********************METODO PARA LISTAR PERSONAS AUTORIZADAS
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "ListaPersonasAuto")]
    clsTransferenciaJSON ListaPersonasAutorizadas(string sCodSocio);

    //**********************METODO PARA LISTAR TRANSACCIONES AUTORIZADAS
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "ListaTransAuto")]
    clsTransferenciaJSON ListaTransaAutorizadas(string sCodSocio, string sCedulaBenefi);

    //***********************METODO PARA LISTAR PERSONAS DE TRANSACCIONES EFECTIVIZADAS
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "ListaPersonasTransaEfec")]
    clsTransferenciaJSON ListaPersonasTransEfectivizadas(string sCodSocio, string sFecIni, string sFecFin);

    //**********************METODO PARA LISTAR TRANSACCIONES EFECTIVIZADAS
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "ListaTransaEfec")]
    clsTransferenciaJSON ListaTransEfectivizadas(string sCodSocio, string sCedulaBenefi, string sFecIni, string sFecFin);

    //***********************METODO PARA ELIMINAR TRANSACCION AUTORIZADA
    [OperationContract]
    [WebInvoke(Method = "POST",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "EliminaTransAuto")]
    clsRespuestasJSON EliminarTransaAuto(string sNumAuto);

    /*
     * METODOS REGISTRO CIVIL
     */
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ValidaRegCivil")]
    clsRegistroCivilJSON VerificaCedula(string sCedula);

    /*
     * METODOS ACTUALIZAR DATOS
    */
    //Metodo para actualizar datos socios postgresql
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ActualizarDatospg")]
    clsFacilitoJSON ActualizarDatospg(string sCodigoSocio, string sUsuarioWeb, string sLugarDireccion, string sCallePrincipal,
                                             string sCalleSecundaria, string sNumeroCasa, string sTelefono, string sPlataforma, string sDispositivo,
                                             string slugar_descripcion, string sreferencia, string scorreo);

    //**********METODO EMPRESA ELECTRICA CONSULTA*******************
    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "ConsultaEmpresaElectrica")]
    clsEmpresaElectricaJSON.clsRespuestaEmpresaElectrica CargarDatosEmpresaElectrica(string sCedulaSocio, string sCodContrato, string sCodigoSucursal, string sCodigoAgencia);    


    [OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "PagoEmpresaElectrica")]
    clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago GuardarRecaudacionEmpresaElectrica(string sPlataforma, string sNombreSocio, string sNumeroCuentaSocio,
                                                                                                    string sNumContrato, Decimal sMontoEfec, Decimal sValorComision, Decimal sMontoPagar,
                                                                                                    string sObservaciones, string sCodigoSucursal, string sCodigoAgencia,
                                                                                                    string sNombreMaquina, string sReference,

                                                                                                    string sCuentaActivaEmpElec, string sNumMedidor, string sDirServicio, string sDirDistritoCanton,
                                                                                                    Decimal sValConsumoKWH, Decimal sLecturaActual, string sCliHorario, Decimal sMesesPendientes,
                                                                                                    Decimal sMontEnergia, Decimal sMontoSubsidios, Decimal sMontoComercializacion, Decimal sMontoAlumPub,
                                                                                                    Decimal sTotServiElecAlumPub, Decimal sTotValPendientes, Decimal sMontoContriBomberos, Decimal sMontoTasaRecoBasura,
                                                                                                    Decimal sTotValRecuaTerceros, Decimal sTotRubElectricos, Decimal sMontoSubsidiosCocELectrica,
                                                                                                    Decimal sMontoSubCalenAgua, Decimal sMontoSubTariElec, Decimal sMontoSubTarifaDignidad,
                                                                                                    Decimal sTotalPagar,

                                                                                                    string sServicio);

    /*[OperationContract]
    [WebInvoke(Method = "POST",
          ResponseFormat = WebMessageFormat.Json,
          RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Wrapped,
          UriTemplate = "AnularPagoEmpresaElectrica")]
    clsEmpresaElectricaJSONPago.clsRespuestaEmpresaElectricaPago AnularRecaudacionEmpresaElectrica(string sNumPagoTransa);*/



    /*
     * METODOS PARA MANTENIMIENTO Y CONSULTA DE FAVORITOS DE PAGOS
     * 
     */
    [OperationContract]
    [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         RequestFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Wrapped,
         UriTemplate = "Favoritos")]
    clsRespuestasJSON MantenimientoFavoritos(string sCodSocio, string sCodProd, string sNumRef, string sDescripcion, string sOpcion);

    [OperationContract]
    [WebInvoke(Method = "POST",
         ResponseFormat = WebMessageFormat.Json,
         RequestFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Wrapped,
         UriTemplate = "ListaFavoritos")]
    clsFavoritosJSON ListaFavoritos(string sCodSocio, string sCodProducto);


    /***********************************************************************
     ****************************** AHORRO MOVIL****************************
     ***********************************************************************/

    /*
     * Grabar contrato ahorro movil
     */
    [OperationContract]
    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "ahorromovil/contrato")]
    clsSmartJSON<string> GrabarContratoAhorroMovil(string sCodSucursal,
                                      string sCodSocio,
                                      string sCodProducto,
                                      string sNumCuenta,
                                      string sCapital,
                                      string sDiasPlazo,
                                      string sHost,
                                      string sPlataforma,
                                      string sObservaciones,
                                      string sContratoGenerado,
                                      string sFechaVencimiento);

    /*
     * Precancelar contrato ahorro movil
     */
    [OperationContract]
    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "ahorromovil/precancelacion")]
    clsRespuestasJSON PrecancelarContratoAhorroMovil(string sCodigoAhorroMovil, string sPlataforma, string sTerminal);

    /*
     * Parametros ahorro movil
     */
    [OperationContract]
    [WebGet(UriTemplate = "ahorromovil/parametros/{sCodigoProducto}/{sCapital}",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Wrapped)]
    clsParametrosAhorroMovil ObtenerParametrosAM(string sCodigoProducto, string sCapital);

    //*************************ESTADO PUNTUACION
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "puntuacion/estado")]
    EstadoPuntuacion EstadoPuntuacion(string CodigoSocio, string FechaInicio, string FechaFin);

    //*************************DETALLE ESTADO PUNTOS
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "puntuacion/estado/detalle")]
    EstadoPuntuacion DetallePuntuacion(string CodigoSocio, string Fecha);

    //*************************DETALLE ESTADO PUNTOS EGRESOS
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "puntuacion/estado/detalleegreso")]
    DetallePuntosEgreso DetallePuntosEgreso(string CodigoSocio, string CodigoMovimiento, string Fecha);


    [WebInvoke(Method = "POST",
              BodyStyle = WebMessageBodyStyle.Wrapped,
              UriTemplate = "comprobanteServicios-pdf")]
    Stream ObtenerComprobantePdfBytes(string codigoContrato, string tipo, string fecha);

    [WebInvoke(Method = "POST",
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "comprobanteServiciosFacilito-pdf")]
    Stream ObtenerComprobantePdfFacilitoBytes(string codigoContrato, string secuencial, string tipo);

    [WebInvoke(Method = "POST",
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "comprobanteServiciosBanios-pdf")]
    Stream ObtenerComprobantePdfBaniosBytes(string cuenta, string fecha);

    //************************GUARDAR TRANSFERENCIAS INTERNAS Masivas
    
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GrabarTransInternaMasiva")]
    clsRespuestaGrabaTransInt GrabarTransIntMasiva(string jsonBeneficiario,
                                                    string sTranPlataforma, string sTranFecha, string sTranDispositivo,
                                                    string sTranSubtipo, string sSerId, string sSerNombre,
                                                    string sEstadoTransaccion, string sTranMensaje, string sErrorCodigo, string sErrorTipo,
                                                    string sErrorDescripcion,
                                                    string sCodigoIndFinanciera, string sCodigoTipoCuenta,
                                                    string sCliCodigoCore, string sInOut, string sTipoTransferencia,
                                                    string sCodLista);

    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "ListarFavoritosMasivaCabecera")]
    clsTransferenciaJSON ListaFavoritosMasivaCabecera();

    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "ListarFavoritosMasivaDetalle")]
    clsTransferenciaJSON ListaFavoritosMasivaDetalle(string sCodCabecera);

    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "MantenimientoFavoritosMasivaDetalle")]
    clsRespuestasJSON MantenimientoFavoritosMasivaDetalle(string sCodLista, string sCodProducto, string sCodMoneda, string sNumCuenta, string sHabilitado, string sValor, string sAccion);

    //*************************ESTADO PUNTUACION
    [OperationContract]
    [WebInvoke(Method = "POST",
             ResponseFormat = WebMessageFormat.Json,
             RequestFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Wrapped,
             UriTemplate = "tranvia/obtenerBoletosTranvia")]
    clsTransaccionTranViaJSON ObtenerBoletosTranvia(string flag);

    //*************************VERIFICA LICITUDES PENDIENTES
    [OperationContract]
    [WebGet(UriTemplate = "licitudes/verificacion",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<VerificaLicitudesResponse> VerificarLicitudesPendientes();

    //*************************GUARDAR RECHAZO LICITUDES
    [OperationContract]
    [WebGet(UriTemplate = "licitudes/rechazar",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<bool> GuardaRechazoLicitud();

    //*************************OBTIENE LICITUDES PENDIENTES
    [OperationContract]
    [WebGet(UriTemplate = "licitudes/obtener",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<ListaLicitudesPendientes> ListarLicitudesPendientes();

    //*************************OBTIENE LICITUDES PENDIENTES
    [OperationContract]
    [WebGet(UriTemplate = "licitudes/origenfondos",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<ListaOrigenDestinoFondos> ListarOrigenFondos();

    //*************************OBTIENE LICITUDES PENDIENTES
    [OperationContract]
    [WebGet(UriTemplate = "licitudes/destinofondos",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.WrappedRequest)]
    clsRespuestasJSON<ListaOrigenDestinoFondos> ListarDestinoFondos();

    //*************************OBTIENE LICITUDES PENDIENTES
    [OperationContract]
    [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "licitudes/guardar")]
    clsRespuestasJSON<string> GuardarDatosLicitud(GuardarDatosLicitudRequest request);

    //*************************************** Transacciones de licitud
    [OperationContract]
    [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        RequestFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.WrappedRequest,
        UriTemplate = "licitudes/obtenerTransaccionesLicitud")]
    clsRespuestasJSON<List<TransaccionesLicitud>> ObtenerTransaccionesLicitud(int codigoSocio, int numeroSecuencia);

}