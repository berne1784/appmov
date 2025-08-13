using CapaDatos;
using CapaDeDatosBilletera;
using CapaDeDatosCommons;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

/// <summary>
/// Recurso para listar los comercios afiliados.
/// </summary>
public class RecursosComerciosAfiliados: RecursosBaseService
{

    string[] datosConexionBD = new string[3];
    List<string> imagenesComercio =  new List<string>();

    public RecursosComerciosAfiliados()
    {
        /*
         * datosConexionBD[0] --> sUsuario
         * datosConexionBD[1] --> sContrasena
         * datosConexionBD[2] --> sServer
         */
        clsVariablesConexion.VariablesConexion(out datosConexionBD[0], out datosConexionBD[1], out datosConexionBD[2]);
    }
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    /**
     * Listar los comercios y las categorias
     **/
    public CategoriasConComercios GetComerciosAfiliados()
    {
        try
        {
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            Dictionary<string, string> categorias;


            // Obtener las categorias de los Comercios afiliados
            var connectionDB = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            DataSet getCategorys = ps.CargarDatosSql("SELECT * FROM COOPCREA.CAPTA_BILLELECT_CATEGORIA ORDER BY CODIGO_CAT ASC", out sError);
            // Obtener todos los comercios afiliados
            var connectionDB1 = DatosConexionBD;
            var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
            clsBilleteraMovil billetera = new clsBilleteraMovil(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
            DataSet getStores = billetera.ObtenerComerciosAfiliados(out sPVError, out sError);

            // Obtener todas las provincias del ecuador
            var connectionDB2 = DatosConexionBD;
            var ps2 = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            DataSet getProvince = ps2.CargarDatosSql("SELECT * FROM SIFV_PROVINCIA WHERE CODIGO_PAIS = 1", out sError);


            CategoriasConComercios _categoriasConComercios = new CategoriasConComercios();
            List<CategoriaComercios> _newCategory = new List<CategoriaComercios>();

            // Generar objeto clasificado por categoria
            for (int i = 0; i < getCategorys.Tables[0].Rows.Count; i++)
            {
                //  Almacenar dentro el objeto clasificado por provincias
                List<Provincias> provincias = new List<Provincias>();
                for (int x = 0; x < getProvince.Tables[0].Rows.Count; x++)
                {
                    // Almacenar dentro del objeto los comercios
                    List<Comercios> comercios = new List<Comercios>();
                    for (int y = 0; y < getStores.Tables[0].Rows.Count; y++)
                    {
                        if (getCategorys.Tables[0].Rows[i]["CODIGO_CAT"].ToString() == getStores.Tables[0].Rows[y]["ID_CATEGORIA_SERV"].ToString() && getStores.Tables[0].Rows[y]["ID_PROVINCIA_SUCURSAL"].ToString() == getProvince.Tables[0].Rows[x]["CODIGO_PROVINCIA"].ToString())
                        {
                            //DateTime thisDay = DateTime.Today;
                            //DateTime fHasta = (DateTime)Convert.ChangeType(getStores.Tables[0].Rows[y]["FHASTA_PROMOCION"].ToString(), typeof(DateTime));
                            //string imagenLogo = ParseImagenLogo(getStores.Tables[0].Rows[y]["IMAGEN_LOGO"]);
                            comercios.Add(new Comercios()
                            {
                                CBS_NOMBRE = getStores.Tables[0].Rows[y]["CBS_NOMBRE"].ToString(),
                                //BENEFICIOS = fHasta <= thisDay ? getStores.Tables[0].Rows[y]["PROMOCION"].ToString() : "",
                                //BENEFICIOS = getStores.Tables[0].Rows[y]["PROMOCION"].ToString(),
                                CBS_CORREOS = getStores.Tables[0].Rows[y]["CBS_CORREOS"].ToString(),
                                CBS_DIRECCION = getStores.Tables[0].Rows[y]["CBS_DIRECCION"].ToString(),
                                CBS_NUMERO = getStores.Tables[0].Rows[y]["CBS_NUMERO"].ToString(),
                                CBS_TELEFONO = getStores.Tables[0].Rows[y]["CBS_TELEFONO"].ToString(),
                                CLAVE_INSTITUCION = getStores.Tables[0].Rows[y]["CLAVE_INSTITUCION"].ToString(),
                                CODIGO_CAT = getStores.Tables[0].Rows[y]["CODIGO_CAT"].ToString(),
                                CODIGO_INSTITUCION = getStores.Tables[0].Rows[y]["CODIGO_INSTITUCION"].ToString(),
                                DESCRIPCION = getStores.Tables[0].Rows[y]["DESCRIPCION"].ToString(),
                                ID_CATEGORIA_SERV = getStores.Tables[0].Rows[y]["ID_CATEGORIA_SERV"].ToString(),
                                ID_CIUDAD = getStores.Tables[0].Rows[y]["ID_CIUDAD_SUCURSAL"].ToString(),
                                ID_PROVINCIA = getStores.Tables[0].Rows[y]["ID_PROVINCIA_SUCURSAL"].ToString(),
                                //IMAGEN_LOGO = imagenLogo,
                                NOMBRE_ESTABLECIMIENTO = getStores.Tables[0].Rows[y]["NOMBRE_ESTABLECIMIENTO"].ToString(),
                                NOMBRE_INSTITUCION = getStores.Tables[0].Rows[y]["NOMBRE_INSTITUCION"].ToString(),
                                NRO_COMERCIO = getStores.Tables[0].Rows[y]["NRO_COMERCIO"].ToString(),
                                NUMERO_SUCURSAL = getStores.Tables[0].Rows[y]["NUMERO_SUCURSAL"].ToString().Length == 0 ? "" : "Sucursal N0" + getStores.Tables[0].Rows[y]["NUMERO_SUCURSAL"].ToString(),
                                QR_COLOCADO = getStores.Tables[0].Rows[y]["QR_COLOCADO"].ToString(),
                                REDES = getStores.Tables[0].Rows[y]["REDES"].ToString(),
                                TIPO_SUC = getStores.Tables[0].Rows[y]["TIPO_SUC"].ToString(),
                                CBS_LATITUD = getStores.Tables[0].Rows[y]["CBS_LATITUD"].ToString(),
                                CBS_LONGITUD = getStores.Tables[0].Rows[y]["CBS_LONGITUD"].ToString(),
                                DESCRIPCION_CIUDADES = getStores.Tables[0].Rows[y]["DESCRIPCION1"].ToString(),
                                DESC_ACTIVIDAD = getStores.Tables[0].Rows[y]["DESC_ACTIVIDAD"].ToString(),
                                ACT_PRINCIPAL = getStores.Tables[0].Rows[y]["ACT_PRINCIPAL"].ToString(),
                                CBS_CODIGO = getStores.Tables[0].Rows[y]["CBS_CODIGO"].ToString(),
                                URL_FACEBOOK = getStores.Tables[0].Rows[y]["URL_FACEBOOK"].ToString(),
                                URL_INSTRAGRAM = getStores.Tables[0].Rows[y]["URL_INSTRAGRAM"].ToString(),
                                URL_TIKTOK = getStores.Tables[0].Rows[y]["URL_TIKTOK"].ToString(),
                                URL_TWITTER = getStores.Tables[0].Rows[y]["URL_TWITTER"].ToString(),
                                URL_YOUTUBE = getStores.Tables[0].Rows[y]["URL_YOUTUBE"].ToString()
                            });
                            //getStores.Tables[0].Rows.RemoveAt(y);
                        }
                    }

                    provincias.Add(new Provincias
                    {
                        NombreProvincia = getProvince.Tables[0].Rows[x]["DESCRIPCION"].ToString(),
                        IdProvincia = getProvince.Tables[0].Rows[x]["CODIGO_PROVINCIA"].ToString(),
                        commercios = comercios
                    });
                }


                _newCategory.Add(new CategoriaComercios()
                {
                    idCategoria = getCategorys.Tables[0].Rows[i]["CODIGO_CAT"].ToString(),
                    descripcion = getCategorys.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                    icono = getCategorys.Tables[0].Rows[i]["ICONO"].ToString(),
                    iconoWeb = getCategorys.Tables[0].Rows[i]["ICONOWEB"].ToString(),
                    estilos = getCategorys.Tables[0].Rows[i]["ESTILOS"].ToString(),
                    informacion = getCategorys.Tables[0].Rows[i]["INFORMACION"].ToString(),
                    Provincias = provincias
                });
            }
            _categoriasConComercios.ListaCategoriaComercios = _newCategory;
            _categoriasConComercios.CodigoRespuesta = "0";
            _categoriasConComercios.MensajeUsuario = "Peticion resuelta correctamente";
            _categoriasConComercios.MensajeTecnico = "Lista de comercios por categoria correcto";

            return _categoriasConComercios;
        }
        catch (Exception ex)
        {
            log.Error("Error obtenr comercios: " + ex.ToString());
            return null;
        }
        
    }

    /**
     * Parse de la imagen a base 64.
     **/
    private string ParseImagenLogo(object obj)
    {
        string image;
        if (obj == null)
            return "";
        try
        {
            Byte[] bytes = ((byte[])obj);
            image = Convert.ToBase64String(bytes, 0, bytes.Length);
        } catch (Exception e)
        {
            image = "";
        }
        return image;
    }

    /**
     * Obtener las imagenes del comercio
     **/
    public List<string> GetImagesComercio(string cbsCodigo)
    {
        // Obtener los nombre de la imagenes de Comercios afiliados
        var connectionDB = DatosConexionBD;
        var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
        DataSet getImagesName = ps.CargarDatosSql("SELECT * FROM COOPCREA.CAPTA_BILLELECT_SUCURSAL_IMAGEN WHERE CODIGO_INSTITUCION = " + cbsCodigo, out sError);
        // Obtener credenciales del servidor que almacena las imagenes
        var connectionDB1 = DatosConexionBD;
        var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
        DataSet getUserInfo = ps1.CargarDatosSql("SELECT * FROM COOPCREA.TC_CREDENCIALES WHERE CODIGO = 102", out sError);
        // Obtener las imagenes desde el servidor NEXTCLOUD
        for (int i = 0; i < getImagesName.Tables[0].Rows.Count; i++)
        {
            Task.Run(async () => await GetClienteNextCloud(getUserInfo, getImagesName.Tables[0].Rows[i]["NOMBRE_IMAGEN"].ToString(), getImagesName.Tables[0].Rows[i]["EXTENSION_IMAGEN"].ToString())).Wait();
        }
        // En caso de no haber imagenes en el nexcloud se envia la imagen del logo
        if(imagenesComercio.Count == 0)
        {
            var connectionDB2 = DatosConexionBD;
            var ps2 = new clsProcedimientosConfiguraciones(connectionDB2[0], connectionDB2[1], connectionDB2[2]);
            DataSet getLogos = ps2.CargarDatosSql("select CODIGO_INSTITUCION, ID_CATEGORIA_SERV, IMAGEN_LOGO from COOPCREA.CAPTA_BILLELECT_INSTITUCION where CODIGO_INSTITUCION=" + cbsCodigo + " and LENGTH(IMAGEN_LOGO) > 0", out sError);
            if(getLogos.Tables[0].Rows.Count > 0) { 
                string imagenLogo = ParseImagenLogo(getLogos.Tables[0].Rows[0]["IMAGEN_LOGO"]);
                imagenesComercio.Add("data:image/png;base64," + imagenLogo);
            }
        }
        return imagenesComercio;
    }




    public async Task GetClienteNextCloud(DataSet getUserInfo, string imageName, string extensionImage)
    {
        try
        {
            string imagen64 = "";
            ServicePointManager.ServerCertificateValidationCallback += delegate (object sender1, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
            System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            //string url = "https://repodes.des.coopcrea.fin.ec/remote.php/dav/files/admin_tarjetas/";
            //string username = usuarioDav;
            //string password = passwordDav;
            string url = getUserInfo.Tables[0].Rows[0]["URL"].ToString();
            string username = getUserInfo.Tables[0].Rows[0]["USUARIO"].ToString();
            string password = getUserInfo.Tables[0].Rows[0]["CONTRASENA"].ToString();

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(url + username);
            cliente.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password)));
            //cliente.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes("admin_tarjetas:Usuario2022")));

            var response = await cliente.GetAsync("COMERCIO_ELECTRONICO/" + imageName + extensionImage);
            //var response = await cliente.GetAsync("COMERCIO_ELECTRONICO/399_S_576_2.png" );

            if (response.IsSuccessStatusCode)
            {
                byte[] imagenBytes;
                byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                imagen64 = Convert.ToBase64String(bytes);
                imagenesComercio.Add("data:image/png;base64," + imagen64);
            }
        } catch (Exception ex)
        {
            log.Error("Error obtenr imagen: " + ex.ToString());
        }
    }

    /**
     * Enviar un correo al personal de Servicios para la afiliacion del comercio.
     **/
    internal bool EnviarSolicitudAfiliacion(string codeSocio, string store, string nameAffiliated, string cellPhone, string city, string address)
    {
        try
        {
            bool response = true;
            string sAsunto, sEmail, sCuerpo;
            // Proceso de envio de correo EMAIL
            var connectionDB = DatosConexionBD;
            var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
            DataSet dsDatosEmail = ps.CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=13", out sError);
            sCuerpo = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString().Replace("%NAME_STORE%", store);
            sCuerpo = sCuerpo.Replace("%NAME_AFFILIATED%", nameAffiliated);
            sCuerpo = sCuerpo.Replace("%CELLPHONE%", cellPhone);
            sCuerpo = sCuerpo.Replace("%CITY%", city);
            sCuerpo = sCuerpo.Replace("%ADRRESS%", address);

            var notificacionApp = new NotificacionEmailContrato();
            // Correo para socio
            notificacionApp.EnvioEmail(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), "CREA LTDA.", dsDatosEmail.Tables[0].Rows[0]["EMAIL_CONTACTENOS"].ToString(),
                                       dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(), dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true",
                                       dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(), dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString(),
                                       sCuerpo, "", out sMensajeError);
            //Guardar 
            var connectionDB1 = DatosConexionBD;
            var ps1 = new clsProcedimientosConfiguraciones(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
            clsBilleteraMovil billetera = new clsBilleteraMovil(connectionDB1[0], connectionDB1[1], connectionDB1[2]);
            response = billetera.RegistroSolicitudAfiliacionComercio(codeSocio, store, nameAffiliated, cellPhone, city, address, out sError);

            return response;

        }
        catch(Exception ex)
        {
            log.Error("EnviarSolicitudAfiliacion: " + ex.ToString());
            return false;
        }
    }

    internal List<LogosComercios> GetLogosComercios(string tipo, string codigo)
    {
        List<LogosComercios> logosComercios = new List<LogosComercios>();
        var connectionDB = DatosConexionBD;
        var ps = new clsProcedimientosConfiguraciones(connectionDB[0], connectionDB[1], connectionDB[2]);
        // Obtener logos de Comercios afiliados por categoria
        if (tipo == "C")
        {
            
            DataSet getLogos = ps.CargarDatosSql("select CODIGO_INSTITUCION, ID_CATEGORIA_SERV, IMAGEN_LOGO from COOPCREA.CAPTA_BILLELECT_INSTITUCION where ID_CATEGORIA_SERV=" + codigo + " and LENGTH(IMAGEN_LOGO) > 0", out sError);
            for(int i = 0; i < getLogos.Tables[0].Rows.Count; i++)
            {
                string imagenLogo = ParseImagenLogo(getLogos.Tables[0].Rows[i]["IMAGEN_LOGO"]);
                logosComercios.Add(new LogosComercios
                {
                    CodigoInstitucion = getLogos.Tables[0].Rows[i]["CODIGO_INSTITUCION"].ToString(),
                    LogoBase64 = imagenLogo
                });

            }
            
        } else if(tipo == "CA") {
            DataSet getLogos = ps.CargarDatosSql("select CODIGO_INSTITUCION, ID_CATEGORIA_SERV, IMAGEN_LOGO from COOPCREA.CAPTA_BILLELECT_INSTITUCION where CODIGO_INSTITUCION=" + codigo + " and LENGTH(IMAGEN_LOGO) > 0", out sError);
            string imagenLogo = ParseImagenLogo(getLogos.Tables[0].Rows[0]["IMAGEN_LOGO"]);
            logosComercios.Add(new LogosComercios
            {
                CodigoInstitucion = getLogos.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                LogoBase64 = imagenLogo
            });
        }
        

        return logosComercios;
    }

    internal string GetBeneficios(string codigoEntidad, string codigoSucursal)
    {

        var connectionDB = DatosConexionBD;
        clsBilleteraMovil billetera = new clsBilleteraMovil(DatosConexionBD[0], DatosConexionBD[1], DatosConexionBD[2]);
        DataSet responseBeneficios = billetera.GetBeneficios(codigoEntidad, codigoSucursal, out sPVError, out sError);
        return responseBeneficios.Tables[0].Rows.Count < 1 ? "USO DE BILLETERA" : responseBeneficios.Tables[0].Rows[0]["DESCRIPCION"].ToString();
    }
}
