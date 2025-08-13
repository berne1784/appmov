using CapaDatosEquifax360;
using CapaDatosEquifax360.Models;
using CapaModelo;
using SmartXLS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

/// <summary>
/// Descripción breve de RecursosEquifax360
/// </summary>
public class RecursosEquifax360 : RecursosBaseService
{
    const string NombreForma = "RECURSOS EQUIFAX 360";

    const int ambiente = 1; //0: Desarrollo, 1: Producción

    private static readonly List<string> ListSistema = new List<string> { "SB", "SEPS", "SICOM" }; //Parametro [sistema] para consultar los diferentes métodos de EQUIFAX 360

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public RecursosEquifax360() : base() { }

    public clsRespuestasJSON<ModelEquifax360> EjecutaConsultaEquifax360(long codigoSocio, string cedula, string tipoDocumento, int canal, long codigoUsuario, int esSocio, int codigoProducto, string nombreDispositivo, bool complete)
    {
        //---Variables Globales
        var datosConexionBD = DatosConexionBD;
        ClsProcedimientosEquifax360 eq360;
        List<TramasXMLEquifax> ListTramasXML = new List<TramasXMLEquifax>();
        int contAux;
        int idConsultaEquifax = 0;
        bool nuevaConsultaEq360 = false;
        ModelEquifax360 payloadEquifax = new ModelEquifax360();

        clsRespuestasJSON<ModelEquifax360> respuesta = new clsRespuestasJSON<ModelEquifax360>
        {
            sPayload = new ModelEquifax360 { CodigoEquifax = 0, ScoreEquifax = 0 },
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = "La consulta a Equifax 360 se ha realizado con éxito.!"
            }
        };

        try
        {
            //--Se obtiene la fecha de Corte
            string fechaCorte = this.ObtieneFechaCorte();
            if (fechaCorte == null)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener la fecha de corte";
                return respuesta;
            }

            #region //--Se obtiene información del Socio
            //--Datos generales de la Consulta
            DataCabConsulta dataConsulta = new DataCabConsulta();

            //--Se obtiene Datos del Socio
            if (esSocio.Equals(1))
            {
                Socio socio = new RecursosSocios().ObtenerDatosSocio(codigoSocio.ToString());
                if (socio == null)
                {
                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener información del Socio";
                    return respuesta;
                }

                if (socio.TipoId != null)
                {
                    string sCodigoIdentificacion;
                    if (socio.TipoId.Trim() == "CED")
                    {
                        sCodigoIdentificacion = "C";
                    }
                    else if (socio.TipoId.Trim() == "PAS")
                    {
                        sCodigoIdentificacion = "E";
                    }
                    else
                    {
                        sCodigoIdentificacion = "R";
                    }
                    tipoDocumento = sCodigoIdentificacion;
                }

                //--Si el parametro de cedula viene vacio, siempre y cuando sea socio de la Cooperativa
                cedula = socio.Id;

                dataConsulta.CodigoAgencia = socio.CodigoAgencia;
                dataConsulta.CodigoSucursal = socio.CodigoSucursal;
                dataConsulta.CodigoEmpresa = socio.CodigoEmpresa;
            }
            else
            {
                dataConsulta.CodigoAgencia = 0;
                dataConsulta.CodigoSucursal = 0;
                dataConsulta.CodigoEmpresa = 0;
            }

            dataConsulta.Cedula = cedula;
            dataConsulta.EsSocio = esSocio;
            dataConsulta.CodigoSocio = codigoSocio;
            dataConsulta.CodigoUsuario = codigoUsuario;
            dataConsulta.CodigoCanal = canal;
            dataConsulta.NombreDispositivo = nombreDispositivo;
            dataConsulta.CodigoProducto = codigoProducto;
            dataConsulta.TipoDocumento = tipoDocumento;
            #endregion

            #region//--Verifica la fecha de corte e indica si tiene que volver a consultar a Equifax o leer información de la Base de Datos.
            //--Verifica si existe información de Base de Datos
            string sFechaUltimaConsulta = "";
            bool existeInfoEq360 = false;
            eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsInfoUltimaConsultaEq360 = eq360.InfoUltimaConsultaEquifax360(cedula, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = NombreForma,
                    Mensaje = "ERROR CONSULTA INFORMACION EQ360",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al extraer información de Equifax.";
                return respuesta;
            }

            if (dsInfoUltimaConsultaEq360.Tables[0].Rows.Count > 0)
            {
                sFechaUltimaConsulta = dsInfoUltimaConsultaEq360.Tables[0].Rows[0]["ccon_fechaconsulta"].ToString();
                existeInfoEq360 = true;
            }

            if (existeInfoEq360)
            {
                DateTime fechaActual = DateTime.Now;
                DateTime fechaUltimaConsulta = DateTime.Parse(sFechaUltimaConsulta);

                TimeSpan Diff_dates = fechaActual.Subtract(fechaUltimaConsulta); //Resta dias. Desde la fecha actual a la fecha de ultima consulta a Equifax 360.

                //--Ultimo dia del mes de la fecha ultima consulta a Equifax 360.
                DateTime lastDayMonthFConsulta = new DateTime(fechaUltimaConsulta.Year, fechaUltimaConsulta.Month, 1).AddMonths(1).AddDays(-1);

                //--Ultimo dia del mes actual (mes anterior)
                DateTime lastDayMonthToday = new DateTime(fechaActual.Year, fechaActual.Month, 1).AddMonths(1).AddDays(-1);

                //--Verifico que la fecha de la ultima consulta es menor a la fecha actual
                if (DateTime.Compare(fechaUltimaConsulta, fechaActual) < 0)
                {
                    //--Verifico que la fecha actual es menor o igual al ultimo dia del mes actual
                    if (DateTime.Compare(fechaActual, lastDayMonthToday) < 0 || DateTime.Compare(fechaActual, lastDayMonthToday) == 0)
                    {

                    }
                }

                //Si no trancurrieron 30 días extrae información de BD
                if ((int)Diff_dates.Days <= 30)
                {
                    nuevaConsultaEq360 = false;
                    respuesta.sRespuesta.DescripcionError = "La información de Equifax es OFF LINE.!";

                    payloadEquifax.CodigoEquifax = int.Parse(dsInfoUltimaConsultaEq360.Tables[0].Rows[0]["CCON_CODIGO_EQUIFAX"].ToString());
                    payloadEquifax.ScoreEquifax = int.Parse(dsInfoUltimaConsultaEq360.Tables[0].Rows[0]["SCORE"].ToString());

                    respuesta.sPayload = payloadEquifax;
                    return respuesta;
                }
                else
                {
                    nuevaConsultaEq360 = true;
                }
            }
            else
            {
                nuevaConsultaEq360 = true;
            }
            #endregion

