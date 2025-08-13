using CapaConsultas.Modelos;
using CapaDatosDocumentos;
using CapaDeDatosCredito.Modelos;
using CapaDeDatosFacilito;
using CapaModelo;
using CapaProductosSmart.Modelos;
using CapaSeguridadesAPI;
using CapaWebServicesEQUIFAX;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class CreditoSmartService : ICreditoSmartService
{
    public clsRespuestasJSON<DatosMaximosProductoCredito> ObtenerDatosMaximosProducto(int codigoProducto)
    {
        clsRespuestasJSON<DatosMaximosProductoCredito> respuesta = new clsRespuestasJSON<DatosMaximosProductoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

        return respuesta;
        //var recursos = new RecursosCreditoSmart(GetSession());
        //return recursos.ObtenerDatosMaximosProducto(codigoProducto);
    }

    public clsRespuestasJSON<DatosMaximosProductoCredito> ObtenerRangoDatosMaximosCredito(decimal montoSolicitado)
    {
        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerRangoDatosMaximosCredito(montoSolicitado);
    }

    public clsRespuestasJSON<DatosProductoSocioCredito> ObtenerDatosProductoSocio(int codigoProducto, long codigoSocio, int tipoCredito)
    {
        clsRespuestasJSON<DatosProductoSocioCredito> respuesta = new clsRespuestasJSON<DatosProductoSocioCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "Estimado(a) Socio(a), su solicitud de crédito SMART no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";
        return respuesta;
        //var recursos = new RecursosCreditoSmart(GetSession());
        //return recursos.ObtenerDatosProductoSocio(codigoProducto, codigoSocio, tipoCredito);
    }

    public clsRespuestasJSON<DatosProductoCredito> ObtenerDatosProducto(int codigoProducto, long codigoSocio, int tipoCredito)
    {
        clsRespuestasJSON<DatosProductoCredito> respuesta = new clsRespuestasJSON<DatosProductoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

        return respuesta;

        //var recursos = new RecursosCreditoSmart(GetSession());
        //return recursos.ObtenerDatosProducto(codigoProducto, codigoSocio, tipoCredito);
    }

    public clsRespuestasJSON<DatosProductoCredito> ObtenerDatosProducto1(int codigoProducto, long codigoSocio, int tipoCredito)
    {

        clsRespuestasJSON<DatosProductoCredito> respuesta = new clsRespuestasJSON<DatosProductoCredito>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No se pudieron obtener los datos del producto Credito Smart.";

        return respuesta;

        //        var recursos = new RecursosCreditoSmart(GetSession());
        //      return recursos.ObtenerDatosProducto(codigoProducto, codigoSocio, tipoCredito);


    }

    public clsRespuestasJSON<int> ObtenerPlazoMaximo(decimal montoSolicitado, decimal codigoSocio)
    {
        clsRespuestasJSON<int> respuesta = new clsRespuestasJSON<int>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = 0 };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición.";
        return respuesta;

        //    var recursos = new RecursosCreditoSmart(GetSession());
        //    return recursos.ObtenerPlazoMaximo(montoSolicitado,codigoSocio);
    }

    public clsRespuestasJSON<int> ObtenerProdPlazoMaximo(decimal montoSolicitado, decimal codigoSocio, decimal codigoProducto)
    {
        clsRespuestasJSON<int> respuesta = new clsRespuestasJSON<int>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = 0 };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "Petición no procesada";
        return respuesta;
        // var recursos = new RecursosCreditoSmart(GetSession());
        // return recursos.ObtenerProdPlazoMaximo(montoSolicitado, codigoSocio, codigoProducto);
    }

    public clsRespuestasJSON ejecutarAnalisisDatosSocio(string codigoSocio, string cedulaSocio)
    {

        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        respuesta.CodigoError = "0";
        respuesta.DescripcionError = "Ya se ejecuto el analisis de datos anteriormente para este socio.";
        return respuesta;

        /*
        RecursosEquifax equi = new RecursosEquifax();
        clsRespuestasJSON resp;
        string sCodigoError, sDescripcionError, sSegmentacion = "";
        //var score = equi.getScoreEquifaxNew(codigoSocio, out sCodigoError, out sDescripcionError, out sSegmentacion);
        var score = 0;
        var recursos = new RecursosCreditoSmart(GetSession());
        //Valida si ya existe el score interno para volver a ejecutar el análisis
        if (score == 0 || score == -1)
        {

            //Valida que exista la data de Equifax
            //Ejecuta con la data de Equifax
            
            resp = recursos.ejecutarAnalisisDatosSocio(cedulaSocio);

            //LogError.LogFile(new ErrorParams{CodigoSocio = codigoSocio.ToString(),IdDispositivo = "APP",Plataforma = "APP",Mensaje = resp.DescripcionError + " | Analisis de Datos ejecutado | Cédula: " + cedulaSocio,Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",});
            
              recursos.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 2-1", "Procesar Analisis de Datos Interno",
                "Sobre el nuevo Modelo", "Pantalla Informacion Contacto", resp.DescripcionError, "", "APP");

            return resp;
        }
        else {
            clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
            respuesta.CodigoError = "0";
            respuesta.DescripcionError = "Ya se ejecuto el analisis de datos anteriormente para este socio.";

            //LogError.LogFile(new ErrorParams{CodigoSocio = codigoSocio.ToString(),IdDispositivo = "APP",Plataforma = "APP",Mensaje = respuesta.DescripcionError + " | Cédula: " + cedulaSocio,Forma = "ANALISIS DATOS SOCIO - CREDITO SMART",});
        
            recursos.guardarRegistroFlujoCreditoSmartSocio(codigoSocio.ToString(), "1", "", "PASO 2-2", "Consultar Analisis de Datos Interno",
                "SI Existe", "Pantalla Informacion Contacto", respuesta.DescripcionError, "", "APP");

            return respuesta;
        }*/
    }

    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerCumplimientoRequisitos(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP")
    {

        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };

        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";

        return respuesta;

        /*

        if (string.IsNullOrEmpty(plataforma))
        {
            plataforma = "APP";
        }

        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerCumplimientoRequisitos(codigoSocio, cedulaSocio, codigoProducto, tipoCredito, montoSolicitado, plazoMeses,
            tasaInteres, plataforma);

        */
    }

    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCumplimientoRequisitos(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP")
    {
        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No proceso petico";
        return respuesta;
        /*
        if (string.IsNullOrEmpty(plataforma))
        {
            plataforma = "APP";
        }

        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerNewCumplimientoRequisitos(codigoSocio, cedulaSocio, codigoProducto, tipoCredito, montoSolicitado, plazoMeses,
            tasaInteres, plataforma);*/
    }

    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCumplimientoRequisitos2(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, string numCredNovado1, string numCredNovado2, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP")
    {

        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No proceso pedido";
        return respuesta;

        /*
        if (string.IsNullOrEmpty(plataforma))
        {
            plataforma = "APP";
        }

        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerNewCumplimientoRequisitos2(codigoSocio, cedulaSocio, codigoProducto, tipoCredito, numCredNovado1, numCredNovado2, montoSolicitado, plazoMeses,
            tasaInteres, plataforma);*/
    }

    public clsRespuestasJSON<DatosScoreCredito> ConsultarScoreEquifax(long codigoSocio, string cedulaSocio, int codigoProducto,
        decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP")
    {

        if (string.IsNullOrEmpty(plataforma)) plataforma = "APP";

        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ConsultarScoreEquifax(codigoSocio, cedulaSocio, codigoProducto, montoSolicitado, plazoMeses, tasaInteres, plataforma);
    }

    public clsRespuestasJSON<DatosScoreCredito> ObtenerScoreEquifax(long codigoSocio, string cedulaSocio, int codigoProducto,
        decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP")
    {

        if (string.IsNullOrEmpty(plataforma)) plataforma = "APP";

        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerScoreEquifax(codigoSocio, cedulaSocio, codigoProducto, montoSolicitado, plazoMeses, tasaInteres, plataforma);
    }

    public clsRespuestasJSON<MensajesMETA> ObtenerMensajeCredPreAprobado(string codigoSocio)
    {
        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerMensajesCreditoPreApro(Convert.ToDecimal(codigoSocio));
    }

    public clsRespuestasJSON<List<CredTipoGarantia>> ObtenerTiposGarantias()
    {
        clsRespuestasJSON<List<CredTipoGarantia>> respuesta = new clsRespuestasJSON<List<CredTipoGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";
        return respuesta;

        // var recursos = new RecursosCreditoSmart(GetSession());
        //return recursos.ObtenerTiposGarantias();
    }

    public clsRespuestasJSON<List<CredTipoGarantia>> ObtenerTiposGarantiasSocio(string tipoCredito, decimal sNumeroCredNovado1, decimal sNumeroCredNovado2)
    {
        clsRespuestasJSON<List<CredTipoGarantia>> respuesta = new clsRespuestasJSON<List<CredTipoGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";
        return respuesta;

        //var recursos = new RecursosCreditoSmart(GetSession());
        //return recursos.ObtenerTiposGarantiasSocio(tipoCredito, sNumeroCredNovado1, sNumeroCredNovado2);
    }


    public clsRespuestasJSON<List<CredGarantia>> ObtenerGarantiasDisponibles(string codigoProducto)
    {
        /* int codProducto = 0;
         try
         {
             codProducto = int.Parse(codigoProducto);
             var recursos = new RecursosCreditoSmart(GetSession());
             return recursos.ObtenerGarantiasDisponibles(codProducto);
         }
         catch
         {
             return new clsRespuestasJSON<List<CredGarantia>> { sPayload = null, sRespuesta = new clsRespuestasJSON { CodigoError = "1", DescripcionError = "El codigo de producto debe ser numerico" } };
         }        */
        clsRespuestasJSON<List<CredGarantia>> respuesta = new clsRespuestasJSON<List<CredGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa petición";
        return respuesta;
    }


    public clsRespuestasJSON<List<CredGarantia>> ObtenerGarantiasDisponiblesTipo(string codigoProducto, string tipoCredito)
    {
        /* int codProducto = 0;
         int tipCredito = 0;
         try
         {
             codProducto = int.Parse(codigoProducto);
             tipCredito = int.Parse(tipoCredito);
             var recursos = new RecursosCreditoSmart(GetSession());
             return recursos.ObtenerGarantiasDisponiblesTipo(codProducto, tipCredito);
         }
         catch
         {
             return new clsRespuestasJSON<List<CredGarantia>> { sPayload = null, sRespuesta = new clsRespuestasJSON { CodigoError = "1", DescripcionError = "El codigo de producto debe ser numerico" } };
         }*/

        clsRespuestasJSON<List<CredGarantia>> respuesta = new clsRespuestasJSON<List<CredGarantia>> { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };


        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "Estimado(a) Socio(a), su solicitud de crédito SMART no pudo ser procesada. Por favor, acérquese a una de nuestras oficinas para un asesoramiento personalizado.";
        return respuesta;
    }


    public clsRespuestasJSON<VeredictoRequisitoCreditoSmart> ObtenerNewCondicionesGarantia(long codigoSocio, string cedulaSocio, int codigoProducto,
        int tipoCredito, string numCredNovado1, string numCredNovado2, decimal refGarantia, decimal montoSolicitado, int plazoMeses, decimal tasaInteres, string plataforma = "APP")
    {
        clsRespuestasJSON<VeredictoRequisitoCreditoSmart> respuesta = new clsRespuestasJSON<VeredictoRequisitoCreditoSmart>() { sRespuesta = new clsRespuestasJSON { CodigoError = "0" }, sPayload = null };
        respuesta.sRespuesta.CodigoError = "1";
        respuesta.sRespuesta.DescripcionError = "No procesa peticón";
        return respuesta;

        /*
        if (string.IsNullOrEmpty(plataforma))
        {
            plataforma = "APP";
        }
        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerNewCondicionesGarantia(codigoSocio, cedulaSocio, codigoProducto, tipoCredito, numCredNovado1, numCredNovado2, refGarantia, montoSolicitado, plazoMeses,
            tasaInteres, plataforma);
        */
    }

    public clsRespuestasJSON VerificarCondicionCertAporta()
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = string.Empty };
        respuesta.CodigoError = "1";
        respuesta.DescripcionError = "No procesa solicitud";
        return respuesta;

        //var recursos = new RecursosCreditoSmart(GetSession());
        // return recursos.VerificarCondicionCertAporta();
    }

    public clsRespuestasJSON GenerarCreditoSmart(string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1, string numCredNovado2, string sOficialAsesor)
    {

        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };
        respuesta.CodigoError = "6";
        respuesta.DescripcionError = "Su credito no ha sido generado";
        respuesta.TipoError = "ERROR";
        return respuesta;


        Sesion sesion = GetSession();
        var recursos = new RecursosCreditoSmart(sesion);
        int codProdCreditoSmart = 61;

        string oficialAsesor = "";

        if (sOficialAsesor != null) oficialAsesor = sOficialAsesor;

        // Validar datos de socios bloqueados
        bool bloqueado = recursos.sociosBloqueados(sesion.CodigoSocio, "1", "61");
        if (bloqueado)
        {
            respuesta.CodigoError = "666";
            respuesta.TipoError = "BLOQUEADO CREDITO SMART";
            respuesta.DescripcionError = "No puede acceder a un crédito smart";
            return respuesta;
        }

        // TODO: Validar cuenta desembolso

        string numeroCred = string.Empty;
        int numCredNova1, numCredNova2;
        try
        {
            numCredNova1 = int.Parse(numCredNovado1);
        }
        catch
        {
            numCredNova1 = 0;
        }

        try
        {
            numCredNova2 = int.Parse(numCredNovado2);
        }
        catch
        {
            numCredNova2 = 0;
        }
        int tipoCred = numCredNova1 == 0 && numCredNova2 == 0 ? 1 : 2; // 1: normal, 2: novacion

        var datosProducto = recursos.ObtenerDatosProducto(codProdCreditoSmart, long.Parse(sesion.CodigoSocio), tipoCred);
        //var datosProducto = recursos.ObtenerDatosProductoSocio (codProdCreditoSmart, long.Parse(sesion.CodigoSocio), tipoCred);

        respuesta = recursos.GenerarCreditoSmartTemp(codProdCreditoSmart.ToString(), montoSolicitado, plazoCuotas, obsDestEco, tipoAmortiza, out numeroCred,
            dispositivo, plataforma, tipoGarantia, codProdGarantia, refGarantia, fechaPrimerDebito, cuentaDesembolso, numCredNovado1, numCredNovado2);

        if (respuesta.CodigoError != "0")
        {
            return respuesta;
        }

        string documentoPagare = string.Empty;
        respuesta = recursos.FirmarDocumentos(numeroCred, descripcionDestino, codProdCreditoSmart.ToString(), plazoCuotas, datosProducto.sPayload.TasaInteres.ToString(), tipoGarantia, codProdGarantia, out documentoPagare);
        if (respuesta.CodigoError != "0")
        {
            return respuesta;
        }

        respuesta = recursos.CompletarProcesoCreditoSmart(numeroCred, codProdCreditoSmart.ToString(), codDestino, descripcionDestino, montoSolicitado, plazoCuotas,
            tipoAmortiza, obsDestEco, numCredNovado1, numCredNovado2, dispositivo, plataforma, tipoGarantia, codProdGarantia, refGarantia,
            fechaPrimerDebito, cuentaDesembolso, documentoPagare);
        if (respuesta.CodigoError != "0")
        {
            return respuesta;
        }

        //***** Registro de ejecutivo ******
        RecursosSmart recursosSmart = new RecursosSmart();
        if (oficialAsesor != "") recursosSmart.registroOficialAsesor(oficialAsesor, "CRED_SMART", numeroCred, Decimal.Parse(montoSolicitado), "", plataforma, sesion.CodigoSocio, "1", Decimal.Parse(plazoCuotas), datosProducto.sPayload.TasaInteres, cuentaDesembolso);

        respuesta.CodigoError = "0";
        respuesta.DescripcionError = "Su credito ha sido generado exitosamente con número de crédito: " + numeroCred;
        respuesta.TipoError = documentoPagare;
        return respuesta;
    }

    public clsRespuestasJSON GenerarNewCreditoSmart(string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1,
        string numCredNovado2, string sOficialAsesor, string tasaInteres)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };

        respuesta.CodigoError = "6";
        respuesta.DescripcionError = "Su credito no ha sido generado";
        respuesta.TipoError = "ERROR";
        return respuesta;


        Sesion sesion = GetSession();
        var recursos = new RecursosCreditoSmart(sesion);
        int codProdCreditoSmart = 61;

        // Si no posee una garantia de plazo fijo
        if (tipoGarantia != "04")
        {
            try
            {
                DateTime fechaActual = DateTime.Now;
                DateTime fechaMin = fechaActual.AddMonths(1);
                DateTime fechaMax = fechaMin.AddDays(45);
                DateTime fecha = Convert.ToDateTime(fechaPrimerDebito);

                if (fecha.Date < fechaMin.Date || fecha.Date > fechaMax.Date)
                {
                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = "sPVError : CREDITO SMART. Debe escoger una fecha de primer debito entre: " + fechaMin.ToString("dd/MM/yyyy") + " y " + fechaMax.ToString("dd/MM/yyyy");

                    LogError.LogFile(new ErrorParams
                    {
                        Forma = "FECHA PRIMER DEBITO CREDITO SMART",
                        Mensaje = respuesta.DescripcionError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = respuesta.DescripcionError + " - Fecha Enviada: " + fechaPrimerDebito
                    });

                    return respuesta;
                }

                if (fecha.Day <= 2 || fecha.Day >= 25)
                {
                    respuesta.CodigoError = "1";
                    respuesta.DescripcionError = "sPVError : CREDITO SMART. La fecha de primer debito debe estar comprendida entre los dias 3 y 24 de cada mes";

                    LogError.LogFile(new ErrorParams
                    {
                        Forma = "FECHA PRIMER DEBITO CREDITO SMART",
                        Mensaje = respuesta.DescripcionError,
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = respuesta.DescripcionError + " - Fecha Enviada: " + fechaPrimerDebito
                    });

                    return respuesta;
                }
            }
            catch { }
        }

        if (tasaInteres == null)
        {
            tasaInteres = "15.20";
        }

        string oficialAsesor = "";

        if (sOficialAsesor != null) oficialAsesor = sOficialAsesor;

        // Validar datos de socios bloqueados
        bool bloqueado = recursos.sociosBloqueados(sesion.CodigoSocio, "1", "61");
        if (bloqueado)
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", "", "PASO 7-1", "Generar Credito Smart",
               "", "Pantalla Aceptacion de Credito", "", "BLOQUEADO CREDITO SMART", "APP");
            respuesta.CodigoError = "666";
            respuesta.TipoError = "BLOQUEADO CREDITO SMART";
            respuesta.DescripcionError = "No puede acceder a un crédito smart";
            return respuesta;
        }

        //Obtener inofrmacion del socio
        Socio socio = new RecursosSocios().ObtenerDatosSocio(sesion.CodigoSocio);

        // TODO: Validar cuenta desembolso

        string numeroCred = string.Empty;
        int numCredNova1, numCredNova2;
        try
        {
            numCredNova1 = int.Parse(numCredNovado1);
        }
        catch
        {
            numCredNova1 = 0;
        }

        try
        {
            numCredNova2 = int.Parse(numCredNovado2);
        }
        catch
        {
            numCredNova2 = 0;
        }
        int tipoCred = numCredNova1 == 0 && numCredNova2 == 0 ? 1 : 2; // 1: normal, 2: novacion
        //fechaPrimerDebito = "2023-09-24T14:35:18.307Z";
        respuesta = recursos.GenerarNewCreditoSmartTemp(codProdCreditoSmart.ToString(), montoSolicitado, plazoCuotas, obsDestEco, tipoAmortiza, out numeroCred,
            dispositivo, plataforma, tipoGarantia, codProdGarantia, refGarantia, fechaPrimerDebito, cuentaDesembolso, numCredNovado1, numCredNovado2);

        if (respuesta.CodigoError != "0")
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-2", "Generar Credito Smart",
              "Generacion de Tablas Temporales", "Pantalla Aceptacion de Credito", "", respuesta.DescripcionError, "APP");
            return respuesta;
        }
        else
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-2", "Generar Credito Smart",
              "Generacion de Tablas Temporales", "Pantalla Aceptacion de Credito", "Se Genero correctamente tablas temporales", "", "APP");
        }

        string documentoPagare = string.Empty;
        respuesta = recursos.FirmarDocumentosV2(numeroCred, descripcionDestino, codProdCreditoSmart.ToString(), plazoCuotas, tasaInteres, tipoGarantia, codProdGarantia, out documentoPagare, false);

        if (respuesta.CodigoError != "0")
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-3", "Generar Credito Smart",
              "Firma de Documentos", "Pantalla Aceptacion de Credito", "", respuesta.DescripcionError, "APP");
            //Si existe error se cambia de estado la peticion para que se pueda volver a ejecutar la solicitud de crédito
            clsRespuestasJSON respuesta2 = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };
            //ESTADOS CREDITO: 'A','Aprobado','L','Liquidado','C','Cancelado','N','Negado','P','Pendiente','T','Tecnico Aprobado','R','Revision','X','Excepcion',
            //'E','Eliminado (este estado fue consultado a soporte)'
            respuesta2 = recursos.CambiarEstadosCreditos(decimal.Parse(numeroCred), "3", "E", socio.CodigoEmpresa, socio.CodigoAgencia, socio.CodigoSucursal, dispositivo, "Se  cambia de Estado al crédito por falla de la firma electrónica - Socio: " + sesion.CodigoSocio); //Eliminado
            if (respuesta2.CodigoError != "0") //Hubo error al cambiar automaticamente el estado del credito(para permitir nuevo proceso de crédito)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = respuesta2.DescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta2.CodigoError
                });
                recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-3", "Generar Credito Smart",
                "Error al cambiar estado credito - LIBERAR CREDITO", "Pantalla Aceptacion de Credito", "", respuesta2.DescripcionError, "APP");
            }
            else
            {
                recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-3", "Generar Credito Smart",
                "Firma de Documentos LIBERAR CREDITO", "Pantalla Aceptacion de Credito", "Se cambio estado de credito correctamente", "", "APP");
            }
            return respuesta;
        }
        else
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-3", "Generar Credito Smart",
            "Firma de Documentos", "Pantalla Aceptacion de Credito", "Se Firmo Correctamente los documentos", "", "APP");
        }

        respuesta = recursos.CompletarProcesoCreditoSmart(numeroCred, codProdCreditoSmart.ToString(), codDestino, descripcionDestino, montoSolicitado, plazoCuotas,
            tipoAmortiza, obsDestEco, numCredNovado1, numCredNovado2, dispositivo, plataforma, tipoGarantia, codProdGarantia, refGarantia,
            fechaPrimerDebito, cuentaDesembolso, documentoPagare);

        if (respuesta.CodigoError != "0")
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-4", "Generar Credito Smart",
            "REGISTRO DE TRANSACCIONES Credito Smart", "Pantalla Aceptacion de Credito", "", respuesta.DescripcionError, "APP");
            //Si existe error se cambia de estado la peticion para que se pueda volver a ejecutar la solicitud de crédito
            clsRespuestasJSON respuesta2 = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };
            //ESTADOS CREDITO: 'A','Aprobado','L','Liquidado','C','Cancelado','N','Negado','P','Pendiente','T','Tecnico Aprobado','R','Revision','X','Excepcion',
            //'E','Eliminado (este estado fue consultado a soporte)'
            respuesta2 = recursos.CambiarEstadosCreditos(decimal.Parse(numeroCred), "3", "E", socio.CodigoEmpresa, socio.CodigoAgencia, socio.CodigoSucursal, dispositivo, "Se  cambia de Estado al crédito por error en la generación de transaciones Socio: " + sesion.CodigoSocio); //Eliminado
            if (respuesta2.CodigoError != "0") //Hubo error al cambiar automaticamente el estado del credito(para permitir nuevo proceso de crédito)
            {
                LogError.LogFile(new ErrorParams
                {
                    Forma = "DATOS PRODUCTO CREDITO SMART",
                    Mensaje = respuesta2.DescripcionError,
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = respuesta2.CodigoError
                });
                recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-4", "Generar Credito Smart",
                   "REGISTRO DE TRANSACCIONES Credito Smart CAMBIAR ESTADO", "Pantalla Aceptacion de Credito", "", respuesta2.DescripcionError, "APP");
            }
            else
            {
                recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-4", "Generar Credito Smart",
                   "REGISTRO DE TRANSACCIONES Credito Smart CAMBIAR ESTADO", "Pantalla Aceptacion de Credito", "Se cambio estado de credito correctamente", "", "APP");
            }

            return respuesta;
        }

        //***** Registro de ejecutivo ******
        RecursosSmart recursosSmart = new RecursosSmart();
        if (oficialAsesor != "") recursosSmart.registroOficialAsesor(oficialAsesor, "CRED_SMART", numeroCred, Decimal.Parse(montoSolicitado), "", plataforma, sesion.CodigoSocio, "1", Decimal.Parse(plazoCuotas), Decimal.Parse(tasaInteres), cuentaDesembolso);
        recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 7-4", "Generar Credito Smart",
           "REGISTRO DE TRANSACCIONES Credito Smart", "Pantalla Aceptacion de Credito Smart", "Su credito ha sido generado exitosamente con número de crédito", "", "APP");

        //***** Envío de notificación a socio ******
        respuesta = recursos.NotificarSocio(numeroCred, codProdCreditoSmart.ToString(), codProdGarantia, tipoGarantia, refGarantia, sesion.CodigoSocio);

        if (respuesta.CodigoError != "0")
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 11", "Notificar Documentos Credito Smart",
              "Notificar Firma de Documentos", "Pantalla Aceptacion de Credito Smart", "", respuesta.DescripcionError, "APP");

            LogError.LogFile(new ErrorParams
            {
                Forma = "DATOS PRODUCTO CREDITO SMART",
                Mensaje = respuesta.DescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = respuesta.CodigoError
            });
            return respuesta;
        }
        else
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 11", "Generar Credito Smart",
            "Notificar Documentos Crédito Smart", "Pantalla Aceptacion de Credito Smart", "Se Notificó Correctamente los documentos", "", "APP");
        }


        //***** Respuesta final de Generación de crédito smart ******
        respuesta.CodigoError = "0";
        respuesta.DescripcionError = "Su credito ha sido generado exitosamente con número de crédito: " + numeroCred;
        respuesta.TipoError = documentoPagare;
        return respuesta;
    }


    public clsRespuestasJSON Notificar_DocCredSmart_Socio(string numeroCred, string codProdCreditoSmart, string tipoGarantia, string codProdGarantia, string refGarantia,
       string sCodSocio)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };
        Sesion sesion = GetSession();
        var recursos = new RecursosCreditoSmart(sesion);


        //***** Envío de notificación a socio ******
        respuesta = recursos.NotificarSocio(numeroCred, codProdCreditoSmart, codProdGarantia, tipoGarantia, refGarantia, sCodSocio);

        if (respuesta.CodigoError != "0")
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sCodSocio, "1", numeroCred, "PASO 11", "Notificar Documentos Credito Smart",
              "Notificar Firma de Documentos", "Servicio de Notificación Documentos de Credito Smart", "", respuesta.DescripcionError, "APP");
            //Si existe error se cambia de estado la peticion para que se pueda volver a ejecutar la solicitud de crédito
            clsRespuestasJSON respuesta2 = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };

            LogError.LogFile(new ErrorParams
            {
                Forma = "DATOS PRODUCTO CREDITO SMART",
                Mensaje = respuesta.DescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = respuesta.CodigoError
            });
            return respuesta;
        }
        else
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(sesion.CodigoSocio, "1", numeroCred.ToString(), "PASO 11", "Generar Credito Smart",
            "Notificar Documentos Crédito Smart", "Servicio de Notificación Documentos de Credito Smart", "Se Notificó Correctamente los documentos", "", "APP");
        }


        //***** Respuesta final de Generación de crédito smart ******
        respuesta.CodigoError = "0";
        respuesta.DescripcionError = "Se ha enviado notificación de documentos credito Smart exitosamente con número de crédito: " + numeroCred;
        respuesta.TipoError = "Notificar Doucmentos Crédito Smart";
        return respuesta;
    }


    public clsRespuestasJSON GenerarDocsCredSmart(string numeroCred, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1,
        string numCredNovado2, string sOficialAsesor, string tasaInteres, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };
        Sesion sesion = GetSession();
        var recursos = new RecursosCreditoSmart(sesion);
        int codProdCreditoSmart = 61;

        if (tasaInteres == null)
        {
            tasaInteres = "14.75";
        }

        string oficialAsesor = "";

        if (sOficialAsesor != null) oficialAsesor = sOficialAsesor;

        // Validar datos de socios bloqueados
        bool bloqueado = recursos.sociosBloqueados(codigoSocio, "1", "61");
        if (bloqueado)
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(codigoSocio, "1", "", "PASO 7-1", "Generar Credito Smart",
               "", "Pantalla Aceptacion de Credito", "", "BLOQUEADO CREDITO SMART", "APP");
            respuesta.CodigoError = "666";
            respuesta.TipoError = "BLOQUEADO CREDITO SMART";
            respuesta.DescripcionError = "No puede acceder a un crédito smart";
            return respuesta;
        }

        //Obtener inofrmacion del socio
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);

        // TODO: Validar cuenta desembolso

        int numCredNova1, numCredNova2;
        try
        {
            numCredNova1 = int.Parse(numCredNovado1);
        }
        catch
        {
            numCredNova1 = 0;
        }

        try
        {
            numCredNova2 = int.Parse(numCredNovado2);
        }
        catch
        {
            numCredNova2 = 0;
        }
        int tipoCred = numCredNova1 == 0 && numCredNova2 == 0 ? 1 : 2; // 1: normal, 2: novacion

        string documentoPagare = string.Empty;
        respuesta = recursos.FirmarDocsV2(numeroCred, descripcionDestino, codProdCreditoSmart.ToString(), plazoCuotas, tasaInteres, tipoGarantia, codProdGarantia, out documentoPagare, sinFirmas, codigoSocio, identifSocio, codigoSucursal);

        if (respuesta.CodigoError != "0")
        {

            LogError.LogFile(new ErrorParams
            {
                Forma = "DATOS PRODUCTO CREDITO SMART",
                Mensaje = respuesta.DescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = respuesta.CodigoError
            });
        }
        return respuesta;
    }


    public clsRespuestasJSON GenerarSolCredSmart(string numeroCred, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1,
        string numCredNovado2, string sOficialAsesor, string tasaInteres, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };
        Sesion sesion = GetSession();
        var recursos = new RecursosCreditoSmart(sesion);
        int codProdCreditoSmart = 61;

        if (tasaInteres == null)
        {
            tasaInteres = "14.75";
        }

        string oficialAsesor = "";

        if (sOficialAsesor != null) oficialAsesor = sOficialAsesor;

        // Validar datos de socios bloqueados
        bool bloqueado = recursos.sociosBloqueados(codigoSocio, "1", "61");
        if (bloqueado)
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(codigoSocio, "1", "", "PASO 7-1", "Generar Credito Smart",
               "", "Pantalla Aceptacion de Credito", "", "BLOQUEADO CREDITO SMART", "APP");
            respuesta.CodigoError = "666";
            respuesta.TipoError = "BLOQUEADO CREDITO SMART";
            respuesta.DescripcionError = "No puede acceder a un crédito smart";
            return respuesta;
        }

        //Obtener inofrmacion del socio
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);

        // TODO: Validar cuenta desembolso

        int numCredNova1, numCredNova2;
        try
        {
            numCredNova1 = int.Parse(numCredNovado1);
        }
        catch
        {
            numCredNova1 = 0;
        }

        try
        {
            numCredNova2 = int.Parse(numCredNovado2);
        }
        catch
        {
            numCredNova2 = 0;
        }
        int tipoCred = numCredNova1 == 0 && numCredNova2 == 0 ? 1 : 2; // 1: normal, 2: novacion

        string documentoPagare = string.Empty;
        respuesta = recursos.FirmarDocSolV2(numeroCred, descripcionDestino, codProdCreditoSmart.ToString(), plazoCuotas, tasaInteres, tipoGarantia, codProdGarantia, out documentoPagare, sinFirmas, codigoSocio, identifSocio, codigoSucursal);

        if (respuesta.CodigoError != "0")
        {

            LogError.LogFile(new ErrorParams
            {
                Forma = "DATOS PRODUCTO CREDITO SMART",
                Mensaje = respuesta.DescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = respuesta.CodigoError
            });
        }
        return respuesta;
    }


    public clsRespuestasJSON GenerarTabCredSmart(string numeroCred, string montoSolicitado, string plazoCuotas, string obsDestEco,
        string tipoAmortiza, string dispositivo, string plataforma, string tipoGarantia, string codProdGarantia, string refGarantia,
        string fechaPrimerDebito, string cuentaDesembolso, string descripcionDestino, string codDestino, string numCredNovado1,
        string numCredNovado2, string sOficialAsesor, string tasaInteres, Boolean sinFirmas, string codigoSocio, string identifSocio, string codigoSucursal)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "" };
        Sesion sesion = GetSession();
        var recursos = new RecursosCreditoSmart(sesion);
        int codProdCreditoSmart = 61;

        if (tasaInteres == null)
        {
            tasaInteres = "14.75";
        }

        string oficialAsesor = "";

        if (sOficialAsesor != null) oficialAsesor = sOficialAsesor;

        // Validar datos de socios bloqueados
        bool bloqueado = recursos.sociosBloqueados(codigoSocio, "1", "61");
        if (bloqueado)
        {
            recursos.guardarRegistroFlujoCreditoSmartSocio(codigoSocio, "1", "", "PASO 7-1", "Generar Credito Smart",
               "", "Pantalla Aceptacion de Credito", "", "BLOQUEADO CREDITO SMART", "APP");
            respuesta.CodigoError = "666";
            respuesta.TipoError = "BLOQUEADO CREDITO SMART";
            respuesta.DescripcionError = "No puede acceder a un crédito smart";
            return respuesta;
        }

        //Obtener inofrmacion del socio
        Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio);

        // TODO: Validar cuenta desembolso

        int numCredNova1, numCredNova2;
        try
        {
            numCredNova1 = int.Parse(numCredNovado1);
        }
        catch
        {
            numCredNova1 = 0;
        }

        try
        {
            numCredNova2 = int.Parse(numCredNovado2);
        }
        catch
        {
            numCredNova2 = 0;
        }
        int tipoCred = numCredNova1 == 0 && numCredNova2 == 0 ? 1 : 2; // 1: normal, 2: novacion

        string documentoPagare = string.Empty;
        respuesta = recursos.FirmarDocTablaV2(numeroCred, descripcionDestino, codProdCreditoSmart.ToString(), plazoCuotas, tasaInteres, tipoGarantia, codProdGarantia, out documentoPagare, sinFirmas, codigoSocio, identifSocio, codigoSucursal);

        if (respuesta.CodigoError != "0")
        {

            LogError.LogFile(new ErrorParams
            {
                Forma = "DATOS PRODUCTO CREDITO SMART",
                Mensaje = respuesta.DescripcionError,
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = respuesta.CodigoError
            });
        }
        return respuesta;
    }


    //********************************************************************************
    //*********************************PAGOS DE CREDITO*******************************
    //********************************************************************************
    public clsRespuestasJSON<ComprobPagoCredito> RealizarPrecancelacionCredito(int codigoMoneda, long codigoSocioDeudor, long numeroCredito,
        decimal valorTotal, long numeroCuentaDebito, int codigoSucursalDeudor, int codigoConceptoPrecancela,
        int codigoSubconceptoPrecancela, string observaciones, string idDispositivo, int codigoTipoInstFinan,
        string nombreInstFinan, string cuentaCorrienteInstFinan, string plataforma)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.RealizarPrecancelacionCredito(new PrecancelacionCredito
        {
            CodigoMoneda = codigoMoneda,
            CodigoSocio = codigoSocioDeudor,
            NumeroCredito = numeroCredito,
            ValorTotal = valorTotal,
            NumeroCuenta = numeroCuentaDebito,
            CodigoSucursal = codigoSucursalDeudor,
            CodigoConceptoPrecancela = codigoConceptoPrecancela,
            CodigoSubConceptoPrecancela = codigoSubconceptoPrecancela,
            Observaciones = observaciones,
            CodigoMaquina = idDispositivo,
            Institucion = new InstitucionSPI
            {
                CodigoTipoInstitucion = codigoTipoInstFinan,
                NombreInstitucion = nombreInstFinan,
                CuentaCorriente = cuentaCorrienteInstFinan
            },
            Plataforma = plataforma
        });
    }

    public clsRespuestasJSON<ComprobPagoCredito> RealizarAnticipoPagoCuotasCredito(int codigoMoneda, decimal valorPago, long codigoSocioDeudor,
        long nroCredito, long nroCuenta, int codigoSucursalDeudor,
        string observaciones, int codigoConceptoPrecancela, int nroCuotasPaga, string idDispositivo, string plataforma)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.RealizarAnticipoPagoCuotasCredito(new PagoCuotasCredito
        {
            CodigoMoneda = codigoMoneda,
            ValorPago = valorPago,
            CodigoSocio = codigoSocioDeudor,
            NumeroCredito = nroCredito,
            NumeroCuenta = nroCuenta,
            CodigoSucursal = codigoSucursalDeudor,
            Observaciones = observaciones,
            CodigoConceptoPrecancela = codigoConceptoPrecancela,
            NumeroCuotasPaga = nroCuotasPaga,
            CodigoMaquina = idDispositivo,
            Plataforma = plataforma
        });
    }

    public clsRespuestasJSON<decimal> ObtenerValorAPagarCuotas(long numeroCredito, int nroCuotas, int codigoMoneda)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerValorPagarCuotas(numeroCredito, nroCuotas, codigoMoneda);
    }

    public clsRespuestasJSON<List<ConceptoPrecancela>> ObtenerConceptosPrecancela()
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerConceptosPrecancela();
    }

    public clsRespuestasJSON<List<SubconceptoPrecancela>> ObtenerSubConceptosPrecancela(int codigoConcepto)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerSubConceptosPrecancela(codigoConcepto);
    }

    public clsRespuestasJSON<List<CreditoVigente>> ObtenerCreditosVigentes(int codigoMoneda)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerCreditosVigentes(codigoMoneda);
    }

    public clsRespuestasJSON<DatosCreditoPC> ObtenerInfoCredito(long numeroCredito, int codigoMoneda)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerDatosCredito(numeroCredito, codigoMoneda);
    }

    public clsRespuestasJSON<string> ObtenerTerminosPrecancelacion(long numeroCredito)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerTermsCondPrecancela(numeroCredito);
    }

    public clsRespuestasJSON<string> ObtenerTerminosAnticipoCuotas(long numeroCredito, decimal valorAnticipo)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerTermsCondAnticipoCuotas(numeroCredito, valorAnticipo);
    }

    public clsRespuestasJSON<string> EnviarCorreoTest(long codigoSocio, string base64Pdf)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        string mensajeError = string.Empty;
        recursos.EnviarCorreoTerminosCond(codigoSocio, base64Pdf, out mensajeError);

        return new clsRespuestasJSON<string>
        {
            sRespuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = mensajeError },
            sPayload = "OK"
        };
    }

    private Sesion GetSession()
    {
        var recursosJWT = new RecursosJWT();
        return recursosJWT.ObtenerDatosJWT();
    }

    public clsRespuestasJSON<List<OficialesSmart>> ListarOficialesCredito()
    {
        RecursosSmart recursos = new RecursosSmart();
        return recursos.ListarOficialesCredito();
    }

    public clsRespuestasJSON<List<OficialesSmart>> ListarOficialesTarjetasCredito()
    {
        RecursosSmart recursos = new RecursosSmart();
        return recursos.ListarOficialesTarjetaCredito();
    }

    public clsRespuestasJSON<ValoresCredito> ObtenerValoresCredito(long numeroCredito)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ValoresCredito(numeroCredito);
    }

    public clsRespuestasJSON<TerminosCredito> ObtenerTerminosPrecancelacionPopUp(long numeroCredito)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerTermsCondPrecancelaPopUp(numeroCredito);
    }

    public clsRespuestasJSON<TerminosCredito> ObtenerTerminosAnticipoCuotasPopUp(long numeroCredito, decimal valorAnticipo)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.ObtenerTermsCondAnticipoCuotasPopUP(numeroCredito, valorAnticipo);
    }

    public clsRespuestasJSON<string> ObtenerTokenPV()
    {
        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ObtenerTokenPV();
    }

    public clsRespuestasJSON<string> ActualizaRegistroCivil(string codigoDactilar)
    {
        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ActualizaRegistroCivil(codigoDactilar);
    }

    public clsRespuestasJSON<string> ValidacionCreditoSmart()
    {
        var recursos = new RecursosCreditoSmart(GetSession());
        return recursos.ValidacionCreditoSmart();
    }

    public clsRespuestasJSON VerificarSocioValidacionVida()
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON { CodigoError = "0", DescripcionError = "Realiza verificacion socio" };
        Sesion sesion = GetSession();
        var recursos = new RecursosCreditoSmart(sesion);
        if (recursos.sociosSinValidacionVida(sesion.CodigoSocio, "1", "61"))
        {
            respuesta = new clsRespuestasJSON { CodigoError = "1", DescripcionError = "Verificacion socio" };
        }
        return respuesta;
    }

    public clsRespuestasJSON<bool> VerificacionPagoAnticipoCuotasCreditoMes(long nroCredito)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.VerificacionPagoAnticipoCuotasCreditoMes(nroCredito);
    }

    public clsRespuestasJSON<bool> VerificacionAccesoAnticipoCredito(string codigoSocio)
    {
        var recursos = new RecursosPagosCreditos(GetSession());
        return recursos.VerificacionAccesoAnticipoCredito(codigoSocio);
    }


}