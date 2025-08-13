using CapaDatos;
using CapaDatosDocumentos;
using CapaDatosEquifax360;
using CapaDeDatosBilleteraExterna;
using CapaDeDatosExtremeMediator.Modelos;
using CapaDeDatosFacilito;
using CapaModelo;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.ConstrainedExecution;

/// <summary>
/// Descripción breve de RecursosSmart
/// </summary>
public class RecursosBilleteraExterna : RecursosBaseService
{
    //***************************Conexion************************************    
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

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    public clsBilleteraExternaJSON GeneraCodigoQr(string monto, string codigoTransaccion, string codigoInstitucion, string terminal, string identificacionSocio,
                                                  string identificacionCajera, string nombreCajera, string ciudad, string direccionSucursal, string nombreSucursal,
                                                  string numeroSucursal, string sucursalCooperativa)
    {
        var datosConexionBD = DatosConexionBD;
        string montoSaveDb = monto;

        clsBilleteraExternaJSON response = new clsBilleteraExternaJSON()
        {
            data = new CodigoQr(),
            codigoTransaccion = "",
            mensaje = "",
            errores = new List<ErroresArrayQr>()
        };

        List<ErroresArrayQr> erroresArrayQr = new List<ErroresArrayQr>();
        ErroresArrayQr errroresQr;

        try
        {
            string url = "https://crea.fin.ec/pagoAgil/comercios/";
            string entidad = "EXTERNO";

            //Valido que exista la sucursal
            clsProcedimientosBilleteraExterna proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            Boolean existeSucursal = proc.ExisteSucursal(codigoInstitucion, sucursalCooperativa, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Validar reverso transaccion.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "ERROR SUCURSAL",
                    mensaje = "Ha ocurrido un error al verificar los datos de la sucursal"
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }
            else
            {
                if (!existeSucursal)
                {
                    errroresQr = new ErroresArrayQr()
                    {
                        etiqueta = "DATA SUCURSAL",
                        mensaje = "No existe la sucursal, " + sucursalCooperativa + "."
                    };

                    erroresArrayQr.Add(errroresQr);
                    response.errores = erroresArrayQr;
                    return response;
                }
            }

            //--Se valida que no existe una transaccion vigente
            proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            Boolean existeTransaccionQrVigente = proc.ExisteCodigoTransaccionQr(codigoTransaccion, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Validar reverso transaccion.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });
            }
            else
            {
                if (existeTransaccionQrVigente)
                {
                    errroresQr = new ErroresArrayQr()
                    {
                        etiqueta = "EXISTE QR",
                        mensaje = String.Format("Ya existe una transacción con el identificador {0}, intente con otro número.", codigoTransaccion)
                    };

                    erroresArrayQr.Add(errroresQr);
                    response.errores = erroresArrayQr;
                    return response;
                }
            }

            r2d2 rRuta = new r2d2();

