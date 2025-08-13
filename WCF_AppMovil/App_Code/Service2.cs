using CapaModelo;
using CapaProductosSmart.Modelos;
using System.Collections.Generic;

// NOTA: puede usar el comando "Cambiar nombre" del menú "Refactorizar" para cambiar el nombre de clase "Service2" en el código, en svc y en el archivo de configuración a la vez.
public class Service2 : IService2
{
    RecursosSmart smart = new RecursosSmart();

    //************************Configuracion DPF Smart
    public clsSmartJSON<ConfiguracionDPF> ConfiguracionDPFSmart(string sCodigoSocio, string sPlataforma, string sDispositivo)
    {
        return smart.ConfiguracionDPFSmart(sCodigoSocio, sPlataforma, sDispositivo);
    }

    //************************Frecuencia pago DPF Smart
    public clsSmartJSON<List<FrecuenciaPagoDPF>> CargarFrecuenciaPagoDPF(string sCodigoSocio, string sPlataforma, string sDispositivo)
    {
        return smart.CargarFrecuenciaPagoDPF(sCodigoSocio, sPlataforma, sDispositivo);
    }

    //************************Porcentaje impuesto ret DPF Smart
    public clsSmartJSON<List<PorcentajeImpRetencionDPF>> CargarPorcentajeImpRetDPF(string sCodigoSocio, string sPlataforma, string sDispositivo)
    {
        return smart.CargarPorcentajeImpRetDPF(sCodigoSocio, sDispositivo, sPlataforma);
    }

    //************************Datos Socio DPF Smart
    public clsSmartJSON<DatosSociosDPF> CargarDatosSociosDPF(string sCodigoSocio, string sPlataforma, string sDispositivo)
    {
        // scodigo socio desencriptado
        return smart.CargarDatosSociosDPF(sCodigoSocio, sDispositivo, sPlataforma);
    }

    //************************Parentescos DPF Smart
    public clsSmartJSON<List<ParentescoDPF>> CargarParentescos(string sCodigoSocio, string sPlataforma, string sDispositivo)
    {
        return smart.CargarParentescos(sCodigoSocio, sDispositivo, sPlataforma);
    }

    //**********************Cargar parametros certificado deposito DPF
    public clsSmartJSON<CertificadoParametrosDPF> CargarCertificadoDPF(string numeroCuenta, string cproductoCO, string actividad, string codigoProducto, string codigoUsuario,
        string capital, string plazoDias, string codigoFrecuenciaPago, string codigoProcentaje, string codigoSocio, string sPlataforma, string sDispositivo)
    {

        // Todos los campos van desencriptados
        return smart.CargarCertificadoDPF(numeroCuenta, cproductoCO, actividad, codigoProducto, codigoUsuario, capital, plazoDias, codigoFrecuenciaPago,
            codigoProcentaje, codigoSocio, sPlataforma, sDispositivo);
    }

    //**********************Generar DPFSmart
    public clsSmartJSON<string> GenerarDPFSmart(string sSucursal, string sCodigoActFinan, string sCodigoProductoDPF,
        string sCodigoSocio, string sCuentaOrigen, string sCodigoUsuario, decimal sCapital, int sDiasPlazo, decimal sTasaInteres,
        string sTieneRet, string sFrecuenciaPago, string sCodigoReferencia, string sCodigoPorcentaje, string sNombreBenefi,
        string sCedulaBenefi, string sParentescoBenefi, string sCodParentescoBenefi, string sTipoBeneficiario, string sPlataforma,
        string sDispositivo, string sCodigoProducto, string sOficialAsesor)
    {
        // Todos los campos van desencriptados
            return smart.GenerarDPFSmart(sSucursal, sCodigoActFinan, sCodigoProductoDPF, sCodigoSocio, sCuentaOrigen, sCodigoUsuario,
            sCapital, sDiasPlazo, sTasaInteres, sTieneRet, sFrecuenciaPago, sCodigoReferencia, sCodigoPorcentaje, sNombreBenefi,
            sCedulaBenefi, sParentescoBenefi, sCodParentescoBenefi, sTipoBeneficiario, sPlataforma, sDispositivo, sCodigoProducto, sOficialAsesor);
    }

