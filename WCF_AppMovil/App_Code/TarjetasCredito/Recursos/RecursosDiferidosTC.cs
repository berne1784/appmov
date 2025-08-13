using CapaDatosTarjetasDeCredito;
using CapaDatosTarjetasDeCredito.Modelos;
using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de RecursosDiferidosTC
/// </summary>
public class RecursosDiferidosTC : RecursosBaseService
{
    RecursosCaptec recursosCaptec = new RecursosCaptec();
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    private static string Forma = "RECURSOS DIFERIDOS-TC";

    public RecursosDiferidosTC()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public clsRespuestasJSON<clsTarjetaActivaAvanceDiferido> ConsultaTarjetasActivasDif(string sURL, string sUsuario, string sPassword, string cedula, string codigoSocio)
    {
        string Respuestas = "";
        string sEtiqueta;

        clsRespuestasJSON<clsTarjetaActivaAvanceDiferido> resp = new clsRespuestasJSON<clsTarjetaActivaAvanceDiferido>()
        {
            sRespuesta = new clsRespuestasJSON()
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = "Información correcta"
            },
            sPayload = null
        };

        clsTarjetaActivaAvanceDiferido payload;

        try
        {
            int iposY = 0;
            int iposX = 0;

            // ***Consulta Tarjetas Activas
            (new clsWSCaptec())._ConsumirWebServices(sURL + "servicio_diferir_consumos.php?wsdl", sUsuario, sPassword, "ConsultaTarjetasActivas", "cedula", cedula,
                                            out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);

                if (words.Length > 1)
                {
                    payload = new clsTarjetaActivaAvanceDiferido()
                    {
                        idTarjeta = words[0],
                        numTarjetaEnmascarada = words[1],
                        estado = words[2],
                        mensajeWS = ""
                    };

                    if (!payload.estado.ToUpper().Equals("NORMAL"))
                    {
                        resp.sRespuesta.CodigoError = "1";
                        resp.sRespuesta.DescripcionError = "El estado de su tarjeta es " + payload.estado;
                    }

                    resp.sPayload = payload;
                    return resp;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = Forma,
                        Mensaje = "EMPTY: CONSULTA TARJETA ACTIVA, DIFERIDOS",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });

                    resp.sRespuesta.CodigoError = "1";
                    resp.sRespuesta.TipoError = "DIFERIDOS_TC";
                    resp.sRespuesta.DescripcionError = words[0];

                    return resp;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = Forma,
                    Mensaje = "ERROR_WS: CONSULTA TARJETA ACTIVA, DIFERIDOS  |--RESP.JSON : " + Respuestas + "--|",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                resp.sRespuesta.CodigoError = "2";
                resp.sRespuesta.DescripcionError = sMensajeError;
                resp.sRespuesta.TipoError = "ESTADO_TC DIFERIDOS";

                return resp;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = Forma,
                Mensaje = "EXCEPTION: CONSULTA TARJETA ACTIVA, DIFERIDOS |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            resp.sRespuesta.CodigoError = "3";
            resp.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al verificar el estado de la tarjeta";
            resp.sRespuesta.TipoError = "ESTADO_TC DIFERIDOS";