            #region //--Se verifica si la persona ya tiene una consulta actual (APLICA EL MISMO DIA) y solo ejecuta el proceso de lectura del XML y lo vuelve a guardar. Esto aplica solo cuando existe errores al guardar la información               
            eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsInfoConsultaEq360 = eq360.InfoConsultaEquifax360(cedula, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = NombreForma,
                    Mensaje = "ERROR AL VERIFICAR CONSULTA A EQ360",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al verificar la consulta a Equifax.";
                return respuesta;
            }

            if (dsInfoConsultaEq360.Tables[0].Rows.Count > 0)
            {
                complete = false;
                nuevaConsultaEq360 = false;
            }
            #endregion

            #region //--Nueva consulta o reproces las tramas XML
            //--Se obtiene las credenciales de Equifax 360
            string usuario;
            string clave;
            eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsCredenciales = eq360.CredencialesEquifax360(ambiente, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = NombreForma,
                    Mensaje = "ERROR CONSULTA CREDENCIALES EQUIFAX 360",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR CREDENCIALES EQ360";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener la credenciales de Equifax 360.";
                return respuesta;
            }
            else
            {
                usuario = dsCredenciales.Tables[0].Rows[0]["USUARIO"].ToString();
                clave = dsCredenciales.Tables[0].Rows[0]["CONTRASENA"].ToString();
            }