            /* Genera el codigo QR */
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            monto = monto.Replace(".", "");
            monto = monto.Replace(",", "");
            string idQrComercio = codigoInstitucion + "." + sucursalCooperativa;
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(url + "ENTIDAD:" + entidad + "." + idQrComercio + "." + monto + "." + codigoTransaccion, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            //Bitmap qrCodeImage = qrCode.GetGraphic(10); //Se define el tamaño del QR
            //Bitmap qrCodeImage = qrCode.GetGraphic(10, Color.Blue, Color.BlueViolet, true); //Se define el tamaño del QR
            //Bitmap qrCodeImage = qrCode.GetGraphic(10, "#ffffff", "#0077ff", true); //Se define el tamaño del QR

            //Con Icon
            string paht = @"C:\Users\ecarchipulla\Documents\RepositoriosCREA\WSAppCREA\images\CreaLogoPagina.png";
            //string pathIcon = rRuta.pathTemp + @"\images\BilleteraExterna\CreaLogoPagina.png";
            string pathIcon = @"C:\temp\images\CreaLogoPagina.png";

            Bitmap icon = new Bitmap(pathIcon);
            Bitmap qrCodeImage = qrCode.GetGraphic(10, Color.Black, Color.LightGray, icon); //Se define el tamaño del QR


            //Se convierte el Bitmap QR a byte[]
            byte[] bytesQr = null;
            using (MemoryStream stream = new MemoryStream())
            {
                qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                bytesQr = stream.ToArray();
            }

            //El byte[] del QR se convierte a Base64
            string qrBase64 = Convert.ToBase64String(bytesQr);

            //Agrega el QR a la respuesta
            var dataQr = new CodigoQr()
            {
                qr = qrBase64
            };

            //--Data para guardar información que envia el Coral
            DataTransaccionGeneraQr dataTransaccionGeneraQr = new DataTransaccionGeneraQr()
            {
                codigoInstitucion = codigoInstitucion,
                monto = montoSaveDb,
                codigoTransaccion = codigoTransaccion,
                codigoSucursal = sucursalCooperativa,
                terminal = terminal,
                identificacionSocio = identificacionSocio,
                identificacionCajera = identificacionCajera,
                nombreCajera = nombreCajera,
                ciudad = ciudad,
                direccionSucursal = direccionSucursal,
                nombreSucursal = nombreSucursal,
                estado = "PENDIENTE",
                sucursalEntidadExterna = numeroSucursal
            };

            //---Guardo la información para generar el Código QR
            clsProcedimientosBilleteraExterna procBillElect = new clsProcedimientosBilleteraExterna(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean insert = procBillElect.GuardaDataGeneraCodigoQr(dataTransaccionGeneraQr, out sError);
            if (!insert && sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "BE:" + identificacionSocio,
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Guardar información para generar el Codigo QR",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "Procesar Información",
                    mensaje = "Ha ocurrido un error al procesar información, genera código QR."
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }

            //--Si todo es correcto
            response.data = dataQr;
            response.codigoTransaccion = codigoTransaccion;
            response.mensaje = "Código QR generado correctamente";

        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "BE:" + identificacionSocio,
                Forma = "RecursosBilleteraExterna.cs",
                Mensaje = "Exception: Ha ocurrido un error al obtener el codigo QR",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            errroresQr = new ErroresArrayQr()
            {
                etiqueta = "Error QR",
                mensaje = "Ha ocurrido un error al generar el Código QR."
            };

            erroresArrayQr.Add(errroresQr);
            response.errores = erroresArrayQr;

            return response;
        }

        return response;
    }

    public InfoResponseVerifyPaymentQr ValidaPagoCodigoQr(string codigoTransaccion)
    {
        var datosConexionBD = DatosConexionBD;

        InfoResponseVerifyPaymentQr response = new InfoResponseVerifyPaymentQr()
        {
            data = null,
            mensaje = "OK",
            errores = new List<ErroresArrayQr>()
        };

        List<ErroresArrayQr> erroresArrayQr = new List<ErroresArrayQr>();
        ErroresArrayQr errroresQr;

        try
        {
            clsProcedimientosBilleteraExterna proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            DataSet dsInfo = proc.GetDataValidatePaymentQr(codigoTransaccion, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Obtener información del pago por Codigo QR.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "NO_DATA",
                    mensaje = "No se encontraron registros para el código de transacción " + codigoTransaccion + "."
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }

            //--Se verifica el pago
            if (dsInfo.Tables[0].Rows[0]["ESTADO"].ToString().Equals("PAGADO") || dsInfo.Tables[0].Rows[0]["ESTADO"].ToString().Equals("PENDIENTE") || dsInfo.Tables[0].Rows[0]["ESTADO"].ToString().Equals("REVERSADO"))
            {
                InfoDataVerifyPaymentQr data = new InfoDataVerifyPaymentQr()
                {
                    documentoTransaccion = dsInfo.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString(),
                    estado = dsInfo.Tables[0].Rows[0]["ESTADO"].ToString(),
                    uuidTransaccion = dsInfo.Tables[0].Rows[0]["UUID_TRANSACCION"].ToString(),
                    monto = dsInfo.Tables[0].Rows[0]["MONTO"].ToString()
                };

                response.data = data;
            }
            else
            {
                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "Verifica Pago",
                    mensaje = "Estado no definido para validar el PAGO de la transacción " + codigoTransaccion + "."
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
            }

            return response;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "RecursosBilleteraExterna.cs",
                Mensaje = "Exception: Ha ocurrido un error al verificar el pago por Código QR",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            errroresQr = new ErroresArrayQr()
            {
                etiqueta = "Error Pago",
                mensaje = "Ha ocurrido un error al verificar el pago por Código QR."
            };

            erroresArrayQr.Add(errroresQr);
            response.errores = erroresArrayQr;

            return response;
        }
    }