            return resp;
        }
    }

    public clsRespuestasJSON<List<MovimientosCicloDiferir>> ConsultaMovimientosDiferir(string codigoSocio, string cedula)
    {
        clsRespuestasJSON<List<MovimientosCicloDiferir>> resp = new clsRespuestasJSON<List<MovimientosCicloDiferir>>()
        {
            sRespuesta = new clsRespuestasJSON()
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = "Información obtenida con éxito."
            },
            sPayload = null,
        };

        //---Verifica que no tenga valor minimo a cancelar
        clsRespuestasJSON<clsRespValoresDiferir> difTotales = this.ConsultaTotalDiferidosTC(codigoSocio, cedula);

        if (!difTotales.sRespuesta.CodigoError.Equals("0"))
        {
            resp.sRespuesta.CodigoError = "1";
            resp.sRespuesta.TipoError = difTotales.sRespuesta.TipoError;
            resp.sRespuesta.DescripcionError = difTotales.sRespuesta.DescripcionError;
            return resp;
        }

        List<MovimientosCicloDiferir> listMovimientos = new List<MovimientosCicloDiferir>();

        try
        {
            var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
            if (credenciales == null)
            {
                resp.sRespuesta.CodigoError = "1";
                resp.sRespuesta.TipoError = "ERROR CREDENCIALES CAPTEC";
                resp.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar la información de la tarjeta";
                return resp;
            }

            //---Se verifica el estado de la tarjeta
            var estadoTC = this.ConsultaTarjetasActivasDif(credenciales.URL, credenciales.Usuario, credenciales.Clave, cedula, codigoSocio);
            if (estadoTC.sRespuesta.CodigoError != "0")
            {
                resp.sRespuesta.CodigoError = estadoTC.sRespuesta.CodigoError;
                resp.sRespuesta.DescripcionError = estadoTC.sRespuesta.DescripcionError;
                resp.sRespuesta.TipoError = estadoTC.sRespuesta.TipoError;
                return resp;
            }


            //--Datos para consumir WS Movimientos Ciclo
            string sRespuestas, sMensajeError, sEtiqueta;
            string sSoapAccion = "ConsultaMovimientosCiclo";
            string sTipoElemento = "tarjeta";
            string sDatos = estadoTC.sPayload.idTarjeta;

            log.Info(clsConsumeWSCaptec.LogRequest(codigoSocio, sSoapAccion, sTipoElemento, sDatos, ""));

            (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_diferir_consumos.php?wsdl", credenciales.Usuario, credenciales.Clave, sSoapAccion, sTipoElemento, sDatos, out sRespuestas, out sMensajeError, out sEtiqueta);

            log.Info(clsConsumeWSCaptec.LogResponse(codigoSocio, sSoapAccion, sTipoElemento, sRespuestas, sMensajeError));
            if (sMensajeError.Length == 0)
            {
                sRespuestas = sRespuestas.Replace("]]", "/");

                int iposY = 0;
                int iposX = 0;

                iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuestas.IndexOf("</return>");

                sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = sRespuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    for (int i = 0; i < words.Length; i++)
                    {
                        string[] wordsChars = words[i].Split(sChars);

                        MovimientosCicloDiferir movement = new MovimientosCicloDiferir()
                        {
                            Fecha = Convert.ToDateTime(wordsChars[0]).ToString("dd/MM/yyyy"),
                            Comercio = this.DecodeHtmlString(wordsChars[1].ToString()),
                            ValorTotal = wordsChars[2].ToString(),
                            ValorNoPagado = wordsChars[3].ToString(),
                            Lote = wordsChars[4].ToString(),
                            Secuencia = wordsChars[5].ToString(),
                            CodigoTipoTrx = wordsChars[6].ToString()
                        };

                        listMovimientos.Add(movement);
                    }

                    var listaOrdenada = BubbleSort(listMovimientos, false);

                    resp.sPayload = listaOrdenada;
                }
                else
                {
                    resp.sRespuesta.CodigoError = "1";
                    resp.sRespuesta.TipoError = "NO_DATA";

                    if (words[0].Trim() != null)
                    {
                        if (words[0].Trim() == "SIN MOVIMIENTOS A DIFERIR")
                        {
                            resp.sRespuesta.DescripcionError = "No existe consumos para el mes actual.";
                        }
                        else
                        {
                            resp.sRespuesta.TipoError = "NO_DATA: WS";
                            resp.sRespuesta.DescripcionError = words[0].Trim();
                        }
                    }
                    else
                    {
                        resp.sRespuesta.TipoError = "NO_DATA: ERROR WS";
                        resp.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener los consumos del mes.";
                    }

                    return resp;
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "ERROR WS_CAPTEC: ERROR AL CONSULTAR MOVIMIENTOS CICLO",
                    Mensaje = "ERROR AL OBTENER LOS MOVIMIENTOS CICLO A DIFERIR",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                resp.sRespuesta.CodigoError = "1";
                resp.sRespuesta.DescripcionError = "WS: Ha ocurrido un error al momento de consultar los consumos a diferir.";
                resp.sRespuesta.TipoError = "ERROR WS_CAPTEC";
                return resp;
            }
        }
        catch (Exception ex)
        {

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_CAPTEC: CONSULTA MOVIMIENTOS CICLO",
                Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR LOS MOVIMIENTOS CICLO A DIFERIR",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            resp.sRespuesta.CodigoError = "3";
            resp.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al momento de consultar los consumos a diferir.";
            resp.sRespuesta.TipoError = "EXCEPTION_CONSULTA_MOVIMIENTOS_CICLO";
            return resp;

        }

        return resp;
    }

    //--Metodo que permite actualizar movimiento luego de realizar el diferido y no se vuelva a visualizar al Socio
    public clsRespuestasJSON ActualizaMovimientoCiclo(string codigoSocio, string idTarjeta, List<MovimientosCicloDiferir> lista)
    {
        clsRespuestasJSON resp = new clsRespuestasJSON()
        {
            CodigoError = "0",
            TipoError = "OK",
            DescripcionError = "Sin errores",
        };

        try
        {
            var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
            if (credenciales == null)
            {
                resp.CodigoError = "1";
                resp.TipoError = "ERROR CREDENCIALES CAPTEC";
                resp.DescripcionError = "Ha ocurrido un error al consultar la información de la tarjeta";
                return resp;
            }

            //--Datos para consumir WS Actualiza Movimiento
            string sRespuestas, sMensajeError, sEtiqueta;
            string sSoapAccion = "ActualizaMovimiento";
            string sTipoElemento = "movimiento";
            string sDatos = "";

            //--Se verifica que exista listado de movimientos
            if (lista == null)
            {
                resp.CodigoError = "1";
                resp.TipoError = "NULL";
                resp.DescripcionError = "Listado de movimientos ciclo a actualizar nulo.";
                return resp;
            }
            else if (lista.Count == 0)
            {
                resp.CodigoError = "1";
                resp.TipoError = "EMPTY";
                resp.DescripcionError = "No existe registros en el listado de movimientos ciclo a actualizar.";
                return resp;
            }

            int actualizar = 0;
            int actualizados = 0;
            int noActualizados = 0;

            foreach (MovimientosCicloDiferir mov in lista)
            {
                if (mov.isSelected)
                {
                    actualizar++;
                }
            }

            foreach (MovimientosCicloDiferir mov in lista)
            {
                if (mov.isSelected)
                {
                    sDatos = String.Format("{0}|{1}|{2}", idTarjeta, mov.Lote, mov.Secuencia);
                    log.Info(clsConsumeWSCaptec.LogRequest(codigoSocio, sSoapAccion, sTipoElemento, sDatos, ""));

                    (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_diferir_consumos.php?wsdl", credenciales.Usuario, credenciales.Clave, sSoapAccion, sTipoElemento, sDatos, out sRespuestas, out sMensajeError, out sEtiqueta);

                    log.Info(clsConsumeWSCaptec.LogResponse(codigoSocio, sSoapAccion, sTipoElemento, sRespuestas, sMensajeError));
                    if (sMensajeError.Length == 0)
                    {
                        int iposY = 0;
                        int iposX = 0;

                        iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                        iposY = sRespuestas.IndexOf("</return>");

                        sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);
                        //log.Info("MENSAJE RESPUESTA ACTUALIZA MOVIMIENTO: " + sRespuestas + "\n");

                        if (sRespuestas.Equals("ACTUALIZADO"))
                        {
                            mov.ActualizoMovimiento = true;
                            mov.MensajeActualizaMovimiento = sRespuestas;
                            actualizados += 1;
                        }
                        else
                        {
                            mov.ActualizoMovimiento = true;
                            mov.MensajeActualizaMovimiento = sRespuestas;
                            noActualizados += 1;
                        }
                    }
                    else
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio,
                            Forma = "ERROR WS_CAPTEC: ERROR AL ACTUALIZAR MOVIMIENTO CICLO",
                            Mensaje = "ERROR AL OBTENER AL ACTUALIZAR MOVIMIENTO CICLO",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        resp.CodigoError = "1";
                        resp.DescripcionError = "WS: Ha ocurrido un error al momento de actualizar el movimiento.";
                        resp.TipoError = "ERROR WS_CAPTEC";
                        return resp;
                    }
                }
            }

            //--Verifica los actualizados
            if (actualizar == actualizados)
            {
                resp.DescripcionError = String.Format("Todos los movimientos fueron actualizados. TOTAL {0}, ACTUALIZADOS {1}.", actualizar, actualizados);
                resp.TipoError = "OK";
                return resp;
            }
            else
            {
                resp.CodigoError = "1";
                resp.DescripcionError = String.Format("Total movimientos actualizar {0}, procesados {1}, no procesados {2}.", actualizar, actualizados, noActualizados);
                resp.TipoError = "ERROR";
                return resp;
            }
        }
        catch (Exception ex)
        {

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_CAPTEC: ACTUALIZA MOVIMIENTO CICLO",
                Mensaje = "HA OCURRIDO UN ERROR AL ACTUALIZAR MOVIMIENTO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            resp.CodigoError = "3";
            resp.DescripcionError = "Exception: Ha ocurrido un error al momento de actualizar movimiento ciclo.";
            resp.TipoError = "EXCEPTION_ACTUALIZA_MOVIMIENTOS_CICLO";
            return resp;

        }
    }

    //--Metodo Ordanimiento de burbuja. Permite ordernar de manera ascendente o descendente los movimientos ciclo
    public static List<MovimientosCicloDiferir> BubbleSort(List<MovimientosCicloDiferir> movements, bool ascending)
    {
        // Crear una copia de la lista original para no modificarla
        var sortedMovimientos = new List<MovimientosCicloDiferir>(movements);

        int n = sortedMovimientos.Count;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                DateTime fecha1 = DateTime.Parse(sortedMovimientos[j].Fecha);
                DateTime fecha2 = DateTime.Parse(sortedMovimientos[j + 1].Fecha);

                if (ascending)
                {
                    if (fecha1 > fecha2)
                    {
                        // Intercambiar movimientos[j] y movimientos[j + 1]
                        var temp = sortedMovimientos[j];
                        sortedMovimientos[j] = sortedMovimientos[j + 1];
                        sortedMovimientos[j + 1] = temp;
                    }
                }
                else
                {
                    if (fecha1 < fecha2)
                    {
                        // Intercambiar movimientos[j] y movimientos[j + 1]
                        var temp = sortedMovimientos[j];
                        sortedMovimientos[j] = sortedMovimientos[j + 1];
                        sortedMovimientos[j + 1] = temp;
                    }
                }
            }
        }

        return sortedMovimientos;
    }

    //--Para decodificar caracteres HTML
    public string DecodeHtmlString(string input)
    {
        return HttpUtility.HtmlDecode(input);
    }

    public clsRespuestasJSON<List<PlazoDiferido>> ObtienePlazosDiferidosPorMonto(string monto, string modulo)
    {
        clsRespuestasJSON<List<PlazoDiferido>> respPlazos = new clsRespuestasJSON<List<PlazoDiferido>>()
        {

            sPayload = null,
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Se obtiene información sin errores" }
        };

        monto = monto.Replace(".", ",");
        double numero = 0;
        double minimoDiferir = 50;
        List<PlazoDiferido> listPlazos = new List<PlazoDiferido>();

        try
        {
            double montoAux = double.TryParse(monto, out numero) ? (double)numero : 0.0;
            log.Info(String.Format("MONTO_STRING: {0}, MONTO: {1} \n", monto, montoAux));

            //Avance al Corriente
            if (modulo.Equals("AT"))
            {
                if (montoAux < minimoDiferir)
                {
                    listPlazos.Add(new PlazoDiferido() { id = "1", descripcion = "1" });
                    respPlazos.sRespuesta.CodigoError = "0";
                    respPlazos.sRespuesta.TipoError = "AVANCE CORRIENTE";
                    respPlazos.sRespuesta.DescripcionError = "Aplica avance al corriente.";
                    respPlazos.sPayload = listPlazos;
                    return respPlazos;
                }
            }

            //Se valida el monto a Diferir
            if (modulo.Equals("DT"))
            {
                if (montoAux < minimoDiferir)
                {
                    respPlazos.sRespuesta.CodigoError = "1";
                    respPlazos.sRespuesta.TipoError = "ERROR";
                    respPlazos.sRespuesta.DescripcionError = "El monto mínimo a diferir es de $"+ minimoDiferir.ToString("##,##0.00");
                    return respPlazos;
                }
            }

            var datosConexionBD = DatosConexionBD;
            clsProcedimientosServiciosTC procServices = new clsProcedimientosServiciosTC(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsPlazosMonto = procServices.ObtenerPlazosPorMonto(out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "ERROR: PLAZOS MONTO DIFERIR",
                    Mensaje = "HA OCURRIDO UN ERROR AL OBTENER PLAZOS DIFERIDOS X MONTO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                respPlazos.sRespuesta.CodigoError = "1";
                respPlazos.sRespuesta.DescripcionError = "sError: Ha ocurrido un error al momento de obtener los plazos a diferir.";
                respPlazos.sRespuesta.TipoError = "PLAZOS_DIF";
                return respPlazos;
            }

            string plazos = "";
            
            if (montoAux == 0)
            {
                respPlazos.sRespuesta.CodigoError = "1";
                respPlazos.sRespuesta.TipoError = "ERROR";
                respPlazos.sRespuesta.DescripcionError = "El monto tiene que ser diferente a 0.";
                return respPlazos;
            }

            for (int i = 0; dsPlazosMonto.Tables[0].Rows.Count > 0; i++)
            {
                double minimo = double.TryParse(dsPlazosMonto.Tables[0].Rows[i]["MONTO_MINIMO"].ToString(), out numero) ? (double)numero : 0.0;
                double maximo = double.TryParse(dsPlazosMonto.Tables[0].Rows[i]["MONTO_MAXIMO"].ToString(), out numero) ? (double)numero : 0.0;

                //log.Info(String.Format("MONTO_MIMIMO: {0}, MONTO_MAXIMO: {1} \n", minimo, maximo));

                if (montoAux >= minimo && montoAux <= maximo)
                {
                    plazos = dsPlazosMonto.Tables[0].Rows[i]["PLAZO"].ToString();
                    break;
                }
                else if (montoAux < minimo)
                {
                    plazos = "1";
                    break;
                }
            }

            if (plazos.Equals("1"))
            {
                listPlazos.Add(new PlazoDiferido() { id = "1", descripcion = "1" });
                respPlazos.sRespuesta.CodigoError = "10";
                respPlazos.sRespuesta.TipoError = "CORRIENTE";
                respPlazos.sRespuesta.DescripcionError = "El monto no aplica para diferido.";
            }
            else
            {
                char[] delimiterChars = { ',' };
                string[] words = plazos.Split(delimiterChars);

                foreach (string word in words)
                {
                    listPlazos.Add(new PlazoDiferido() { id = word, descripcion = word });
                }
            }

            respPlazos.sPayload = listPlazos;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION: PLAZOS MONTO DIFERIR",
                Mensaje = "HA OCURRIDO UN ERROR AL OBTENER PLAZOS DIFERIDOS X MONTO",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respPlazos.sRespuesta.CodigoError = "3";
            respPlazos.sRespuesta.DescripcionError = "Exception: Ha ocurrido un error al momento de obtener los plazos a diferir.";
            respPlazos.sRespuesta.TipoError = "PLAZOS_DIF";
        }

        return respPlazos;
    }


    public clsRespuestasJSON<clsRespValoresDiferir> ConsultaTotalDiferidosTC(string codigoSocio, string cedula)
    {
        string Respuestas = "";
        clsRespuestasJSON<clsRespValoresDiferir> respt = new clsRespuestasJSON<clsRespValoresDiferir>
        {
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "ERROR",
                DescripcionError = "",
                TipoError = ""
            },
        };

        clsRespValoresDiferir valoresDiferir = null;

        var credenciales = recursosCaptec.ObtenerCredencialesCaptec();
        if (credenciales == null)
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al consultar la información de CAPTEC.";
            return respt;
        }

        var tcActivaCaptec = recursosCaptec.ConsultaTarjetasActivasServiceAvances(credenciales.URL, credenciales.Usuario, credenciales.Clave, cedula, codigoSocio);
        if (tcActivaCaptec == null || tcActivaCaptec.mensajeWS.Trim() == "INGRESE DATOS VALIDOS")
        {
            respt.sRespuesta.CodigoError = "1";
            respt.sRespuesta.DescripcionError = "No se pudo obtener el estado de la Tarjeta de Crédito";
            respt.sRespuesta.TipoError = "WS_CAPTEC";
            return respt;
        }

        try
        {
            string sEtiqueta;
            (new clsWSCaptec())._ConsumirWebServices(credenciales.URL + "servicio_diferir_consumos.php?wsdl", credenciales.Usuario, credenciales.Clave, "ConsultaConsumosDiferir", "tarjeta", tcActivaCaptec.idTarjeta,
                                                 out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);
                log.Info("|CODIGO_SOCIO: " + codigoSocio + " RESPUESTA_DIFERIDOS: " + Respuestas + "\n");
                if (words.Length != 1)
                {
                    valoresDiferir = new clsRespValoresDiferir();
                    valoresDiferir.idTarjeta = words[0];
                    valoresDiferir.valorMinimo = words[1].Replace(",", "");
                    valoresDiferir.valorTotal = words[2].Replace(",", "");

                    //--Se valida que no puede realizar diferidos si el valor minimo y total es 0. VALOR CONSUMO TOTAL
                    if (valoresDiferir.valorMinimo.Equals("0") && valoresDiferir.valorTotal.Equals("0"))
                    {
                        respt.sRespuesta.CodigoError = "1";
                        respt.sRespuesta.DescripcionError = "No existen consumos en la Tarjeta de Crédito.";
                        respt.sRespuesta.TipoError = "NO_DATA";
                        respt.sPayload = null;
                        return respt;
                    }

                    respt.sRespuesta.CodigoError = "0";
                    respt.sRespuesta.DescripcionError = "OK : Consulta valores a diferir";
                    respt.sRespuesta.TipoError = "DATA OK: CONSULTA DIFERIDOS";
                    respt.sPayload = valoresDiferir;
                    return respt;
                }
                else
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio,
                        Forma = "WS_CAPTEC : CONSULTA DIFERIDOS",
                        Mensaje = "NO ECUENTRA CONSUMOS A DIFERIR",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = words[0]
                    });

                    if (words[0].Trim().Equals("SIN MOVIMIENTOS A DIFERIR"))
                    {
                        respt.sRespuesta.CodigoError = "1";
                        respt.sRespuesta.DescripcionError = "No existen consumos en la Tarjeta de Crédito.";
                        respt.sRespuesta.TipoError = "NO_DATA";
                        respt.sPayload = valoresDiferir;
                        return respt;
                    }
                    else
                    {
                        respt.sRespuesta.CodigoError = "1";
                        respt.sRespuesta.DescripcionError = words[0];
                        respt.sRespuesta.TipoError = "NO_DATA";
                        respt.sPayload = valoresDiferir;
                        return respt;
                    }
                }
            }
            else
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio,
                    Forma = "WS_CAPTEC : CONSULTA DIFERIDOS",
                    Mensaje = "HA OCURRIDO UN ERROR AL CONSULTAR LOS CONSUMOS A DIFERIR",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sMensajeError
                });

                respt.sRespuesta.CodigoError = "1";
                respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de realizar la consulta de los Consumos a Diferir";
                respt.sRespuesta.TipoError = "CONSULTA DIFERIDOS";
                respt.sPayload = valoresDiferir;
                return respt;
            }
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION WS_CAPTEC: CONSULTA DIFERIDOS",
                Mensaje = "HA OCURRIDO UN ERROR AL MOMENTO DE REALIZAR LA CONSULTA DE LOS CONSUMOS A DIFERIR |--RESP.JSON : " + Respuestas + "--|",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            respt.sRespuesta.CodigoError = "3";
            respt.sRespuesta.DescripcionError = "Ha ocurrido un error al momento de realizar la consulta de los Consumos a Diferir";
            respt.sRespuesta.TipoError = "EXCEPTION : CONSULTA DIFERIDOS";
            return respt;
        }
    }
}