    //********************Requisitos DPFSmart
    public clsSmartJSON<List<RequisitosDPF>> CargarRequisitosDPF(string sCodigoSocio, string sDispositivo, string sPlataforma)
    {
        // Todos los campos van desencriptados
        return smart.CargarRequisitosDPF(sCodigoSocio, sDispositivo, sPlataforma);
    }

    //********************Datos Documentos DPFSmart
    public clsSmartJSON<List<DatosDocumentosDPF>> DatosDocumentosFirmadosDPF(string sCodigoSocio, string sFechaIncial, string sFechaFinal, string sEstado, string sDispositivo,
        string sPlataforma)
    {
        // Todos los campos van desencriptados
        return smart.DatosDocumentosFirmadosDPF(sCodigoSocio, sFechaIncial, sFechaFinal, sEstado, sDispositivo, sPlataforma);
    }

    //********************Documentos DPFSmart
    public clsSmartJSON<string> ObtenerDocumentoFirmadoDPF(string sCodigoSocio, string sNumeroDpf, string sCodigoDocumento, string sDispositivo, string sPlataforma)
    {
        // Todos los campos van desencriptados
        return smart.ObtenerDocumentoFirmadoDPF(sCodigoSocio, sNumeroDpf, sCodigoDocumento, sDispositivo, sPlataforma);
    }

    //********************Contrato AhorroSmart
    public clsSmartJSON<string> ObtenerContratoAhorroSmart(string sCodigoSocio, string sCapital, string sNumeroCuenta, string sPlazoDias, string sDispositivo, string sPlataforma)
    {
        // Todo va desencriptado
        return smart.ObtenerContratoAhorroSmart(sCodigoSocio, sCapital, sNumeroCuenta, sPlazoDias, sDispositivo, sPlataforma);
    }

    public clsRespuestasJSON<string> ObtenerVideoTutorial(string codigoVideoTutorial, string tipoPlataforma)
    {
        return smart.ObtenerVideoTutorial(int.Parse(codigoVideoTutorial), tipoPlataforma);
    }

    public clsSmartJSON<List<OficialesSmart>> ListarOficialesDPF()
    {
        return smart.ListarOficialesDPF();
    }
    // esto se tiene que retirar
 
    public clsRespuestasJSON<ConsultaSocioDPF> ObtieneCuentasSocioDPF(string codigoIdSocio)
    {
        return smart.ValidarSocioDPF(codigoIdSocio);
    }

    public clsSmartJSON<bool> GuardaSolicitudCesionDPF(decimal codigoDPF, string tipoComprador, decimal codigoSocioCesionario, string nombres, string numeroIdentifiacion, decimal numeroCuenta, string sPlataforma, string sIdDispositivo)
    {
        return smart.GuardaSolicitudCesionDPF(codigoDPF, tipoComprador, codigoSocioCesionario, nombres, numeroIdentifiacion, numeroCuenta, sPlataforma, sIdDispositivo);
    }

    public clsRespuestasJSON<List<SolicitudCesionDPF>> ObtieneSolicitudesCesionDPF(string estado)
    {
        return smart.ObtieneSolicitudesCesionDPF(estado);
    }

    public clsSmartJSON<bool> AutorizaSolicitudCesionDPF(decimal codigoSolicitudDPF, string plataforma, string idDispositivo)
    {
        return smart.AutorizaSolicitudCesionDPF(codigoSolicitudDPF, plataforma, idDispositivo);
    }

    public bool BlockUser(string codigoEmpresa, string codigoSocio, string estado, string codigoUsuario, string observaciones)
    {
        return smart.BlockUser(codigoEmpresa, codigoSocio, estado, codigoUsuario, observaciones);
    }
}