    public InfoResponseReversePaymentQr ReversaPagoCodigoQr(string codigoReverso, string uuidTransaccion, string terminal, string numeroFactura, string identificacionResponsable, string nombreResponsable, string ciudad, string direccionSucursal, string nombreSucursal, string observacion)
    {
        //--Variables Globales
        var datosConexionBD = DatosConexionBD;
        clsProcedimientosBilleteraExterna proc;
        DataSet infoPago;

        InfoResponseReversePaymentQr response = new InfoResponseReversePaymentQr()
        {
            data = null,
            mensaje = "Correcto",
            errores = null
        };

        List<ErroresArrayQr> erroresArrayQr = new List<ErroresArrayQr>();
        ErroresArrayQr errroresQr = null;
        string sDocumentoReverso = "";

        try
        {
            response.mensaje = "Incorrecto";

            //---Se valida que no exista reverso para el UUID_TRANSACCION.
            proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            Boolean existReverse = proc.GetDataValidateReversePaymentQr(uuidTransaccion, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Validar reverso transaccion.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "ERROR UUID",
                    mensaje = "Ha ocurrido un error al verificar el Reverso: " + uuidTransaccion
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }
            else
            {
                if (existReverse)
                {
                    errroresQr = new ErroresArrayQr()
                    {
                        etiqueta = "EXISTE REVERSO",
                        mensaje = "Ya se realizo el reverso de la factura nro " + numeroFactura
                    };

                    erroresArrayQr.Add(errroresQr);
                    response.errores = erroresArrayQr;
                    return response;
                }
            }

            //---Se obtiene los datos del Pago.
            proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            infoPago = proc.GetDataPaymentQr(uuidTransaccion, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Obtener información del pago por Codigo QR.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "ERROR UUID",
                    mensaje = "Ha ocurrido un error al obtener información del pago: " + uuidTransaccion
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }

            //---Obtiene datos de la transferencia
            string codigoMovimiento = infoPago.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString();
            proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            DataSet infoTransaccion = proc.GetDataTransactionQr(codigoMovimiento, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Obtener información de la transferencia.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "ERROR COMPROBANTE PAGO",
                    mensaje = "Ha ocurrido un error al obtener información del comprobante de pago: " + codigoMovimiento
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }

            //---Se obtiene cedulas del Socio Origen y Destino
            string ctaOrigen = infoTransaccion.Tables[0].Rows[0]["NUM_CUENTA_ORI"].ToString();
            string ctaDestino = infoTransaccion.Tables[0].Rows[0]["NUM_CUENTA_D"].ToString();
            proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            DataSet infoCedulas = proc.GetIdsTransactionQr(ctaOrigen, ctaDestino, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "sError: Obtener información de las cedulas origen y destino.",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "ERROR INFO CEDULAS",
                    mensaje = "Socios: Ha ocurrido un error al obtener información del pago: " + codigoMovimiento
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }

            string cedulaOrigen = "";
            string cedulaDestino = "";

            for (int i = 0; i < infoCedulas.Tables[0].Rows.Count; i++)
            {
                if (infoCedulas.Tables[0].Rows[i]["TIPO"].ToString().Equals("O"))
                    cedulaOrigen = infoCedulas.Tables[0].Rows[i]["CEDULA_TRX"].ToString();

                if (infoCedulas.Tables[0].Rows[i]["TIPO"].ToString().Equals("D"))
                    cedulaDestino = infoCedulas.Tables[0].Rows[i]["CEDULA_TRX"].ToString();
            }

            //---Se agrega a la lista los datos del Origen y Destino
            List<DataMovementTransactionQr> movimientos = new List<DataMovementTransactionQr>()
            {
                new DataMovementTransactionQr() { tipo = "O", cedula = cedulaOrigen, codigoMovimiento = infoTransaccion.Tables[0].Rows[0]["CODIGO_MOVIMIENTO_ORI"].ToString() },
                new DataMovementTransactionQr() { tipo = "D", cedula = cedulaDestino, codigoMovimiento = infoTransaccion.Tables[0].Rows[0]["CODIGO_MOVIMIENTO_D"].ToString() }
            };

            //--Creo objeto para guardar el REVERSO del PAGO por Código QR
            DataTransaccionGeneraQr dataTransaccionReverse = new DataTransaccionGeneraQr()
            {
                codigoInstitucion = infoPago.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                monto = infoPago.Tables[0].Rows[0]["MONTO"].ToString().Replace(",", "."),
                codigoTransaccion = infoPago.Tables[0].Rows[0]["CODIGO_TRANSACCION"].ToString(),
                codigoSucursal = infoPago.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString(),
                terminal = terminal,
                identificacionSocio = infoPago.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString(),
                identificacionCajera = identificacionResponsable,
                nombreCajera = nombreResponsable,
                ciudad = ciudad,
                direccionSucursal = direccionSucursal,
                nombreSucursal = nombreSucursal,
                estado = "REVERSADO",
                uuid = uuidTransaccion,
                codigoMovimiento = codigoMovimiento,
                codigoReverso = codigoReverso,
                numeroFactura = numeroFactura,
                observacionReverso = observacion,
                sucursalEntidadExterna = infoPago.Tables[0].Rows[0]["NUMERO_SUCURSAL_ENTIDAD"].ToString()
            };

            //--Se obtiene Datos del Movimiento
            string sCodigoAgenciaTrx = "";
            string sCodigoSucursalTrx = "";
            try
            {
                sError = "";
                clsProcedimientosBilleteraExterna proBE = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
                DataSet dsDatosMov = proBE.CargarDatosSql(String.Format(@"SELECT
                                                                        tn.codigo_usuario,
                                                                        tn.codigo_agencia,
                                                                        tn.codigo_sucursal,
                                                                        tn.movi_total_transa 
                                                                    FROM
                                                                        capta_transacciones_tn tn
                                                                    WHERE
                                                                        tn.codigo_movimiento = {0}", movimientos[0].codigoMovimiento), out sError);
                if (sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "RecursosBilleteraExterna.cs",
                        Mensaje = "sError: Obtener información del movimiento " + movimientos[0].codigoMovimiento + ".",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    errroresQr = new ErroresArrayQr()
                    {
                        etiqueta = "ERROR INFO MOVIMIENTO",
                        mensaje = "Ha ocurrido un error al obtener los datos del Movimiento."
                    };

                    erroresArrayQr.Add(errroresQr);
                    response.errores = erroresArrayQr;
                    return response;
                }

                sCodigoAgenciaTrx = dsDatosMov.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
                sCodigoSucursalTrx = dsDatosMov.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
            }
            catch (Exception ex)
            {
                LogError.LogFile(new ExceptionParams
                {
                    CodigoSocio = "0",
                    Forma = "RecursosBilleteraExterna.cs",
                    Mensaje = "Exception: Ha ocurrido un error al obtener los datos del Movimiento " + movimientos[0].codigoMovimiento + ".",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Ex = ex
                });

                errroresQr = new ErroresArrayQr()
                {
                    etiqueta = "ERROR INFO CEDULAS",
                    mensaje = "Exception: Ha ocurrido un error al obtener los datos del Movimiento."
                };

                erroresArrayQr.Add(errroresQr);
                response.errores = erroresArrayQr;
                return response;
            }

            //---Ejecuto el Reverso
            proc = new clsProcedimientosBilleteraExterna(DatosConexionBD[0], datosConexionBD[1], DatosConexionBD[2]);
            Boolean reverso = proc.GuardarReversosTN("T", "1", "1", "1",
                                                    sCodigoSucursalTrx, //Sucursal trx PROCESOS AUTOMATICOS REVERSO
                                                    sCodigoAgenciaTrx, //Agencia  trx PROCESOS AUTOMATICOS REVERSO
                                                    terminal, "3",
                                                    "1", "3", "129", ctaOrigen,//Origen N/C REVERSO PAGO BILLETERA
                                                    "1", "4", "155", ctaDestino,//Destino N/D REVERSO PAGO BILLETERA
                                                    cedulaOrigen, cedulaDestino,
                                                    infoTransaccion.Tables[0].Rows[0]["NUMERO_TRANSFER"].ToString(), infoTransaccion.Tables[0].Rows[0]["VALOR_TRANSF"].ToString().Replace(",", "."),
                                                    movimientos, //Lista de Movimientos Origen y Destino
                                                    dataTransaccionReverse,
                                                    "1", //Sucursal PROCESOS AUTOMATICOS
                                                    "1", //Agencia PROCESOS AUTOMATICOS
                                                    "3", //Usuario
                                                    observacion, //Observaciones Reverso
                                                    out sPVError, out sError, out sDocumentoReverso
                                                    );

            if (!reverso)
            {
                response.mensaje = "Incorrecto";
                if (sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "RecursosBilleteraExterna.cs",
                        Mensaje = "sError: Al realizar el reverso.",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    errroresQr = new ErroresArrayQr()
                    {
                        etiqueta = "ERROR REVERSO",
                        mensaje = "sError: Ha ocurrido un error al momento de realizar el proceso de reverso. Intente nuevamente"
                    };

                    erroresArrayQr.Add(errroresQr);
                    response.errores = erroresArrayQr;
                    return response;
                }

                if (sPVError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = "0",
                        Forma = "RecursosBilleteraExterna.cs",
                        Mensaje = "sPVError: Al realizar el reverso.",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sPVError
                    });

                    errroresQr = new ErroresArrayQr()
                    {
                        etiqueta = "MENSAJE_BD: ERROR REVERSO",
                        mensaje = "sPVError: Ha ocurrido un error al momento de realizar el proceso de reverso. Intente nuevamente"
                    };

                    erroresArrayQr.Add(errroresQr);
                    response.errores = erroresArrayQr;
                    return response;
                }
            }

            //Si el reverso se realizó correctamente
            Decimal sDecimal = 0;
            decimal monto = Decimal.TryParse(infoPago.Tables[0].Rows[0]["MONTO"].ToString(), out sDecimal) ? sDecimal : 0;

            InfoDataReversePaymentQr data = new InfoDataReversePaymentQr()
            {
                documentoTransaccion = sDocumentoReverso, //Codigo_Transaccion_Reverso
                codigoTransaccion = infoPago.Tables[0].Rows[0]["CODIGO_TRANSACCION"].ToString(),
                monto = monto.ToString("###,##0.00")
            };

            response.data = data;
            response.mensaje = "Correcto";
            return response;
        }
        catch (Exception ex)
        {
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "RecursosBilleteraExterna.cs",
                Mensaje = "Exception: Ha ocurrido un error al reversar el pago por Código QR",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex
            });

            errroresQr = new ErroresArrayQr()
            {
                etiqueta = "Error Reverso",
                mensaje = "Exception: Ha ocurrido un error al realizar el reverso del pago por Código QR."
            };

            erroresArrayQr.Add(errroresQr);
            response.errores = erroresArrayQr;


            return response;
        }
    }

    public static string getUuid()
    {
        Guid myUUId = Guid.NewGuid();
        string convertedUUID = myUUId.ToString();
        return convertedUUID;
    }

}