            //--Proceso Completo. Incluye consulta a Equifax 360 y almacena información
            if (complete && nuevaConsultaEq360)
            {
                //--Consume el WS de Equifax 360: ObtenerReporte360
                ClsWSEquifax360 wsEquifax360 = new ClsWSEquifax360();
                string mensajeError;
                string xmlrequest;
                string xmlresponse;

                DataSet dsReporte360 = wsEquifax360.ReporteCompleto360(usuario, clave, tipoDocumento, cedula, out idConsultaEquifax, out mensajeError, out xmlrequest, out xmlresponse);

                if (dsReporte360 == null)
                {
                    if (mensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = mensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        //respuesta.DescripcionError = "Ha ocurrido un error durante la consulta de Equifax";
                        respuesta.sRespuesta.DescripcionError = mensajeError;
                        return respuesta;
                    }
                }

                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerReporte360",
                    XmlRequest = xmlrequest,
                    XmlResponse = xmlresponse
                });

                //--Consume el WS de Equifax 360: ObtenerNivelDetalleOperacionesYEntidades
                string mensajeErrorOE;
                string xmlrequestOE;
                string xmlresponseOE;

                DataSet dsNivelDetalleOpeEntidades = new DataSet();
                contAux = 1;
                foreach (string sistema in ListSistema)
                {
                    DataSet dsOperacionesEntidades = wsEquifax360.ObtenerNivelDetalleOperacionesYEntidades(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, "", fechaCorte, sistema, out mensajeErrorOE, out xmlrequestOE, out xmlresponseOE);

                    if (dsOperacionesEntidades == null)
                    {
                        if (mensajeErrorOE.Length != 0)
                        {
                            LogError.LogFile(new ErrorParams
                            {
                                CodigoSocio = codigoSocio.ToString(),
                                Forma = NombreForma,
                                Mensaje = "ERROR CONSULTA EQUIFAX 360",
                                IdDispositivo = "APP",
                                Plataforma = "APP",
                                Error = mensajeErrorOE
                            });

                            respuesta.sRespuesta.CodigoError = "11"; //Hace referencia al numero de ENDPOINT. Documento Técnico Equifax 360
                            respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                            //respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelDetalleOperacionesYEntidades";
                            respuesta.sRespuesta.DescripcionError = "Error consulta método ObtenerNivelDetalleOperacionesYEntidades ===> " + mensajeErrorOE;
                            return respuesta;
                        }
                    }

                    if (dsOperacionesEntidades.Tables[0].Rows.Count > 0)
                    {
                        if (contAux == 1)
                            dsNivelDetalleOpeEntidades = dsOperacionesEntidades.Copy();
                        else
                        {
                            DataRow newRow = dsNivelDetalleOpeEntidades.Tables[0].NewRow();
                            newRow = dsOperacionesEntidades.Tables[0].Rows[0];
                            //dsNivelDetalleOpeEntidades.Tables[0].ImportRow(newRow);
                            dsNivelDetalleOpeEntidades.Tables[0].Rows.Add(newRow.ItemArray);
                        }

                        ListTramasXML.Add(new TramasXMLEquifax
                        {
                            Metodo = "ObtenerNivelDetalleOperacionesYEntidades",
                            XmlRequest = xmlrequestOE,
                            XmlResponse = xmlresponseOE
                        });
                        contAux++;
                    }
                }

                #region Solo se almacena los XML de metodos
                //--Se obtiene XML de ObtenerNivelDireccionesyTelefonos
                string xmlRequestGen;
                string xmlResponseGen;
                int mesesAtras = 36;//**Ejemplo del documento técnico de Equifax
                int codigoInstitucion = 1002;//**Ejemplo del documento técnico de Equifax

                DataSet dsDirTel = wsEquifax360.ObtenerNivelDireccionesyTelefonos(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelDireccionesyTelefonos";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelDireccionesyTelefonos",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                DataSet dsIndexPymes = wsEquifax360.ObtenerNivelIndexPymes(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelIndexPymes";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelIndexPymes",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                DataSet dsSegSocial = wsEquifax360.ObtenerNivelHistoriaSeguridadSocial(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, mesesAtras, out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelHistoriaSeguridadSocial";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelHistoriaSeguridadSocial",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                DataSet dsTotDeudaHist = wsEquifax360.ObtenerNivelTotalDeudaHistorica(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, mesesAtras, "0", out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelTotalDeudaHistorica";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelTotalDeudaHistorica",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                DataSet dsDistEndeudamiento = wsEquifax360.ObtenerNivelEvolucionHistoricaDistribucionEndeudamiento(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, mesesAtras, out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelEvolucionHistoricaDistribucionEndeudamiento";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelEvolucionHistoricaDistribucionEndeudamiento",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                DataSet dsEstrVencimientos = wsEquifax360.ObtenerNivelHistoricoEstructuraVencimientos(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, mesesAtras, "0", out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelHistoricoEstructuraVencimientos";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelHistoricoEstructuraVencimientos",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                DataSet dsSaldoPorVenInst = wsEquifax360.ObtenerNivelSaldoPorVencerPorInstitucion(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, codigoInstitucion, out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelSaldoPorVencerPorInstitucion";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelSaldoPorVencerPorInstitucion",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                DataSet dsDetVenPorInst = wsEquifax360.ObtenerNivelDetalleVencidoPorInstitucion(usuario, clave, idConsultaEquifax, tipoDocumento, cedula, "0", codigoInstitucion, out sMensajeError, out xmlRequestGen, out xmlResponseGen);
                if (dsDirTel == null)
                {
                    if (sMensajeError.Length != 0)
                    {
                        LogError.LogFile(new ErrorParams
                        {
                            CodigoSocio = codigoSocio.ToString(),
                            Forma = NombreForma,
                            Mensaje = "ERROR CONSULTA EQUIFAX 360",
                            IdDispositivo = "APP",
                            Plataforma = "APP",
                            Error = sMensajeError
                        });

                        respuesta.sRespuesta.CodigoError = "1";
                        respuesta.sRespuesta.TipoError = "ERROR WS EQ360";
                        respuesta.sRespuesta.DescripcionError = "EQUIFAX360. Ha ocurrido un error durante la consulta del método ObtenerNivelDetalleVencidoPorInstitucion";
                        return respuesta;
                    }
                }
                ListTramasXML.Add(new TramasXMLEquifax
                {
                    Metodo = "ObtenerNivelDetalleVencidoPorInstitucion",
                    XmlRequest = xmlRequestGen,
                    XmlResponse = xmlResponseGen
                });

                #endregion

                ResponseEquifax360 response = new ResponseEquifax360
                {
                    CodigoEquifax = idConsultaEquifax,
                    RequestXML = xmlrequest,
                    ResponseXML = xmlresponse,
                    dsReporte360 = dsReporte360,
                    dsNivelDetalleOperacionEntidades = dsNivelDetalleOpeEntidades
                };

                //--Obtengo Secuencias
                eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                long seqCabConsulta = eq360.GetSeqCabConsulta(out sError);
                if (sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = NombreForma,
                        Mensaje = "ERROR OBTENER SECUENCIA DATAMODEL_CAB_CONSULTA",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR OBTENER SECUENCIA";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener la secuencia de DATAMODEL_CAB_CONSULTA";
                    return respuesta;
                }

                //eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                //long seqTramaXML = eq360.GetSeqTramaXML(out sError);
                //if (sError.Length != 0)
                //{
                //    LogError.LogFile(new ErrorParams
                //    {
                //        CodigoSocio = codigoSocio.ToString(),
                //        Forma = NombreForma,
                //        Mensaje = "ERROR OBTENER SECUENCIA DATAMODEL_CAB_CONSULTA_TRAMA_XML",
                //        IdDispositivo = "APP",
                //        Plataforma = "APP",
                //        Error = sError
                //    });

                //    respuesta.sRespuesta.CodigoError = "1";
                //    respuesta.sRespuesta.TipoError = "ERROR OBTENER SECUENCIA";
                //    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener la secuencia de DATAMODEL_CAB_CONSULTA_TRAMA_XML";
                //    return respuesta;
                //}

                //---Guardo la Cabecera de la Consulta Equifax 360
                eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                Boolean insertCab = eq360.GuardarConsultaEquifax360Cab(response, dataConsulta, ListTramasXML, seqCabConsulta, out sError);
                if (!insertCab && sError.Length != 0)
                {
                    LogError.LogFile(new ErrorParams
                    {
                        CodigoSocio = codigoSocio.ToString(),
                        Forma = NombreForma,
                        Mensaje = "ERROR AL OBTENER LA TRAMA XML DE EQUIFAX 360",
                        IdDispositivo = "APP",
                        Plataforma = "APP",
                        Error = sError
                    });

                    respuesta.sRespuesta.CodigoError = "1";
                    respuesta.sRespuesta.TipoError = "ERROR, OBTENER TRAMA XML";
                    respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al obtener la trama XML";
                    return respuesta;
                }

                //---Guardo los detalles de la Consulta Equifax 360
                clsRespuestasJSON jsonGuardaTrama = guardarDetalleXML(codigoSocio, cedula, out idConsultaEquifax);
                if (jsonGuardaTrama.CodigoError != "0")
                {
                    respuesta.sRespuesta.CodigoError = jsonGuardaTrama.CodigoError;
                    respuesta.sRespuesta.TipoError = jsonGuardaTrama.TipoError;
                    respuesta.sRespuesta.DescripcionError = jsonGuardaTrama.DescripcionError;
                    return respuesta;
                }
            }
            //--Reprocesa XML guardado en BD y almacena información
            else
            {
                //---Guardo los detalles de la Consulta Equifax 360
                clsRespuestasJSON jsonGuardaTrama = guardarDetalleXML(codigoSocio, cedula, out idConsultaEquifax);
                if (jsonGuardaTrama.CodigoError != "0")
                {
                    respuesta.sRespuesta.CodigoError = jsonGuardaTrama.CodigoError;
                    respuesta.sRespuesta.TipoError = jsonGuardaTrama.TipoError;
                    respuesta.sRespuesta.DescripcionError = jsonGuardaTrama.DescripcionError;
                    return respuesta;
                }
            }
            #endregion

            //--Se extrae el score del Socio
            eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsDataEq360 = eq360.InfoUltimaConsultaEquifax360(cedula, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = NombreForma,
                    Mensaje = "ERROR CONSULTA INFORMACION EQ360",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al extraer información de Equifax.";
                return respuesta;
            }

            if (dsDataEq360.Tables[0].Rows.Count > 0)
            {
                payloadEquifax.ScoreEquifax = int.Parse(dsDataEq360.Tables[0].Rows[0]["SCORE"].ToString());
            }

            //--Se agrega sPayload
            payloadEquifax.CodigoEquifax = idConsultaEquifax;
            respuesta.sPayload = payloadEquifax;

            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de consultar EQUIFAX 360";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = NombreForma
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "EXCEPCION WS EQ360";
            respuesta.sRespuesta.DescripcionError = sMensajeError;

            return respuesta;
        }
    }

    private void ConsultaEquifax360(out int idConsultaEquifax)
    {
        idConsultaEquifax = 0;


    }

    //--Obtiene la fecha de corte con un mes atrás. Por ejemplo hoy es. 05/10/2023. La fecha de corte es: 30/09/2023
    private string ObtieneFechaCorte()
    {
        string fecha;
        try
        {
            DateTime fechaActual = DateTime.Now;
            DateTime firstDayMonth = new DateTime(fechaActual.Year, fechaActual.Month, 1);
            DateTime lastDayMonth = new DateTime(fechaActual.Year, fechaActual.Month, 1).AddMonths(1).AddDays(-1);
            fecha = lastDayMonth.ToString("yyyy-MM-dd");
            //log.Info("FECHA ACTUAL...:" + fechaActual.ToString("yyyy-MM-dd") + " |FECHA CORTE...:" + fecha + "\n");
            return fecha;
        }
        catch (Exception ex)
        {
            log.Error("EXCEPTION: OBTENER FECHA CORTE...: " + ex.ToString() + "\n");
            fecha = null;
            return fecha;
        }
    }

    private clsRespuestasJSON guardarDetalleXML(long codigoSocio, string numeroIdentificacion, out int idConsultaEquifax)
    {
        clsRespuestasJSON jsonResp = new clsRespuestasJSON { CodigoError = "0", TipoError = "OK", DescripcionError = "Sin errores" };
        var datosConexionBD = DatosConexionBD;
        ClsProcedimientosEquifax360 eq360;
        int codigoError = 0;
        idConsultaEquifax = 0;

        #region Proceso para guardar método: ObtenerReporte360
        //--Obtiene los datos del XML: ObtenerReporte360
        eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        DataSet dsTrama = eq360.GetTramaXMLProcesar(numeroIdentificacion, "ObtenerReporte360", out sError, out codigoError);
        if (sError.Length != 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = NombreForma,
                Mensaje = "ERROR AL OBTENER LA TRAMA XML DE EQUIFAX 360",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            jsonResp.CodigoError = "1";
            jsonResp.TipoError = "ERROR, OBTENER TRAMA XML";
            jsonResp.DescripcionError = "Ha ocurrido un error al obtener la trama XML";
            return jsonResp;
        }

        //Ahora transformo el string en Dataset                    
        DataSet dsReporte360 = new DataSet();
        dsReporte360.ReadXml(new System.Xml.XmlTextReader(new System.IO.StringReader(dsTrama.Tables[0].Rows[0]["RESPONSE"].ToString())));

        long idTramaXML = long.Parse(dsTrama.Tables[0].Rows[0]["ID_TRAMAXML"].ToString());
        idConsultaEquifax = int.Parse(dsTrama.Tables[0].Rows[0]["CODIGO_EQUIFAX"].ToString());

        //--Guarda los datos del XML: ObtenerReporte360
        eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        Boolean insertDet = eq360.GuardaReporte360(dsReporte360, numeroIdentificacion, idTramaXML, out sError);
        if (!insertDet && sError.Length != 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = NombreForma,
                Mensaje = "ERROR GUARDAR CONSULTA EQUIFAX 360",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            jsonResp.CodigoError = "1";
            jsonResp.TipoError = "ERROR GUARDAR CONSULTA EQUIFAX";
            jsonResp.DescripcionError = "Ha ocurrido un error al guardar la consulta de Equifax";
            return jsonResp;
        }
        #endregion

        #region Proceso para guardar método: ObtenerNivelDetalleOperacionesYEntidades
        //--Obtiene los datos del XML: ObtenerNivelDetalleOperacionesYEntidades
        eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        DataSet dsTramaOperEntidades = eq360.GetTramaXMLProcesar(numeroIdentificacion, "ObtenerNivelDetalleOperacionesYEntidades", out sError, out codigoError);
        if (codigoError == 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = NombreForma,
                Mensaje = "NOTFOUND: NO SE ENCONTRO LA TRAMA: ObtenerNivelDetalleOperacionesYEntidades",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            jsonResp.CodigoError = "0";
            jsonResp.TipoError = "EMPTY";
            jsonResp.DescripcionError = "OK";
            return jsonResp;
        }
        else if (sError.Length != 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = NombreForma,
                Mensaje = "ERROR AL OBTENER LA TRAMA XML DE EQUIFAX 360",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            jsonResp.CodigoError = "1";
            jsonResp.TipoError = "ERROR, OBTENER TRAMA XML";
            jsonResp.DescripcionError = "Ha ocurrido un error al obtener la trama XML";
            return jsonResp;
        }

        //--Guarda los datos del XML: ObtenerNivelDetalleOperacionesYEntidades
        eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        Boolean insertDetOE = eq360.GuardaReporteDetOpeEntidades(dsTramaOperEntidades, numeroIdentificacion, out sError);
        if (!insertDet && sError.Length != 0)
        {
            LogError.LogFile(new ErrorParams
            {
                CodigoSocio = codigoSocio.ToString(),
                Forma = NombreForma,
                Mensaje = "ERROR GUARDAR CONSULTA EQUIFAX 360",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Error = sError
            });

            jsonResp.CodigoError = "1";
            jsonResp.TipoError = "ERROR GUARDAR CONSULTA EQUIFAX";
            jsonResp.DescripcionError = "Ha ocurrido un error al guardar la consulta de Equifax";
            return jsonResp;
        }
        #endregion

        return jsonResp;
    }

    public clsRespuestasJSON<ModelEquifax360> ReprocesaTramasXML(long codigoSocio, string cedula)
    {
        int idConsultaEquifax;

        clsRespuestasJSON<ModelEquifax360> respuesta = new clsRespuestasJSON<ModelEquifax360>
        {
            sPayload = new ModelEquifax360 { CodigoEquifax = 0, ScoreEquifax = 0 },
            sRespuesta = new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "OK",
                DescripcionError = "El reproceso de las tramas fue realizado con éxito.!"
            }
        };

        try
        {
            var datosConexionBD = DatosConexionBD;
            ClsProcedimientosEquifax360 eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsInfoUltimaConsultaEq360 = eq360.InfoUltimaConsultaEquifax360(cedula, out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = codigoSocio.ToString(),
                    Forma = NombreForma,
                    Mensaje = "ERROR CONSULTA INFORMACION EQ360",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = "Ha ocurrido un error al extraer información de Equifax.";
                return respuesta;
            }

            //---Reproceso las tramas de Equifax 360
            clsRespuestasJSON jsonGuardaTrama = guardarDetalleXML(codigoSocio, cedula, out idConsultaEquifax);
            if (jsonGuardaTrama.CodigoError != "0")
            {
                respuesta.sRespuesta.CodigoError = jsonGuardaTrama.CodigoError;
                respuesta.sRespuesta.TipoError = jsonGuardaTrama.TipoError;
                respuesta.sRespuesta.DescripcionError = jsonGuardaTrama.DescripcionError;
                return respuesta;
            }

            //--Se agrega sPayload
            ModelEquifax360 model = new ModelEquifax360
            {
                CodigoEquifax = idConsultaEquifax,
                ScoreEquifax = int.Parse(dsInfoUltimaConsultaEq360.Tables[0].Rows[0]["SCORE"].ToString())
            };

            respuesta.sPayload = model;

            return respuesta;
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de reprocesar las tramas de EQUIFAX 360";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio.ToString(),
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = NombreForma
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "EXCEPCION REPROCESO XMLS";
            respuesta.sRespuesta.DescripcionError = sMensajeError;

            return respuesta;
        }
    }

    #region Reprocesa tramas XML de Equifax 360
    public clsRespuestasJSON ReprocesaTramasXMLMasivo()
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON
        {
            CodigoError = "0",
            TipoError = "OK",
            DescripcionError = "Masivo: El reproceso de las tramas fue realizado con éxito.!"
        };

        try
        {
            var datosConexionBD = DatosConexionBD;
            ClsProcedimientosEquifax360 eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsInfoSocios = eq360.InfoSociosReprocesTramasXmlMasivo(out sError);
            if (sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = NombreForma,
                    Mensaje = "ERROR CONSULTA INFORMACION EQ360 SOCIOS",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                respuesta.CodigoError = "1";
                respuesta.TipoError = "ERROR";
                respuesta.DescripcionError = "Ha ocurrido un error al extraer información de Equifax.";
                return respuesta;
            }

            if (dsInfoSocios.Tables[0].Rows.Count == 0)
            {
                respuesta.CodigoError = "1";
                respuesta.TipoError = "NO DATA";
                respuesta.DescripcionError = "No se encontro información para reprocesar.";
                return respuesta;
            }

            return this.ProcesaLotesReprocesaTramasEq360(dsInfoSocios);
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de reprocesar las tramas de EQUIFAX 360";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = NombreForma
            });

            respuesta.CodigoError = "3";
            respuesta.TipoError = "EXCEPCION REPROCESO XMLS";
            respuesta.DescripcionError = sMensajeError;

            return respuesta;
        }
    }

    public clsRespuestasJSON ProcesaLotesReprocesaTramasEq360(DataSet dsSocios)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Proceso en ejecución.!" };
        log.Info("TOTAL SOCIOS REPROCESAR TRAMAS XML EQ360 " + dsSocios.Tables[0].Rows.Count + " \n");
        var a = dsSocios.Tables[0].Rows.Count;
        bool condicion = true;
        int loteIncio = 0;
        int loteFin = 1;

        while (condicion)
        {
            var lote = new List<SocioConsultaMasivoEquifax360>();
            if (loteFin > a)
            {
                loteFin = a;
                condicion = false;
            }
            for (int i = loteIncio; i < loteFin; i++)
            {
                var socio = new SocioConsultaMasivoEquifax360()
                {
                    CodigoSocio = dsSocios.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString(),
                    CedulaSocio = dsSocios.Tables[0].Rows[i]["CEDULA"].ToString(),
                };
                lote.Add(socio);
            }

            loteIncio = loteFin;
            loteFin += 500;
            Thread thread = new Thread(() => ProcesarDatosTramasEq360(lote));
            //Thread.Sleep(10000); //--Se toma alredor de 10 segundos para procesar 1 registro.
            thread.Start();
        }
        return respuesta;
    }

    public clsRespuestasJSON ProcesarDatosTramasEq360(List<SocioConsultaMasivoEquifax360> lote)
    {

        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Se ejecuto proceso masivo para reproceso tramas XML Equifax 360" };
        var datosConexionBD = DatosConexionBD;
        int idConsultaEquifax;

        int cont = 1;
        for (int i = 0; i < lote.Count; i++)
        {
            string codigoSocio = lote[i].CodigoSocio;
            string cedulaSocio = lote[i].CedulaSocio;

            ClsProcedimientosEquifax360 eq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet dsInfoUltimaConsultaEq360 = eq360.InfoUltimaConsultaEquifax360(cedulaSocio, out sError);
            if (sError.Length != 0)
            {
                log.Info("|REGISTRO NRO: " + cont + "|MENSAJE: MASIVO REPROCESA XML EQ360. |SOCIO: " + codigoSocio + "|ERROR: NO ENCUENTRA TRAMA XML \n");
            }
            else
            {
                //---Reproceso las tramas de Equifax 360
                clsRespuestasJSON jsonGuardaTrama = guardarDetalleXML(long.Parse(codigoSocio), cedulaSocio, out idConsultaEquifax);
                if (jsonGuardaTrama.CodigoError == "0")
                {
                    log.Info("|REGISTRO NRO: " + cont + "|ID CONSULTA EQUIFAX: " + idConsultaEquifax + "|MENSAJE: MASIVO REPROCESA XML EQ360. |SOCIO: " + codigoSocio + "|ERROR: SI \n");
                }
                else
                {
                    log.Info("|REGISTRO NRO: " + cont + "|MENSAJE: MASIVO REPROCESA XML EQ360. |SOCIO: " + codigoSocio + "|ERROR: NO \n");
                }
            }
            cont++;
        }// fin for

        return respuesta;
    }
    #endregion

    #region Batch para consultas masivo a Equifax 360
    public clsRespuestasJSON EjecutaConsultasMasivoEquifax360(int codigoProducto, string nombreArchivo, bool existeArchivo, int numeroLoteRep, int sleep, int cantidadLote, int personalizaBatch, string fechaReproceso)
    {
        clsRespuestasJSON resp = new clsRespuestasJSON
        {
            CodigoError = "0",
            TipoError = "OK",
            DescripcionError = "Sin errores"
        };

        var datosConexionBD = DatosConexionBD;

        try
        {
            //--Variables Globales
            ClsProcedimientosEquifax360 clsEq360;
            DataSet ds = new DataSet();

            //--Obtengo el numero de lote
            clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            long numeroLote = clsEq360.GetSeqExecuteBatch(out sError);
            if (sError.Length != 0)
            {
                resp.CodigoError = "1";
                resp.TipoError = "ERROR";
                resp.DescripcionError = sError;
                return resp;
            }

            if (existeArchivo)
            {
                //--Se lee el archivo txt con los datos a procesar
                var datosSocio = new List<SocioConsultaMasivoEquifax360>();
                nombreArchivo += ".txt";
                string ruta = @"C:\ProcesoMasivo\";

                if (!Directory.Exists(ruta))
                {
                    Directory.CreateDirectory(ruta);
                }

                string path = ruta + nombreArchivo;

                //--Verifica si existe el archivo especificado
                if (!File.Exists(path))
                {
                    resp.CodigoError = "1";
                    resp.TipoError = "NOT FILE";
                    resp.DescripcionError = "No se encontró el archivo " + nombreArchivo;
                    return resp;
                }

                //--Leemos el archivo para guardar en BD
                DataTable dt;
                this.ObtenerDatosArchivoMasivoEq360(path, nombreArchivo, out dt, out sError);
                if (sError.Length != 0)
                {
                    resp.CodigoError = "1";
                    resp.TipoError = "LEER ARCHIVO";
                    resp.DescripcionError = sError;
                }
                else if (dt.Rows.Count == 0)
                {
                    resp.CodigoError = "1";
                    resp.TipoError = "NO DATA";
                    resp.DescripcionError = "No se encontraron datos en el archivo " + nombreArchivo;
                }
                else
                {
                    //--Seteo el DataTable al DataSet
                    ds.Tables.Add(dt);
                }
            }
            else
            {
                //--Obtengo los datos del Socio desde Base de Datos
                clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
                ds = clsEq360.TestMasivoPorLotes(numeroLoteRep, fechaReproceso, out sError);
                if (sError.Length != 0)
                {
                    resp.CodigoError = "1";
                    resp.TipoError = "ERROR";
                    resp.DescripcionError = sError;
                    return resp;
                }
            }

            //--Guardo Tabla Ejecución Batch
            clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean saveExecuteBatch = clsEq360.InsertBatchConsultaMasivo(numeroLote, ds, codigoProducto, out sError);
            if (!saveExecuteBatch && sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = NombreForma,
                    Mensaje = "ERROR AL GUARDAR INFORMACION EN EQUIFAX.DATAMODEL_BATCH_CONSULTA_MASIVO",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                resp.CodigoError = "1";
                resp.TipoError = "ERROR";
                resp.DescripcionError = "Ha ocurrido un error al momento de ejecutar el proceso masivo de consulta EQUIFAX 360.";
                return resp;
            }

            //--Guardo los datos del socio
            clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            sError = "";
            Boolean saveSociosConsulta = clsEq360.InsertSociosConsultaMasivo(numeroLote, ds, codigoProducto, out sError);
            if (!saveSociosConsulta && sError.Length != 0)
            {
                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = NombreForma,
                    Mensaje = "ERROR AL GUARDAR INFORMACION EN EQUIFAX.DATAMODEL_BATCH_CONSULTA_MASIVO_AUDITORIA",
                    IdDispositivo = "APP",
                    Plataforma = "APP",
                    Error = sError
                });

                resp.CodigoError = "1";
                resp.TipoError = "ERROR";
                resp.DescripcionError = "Ha ocurrido un error al momento de guardar la información de los socios.";
                return resp;
            }

            //--Proceso los datos del Socio. Consulta Masiva
            List<SocioConsultaMasivoEquifax360> datosSocios = new List<SocioConsultaMasivoEquifax360>();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                datosSocios.Add(new SocioConsultaMasivoEquifax360
                {
                    CodigoSocio = ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString(),
                    CedulaSocio = ds.Tables[0].Rows[i]["IDENTIFICACION"].ToString(),
                });
            }
            return this.GenerarLotesProcesamiento(datosSocios, codigoProducto, numeroLote, sleep, cantidadLote, personalizaBatch);
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception: Ha ocurrido un error al momento de ejecutar el proceso masivo de consulta EQUIFAX 360.";
            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = NombreForma
            });

            resp.CodigoError = "3";
            resp.TipoError = "EX MASIVO EQ360";
            resp.DescripcionError = sMensajeError;

            return resp;
        }
    }

    public clsRespuestasJSON GenerarLotesProcesamiento(List<SocioConsultaMasivoEquifax360> sociosConsultasMasivo, int codigoProducto, long numeroLote, int sleep, int cantidadLote, int personalizaBatch)
    {
        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Proceso en ejecución.!" };


        var a = sociosConsultasMasivo.Count;
        bool condicion = true;
        bool terminaProceso = false;
        int loteIncio = 0;
        int loteFin = 1;

        while (condicion)
        {
            var lote = new List<SocioConsultaMasivoEquifax360>();
            if (loteFin > a)
            {
                loteFin = a;
                condicion = false;
                terminaProceso = true;
            }
            for (int i = loteIncio; i < loteFin; i++)
            {
                lote.Add(sociosConsultasMasivo[i]);
            }

            if (personalizaBatch == 1)
            {
                loteIncio = loteFin;
                //loteFin += 40;
                loteFin += cantidadLote; //--Personalizado
                log.Info("PERSONALIZADO ENVIO A PROCESAR UN LOTE DE " + lote.Count + " REGISTROS \n");
                Thread thread = new Thread(() => ProcesarDatos(lote, codigoProducto, terminaProceso, numeroLote));
                Thread.Sleep(sleep); //--Personalizado.
                thread.Start();
            }
            else
            {
                loteIncio = loteFin;
                //loteFin += 40;
                loteFin += 15; //--Se agrega lote de 15 registros por minuto. Envio a procesar lote, no interrumpe el flujo y no espera respuesta
                log.Info("ENVIO A PROCESAR UN LOTE DE " + lote.Count + " REGISTROS \n");
                Thread thread = new Thread(() => ProcesarDatos(lote, codigoProducto, terminaProceso, numeroLote));
                Thread.Sleep(60000); //--Se toma alredor de 1 minuto para procesar 15 registros.
                                     //Thread.Sleep(10000); //--Se procesa 1 registro cada 10 segundos.
                thread.Start();
            }


        }
        return respuesta;
    }

    public clsRespuestasJSON ProcesarDatos(List<SocioConsultaMasivoEquifax360> lote, int codigoProducto, bool terminaProceso, long numeroLote)
    {

        clsRespuestasJSON respuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Se ejecuto proceso masivo de consultas a Equifax 360" };
        ModelMasivoEquifax360 modeloMasivo;
        int cont = 1;
        for (int i = 0; i < lote.Count; i++)
        {
            long codigoSocio = Convert.ToInt64(lote[i].CodigoSocio);
            string cedulaSocio = lote[i].CedulaSocio;

            clsRespuestasJSON<ModelEquifax360> respConsulta = this.EjecutaConsultaEquifax360(codigoSocio, cedulaSocio, "C", 5, Convert.ToInt64(3), 1, 105, "PROCESO MASIVO LOTE " + numeroLote, true);
            //log.Info("Numero item CONSULTA MASIVA...:" + cont + "\n");
            modeloMasivo = new ModelMasivoEquifax360
            {
                respuestasJSON = respConsulta,
                CodigoSocio = codigoSocio,
                CedulaSocio = cedulaSocio,
                CodigoProducto = codigoProducto
            };
            cont++;
            this.GuardarAuditoriaConsultaMasivo(modeloMasivo, numeroLote);
        }// fin for

        //--Actualiza la ejecucion del Batch. Proceso termina
        if (terminaProceso)
        {
            var datosConexionBD = DatosConexionBD;
            ClsProcedimientosEquifax360 clsEq360;

            //--Se obtiene totales
            int totalCorrectos;
            int totalIncorrectos;
            clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            clsEq360.GetTotalsExecuteBatch(out totalCorrectos, out totalIncorrectos, codigoProducto, numeroLote, out sError);
            if (sError.Length != 0)
            {
                log.Info("ERROR AL OBTENER TOTALES AUDITORIA...:" + sError + "\n");
            }

            clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            Boolean updateExecuteBatch = clsEq360.UpdateBatchConsultaMasivo(totalCorrectos, totalIncorrectos, numeroLote, codigoProducto, out sError);
            if (!updateExecuteBatch && sError.Length != 0)
            {
                log.Info("ERROR UPDATE EQUIFAX.DATAMODEL_BATCH_CONSULTA_MASIVO...:" + sError + "\n");
            }
        }

        return respuesta;
    }

    private Boolean GuardarAuditoriaConsultaMasivo(ModelMasivoEquifax360 modeloMasivo, long numeroLote)
    {
        var datosConexionBD = DatosConexionBD;
        //--Actualizo la auditoria del socio luego de consultar a Equifax
        ClsProcedimientosEquifax360 clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
        Boolean updateConsultaMasivoSocio = clsEq360.UpdateSociosConsultaMasivo(modeloMasivo, false, numeroLote, out sError);
        //log.Info("ERROR UPDATE AUDITORIA SOCIOS...:" + " ACTUALIZO...:" + updateConsultaMasivoSocio + sError + "\n");
        if (!updateConsultaMasivoSocio && sError.Length != 0)
        {
            //--Actualizo la auditoria del socio en caso de existir un error al guardar la consulta de Equifax
            clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            clsEq360.UpdateSociosConsultaMasivo(modeloMasivo, true, numeroLote, out sPVError, sError);
        }
        return true;
    }

    private void ObtenerDatosArchivoMasivoEq360(string sPathFile, string sNombreArchivo, out DataTable dt, out string sMensajeError)
    {
        sMensajeError = "";
        dt = new DataTable("MASIVOEQUIFAX360");

        try
        {
            string sLinea;

            System.IO.StreamReader file = new System.IO.StreamReader(sPathFile);

            dt.Columns.Add("CODIGO_SOCIO");
            dt.Columns.Add("IDENTIFICACION");

            while ((sLinea = file.ReadLine()) != null)
            {
                if (sLinea.Trim().Length != 0)
                {
                    DataRow dw = dt.NewRow();

                    char[] delimiterChars = { '\t' };
                    string[] words = sLinea.Split(delimiterChars);

                    dw["CODIGO_SOCIO"] = words[0];
                    dw["IDENTIFICACION"] = words[1];

                    dt.Rows.Add(dw);
                }
                else
                {
                    sMensajeError = "El archivo " + sNombreArchivo + " no contiene información ";
                }
            }

            file.Close();
        }
        catch (Exception ex)
        {
            sMensajeError = "Ha ocurrido un error al momento de procesar la información del archivo " + sNombreArchivo;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = NombreForma
            });
        }
    }

    private void ObtenerDatosTabColsGen(string sPathFile, out DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        int aux = 1, aux2 = 1;
        string lineaArchivo;
        dt = new DataTable("MASIVOEQUIFAX360");

        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            System.IO.StreamReader fileCab = new System.IO.StreamReader(sPathFile);

            while ((lineaArchivo = fileCab.ReadLine()) != null)
            {
                DataRow dw = dt.NewRow();

                char[] delimiterChars = { '\t' };
                string[] words = lineaArchivo.Split(delimiterChars);

                if (aux == 1)
                {
                    for (int i = 0; i < words.Length; i++)
                    {
                        dt.Columns.Add("C" + aux2);
                        aux2++;
                    }
                }

                aux2 = 1;
                for (int i = 0; i < words.Length; i++)
                {
                    dw["C" + aux2] = words[i];
                    aux2++;
                }
                aux++;

                dt.Rows.Add(dw);
            }

            fileCab.Close();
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

            sEtiqueta = "Exception : INFORMACIÓN ARCHIVOS TXT 2";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    public clsRespuestasJSON<List<AuditoriaMasivoEq360>> getListAuditEq360(int lote)
    {
        clsRespuestasJSON<List<AuditoriaMasivoEq360>> respuesta = new clsRespuestasJSON<List<AuditoriaMasivoEq360>>
        {
            sPayload = null,
            sRespuesta = new clsRespuestasJSON() { CodigoError = "0", TipoError = "OK", DescripcionError = "Sin Errores" }
        };

        var datosConexionBD = DatosConexionBD;

        try
        {
            ClsProcedimientosEquifax360 clsEq360 = new ClsProcedimientosEquifax360(datosConexionBD[0], datosConexionBD[1], datosConexionBD[2]);
            DataSet ds = clsEq360.GetAuditoriaMasivo(lote, out sError);

            if (sError.Length != 0)
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "ERROR";
                respuesta.sRespuesta.DescripcionError = sError;
                return respuesta;
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                List<AuditoriaMasivoEq360> listado = new List<AuditoriaMasivoEq360>();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AuditoriaMasivoEq360 audi = new AuditoriaMasivoEq360()
                    {
                        Id = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_ID"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_ID"].ToString(),
                        IdConsultaEquifax = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_CODIGOCONSULTA"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_CODIGOCONSULTA"].ToString(),
                        CodgoSocio = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_CODIGO_SOCIO"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_CODIGO_SOCIO"].ToString(),
                        Cedula = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_NUMERO_ID_CONSULTA"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_NUMERO_ID_CONSULTA"].ToString(),
                        FechaSistema = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_FECHA_SISTEMA"].ToString()) ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["CMAS_FECHA_SISTEMA"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"),
                        FechaConsulta = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_FECHA_CONSULTA"].ToString()) ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["CMAS_FECHA_CONSULTA"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"),
                        CodigoProducto = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_CODIGO_PRODUCTO"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_CODIGO_PRODUCTO"].ToString(),
                        CodigoError = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_CODIGO_ERROR"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_CODIGO_ERROR"].ToString(),
                        DescripcionError = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_DESCRIPCION_ERROR"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_DESCRIPCION_ERROR"].ToString(),
                        NumeroLote = String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_NUMERO_LOTE"].ToString()) ? "" : ds.Tables[0].Rows[i]["CMAS_NUMERO_LOTE"].ToString()
                    };

                    listado.Add(audi);
                }

                int correctos = 0;
                int incorrectos = 0;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (!String.IsNullOrEmpty(ds.Tables[0].Rows[i]["CMAS_CODIGO_ERROR"].ToString()))
                    {
                        if (int.Parse(ds.Tables[0].Rows[i]["CMAS_CODIGO_ERROR"].ToString()) == 0)
                        {
                            correctos++;
                        }
                    }
                }

                incorrectos = ds.Tables[0].Rows.Count - correctos;

                respuesta.sRespuesta.DescripcionError = String.Format("Total registros: {0}. Total Correctos: {1}. Total incorrectos: {2}.", ds.Tables[0].Rows.Count, correctos, incorrectos);
                respuesta.sPayload = listado;
            }
            else
            {
                respuesta.sRespuesta.CodigoError = "1";
                respuesta.sRespuesta.TipoError = "EMPTY";
                respuesta.sRespuesta.DescripcionError = "No existe datos para el número de lote " + lote;
                return respuesta;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Ha ocurrido un error al momento de obtener información del lote " + lote;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                IdDispositivo = "APP",
                Plataforma = "APP",
                Ex = ex,
                Mensaje = sMensajeError,
                Forma = NombreForma
            });

            respuesta.sRespuesta.CodigoError = "3";
            respuesta.sRespuesta.TipoError = "EXCEPTION";
            respuesta.sRespuesta.DescripcionError = sMensajeError;
            return respuesta;
        }

        return respuesta;

    }

}