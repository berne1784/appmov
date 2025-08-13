using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{

    public class clsTransferenciaJSON
    {
        public List<clsTransferenciaAutorizada> listaTransAutorizadas { get; set; }
        public List<clsPersonaAutorizada> listaPersonasAutorizadas { get; set; }
        public List<clsCuentaOrigen> listaCuentasOrigen { get; set; }
        public List<clsCuentaDestinoInt> listaCuentasDestinoSocios { get; set; }
        public List<clsCuentaDestinoOtrasEntidadesFIn> listaCuentaDestinoOtrasEntiFin { get; set; }
        public List<clsTipoInstitucionFin> listaTiposInstFin { get; set; }
        public List<clsInstitucionFin> listaInstitucionesFin { get; set; }
        public List<clsTipoCuentaSPI> listaTiposCuentasSPI { get; set; }
        public List<clsTipoCuentaSPI> clsRespuestaValidaCtaDestinoTI { get; set; }
        public List<clsListaFavoritosCabecera> listaFavoritosCabecera { get; set; }
        public List<clsCuentaDestinoIntMasivo> listaCuentasDestinoSociosMasivo { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsTransferenciaAutorizada
    {
        public string NumeroAutorizacion { get; set; }
        public string Fecha { get; set; }
        public string FechaHasta { get; set; }
        public string NumeroCuenta { get; set; }
        public string Producto { get; set; }        
        public string NombreBenefi { get; set; }
        public string CedulaBenefi { get; set; }
        public string Total { get; set; }
        public string Observaciones { get; set; }

    }

    public class clsPersonaAutorizada
    {
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string TotalAutorizaciones { get; set; }
    }
    public class clsCuentaOrigen
    {
        public string NumeroCuenta { get; set; }
        public string Descripcion { get; set; }
        public string SaldoDisponible { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoMoneda { get; set; }
        public string CodigoEmpresa { get; set; }
        public string Moneda { get; set; }         
        public string CodigoTransaccion { get; set; }
        public string CodigoConcepto { get; set; }        
    }

    //Cuentas de Destino para transferencias entre socios de la cooperativa
    public class clsCuentaDestinoInt
    {
        public string CodigoProducto { get; set; } 
        public string CodigoMoneda { get; set; }
        public string AliasCuenta { get; set; }
        public string NumeroCuenta { get; set; }
        public string Email { get; set; }      
    }

    //Cuentas de Destino para transferencias hacia cuentas de otras entidades financieras
    public class clsCuentaDestinoOtrasEntidadesFIn
    {
        public string Tipo { get; set; }
        public string AliasCuenta { get; set; }
        public string TipoInstitucion { get; set; }
        public string NombreInstitucion { get; set; }
        public string NombreBeneficiario { get; set; }
        public string TipoId { get; set; }
        public string NumeroId { get; set; }
        public string TipoCuenta { get; set; }
        public string DescripcionCuenta { get; set; }
        public string NumeroCuenta { get; set; }
        public string Email { get; set; }           
        public string NumCuentaBanco { get; set; }       
        public string Id { get; set; }
        public decimal CostoTransaccion { get; set; }
        public string Telefono { get; set; }
    }


    //*********************************************************************
    //*******************PARA LISTAR DATOS DE CUENTA DESTINO SOCIO*********
    //*********************************************************************
    public class clsDatosCuentaDestinoSocio
    {
        public string CuentaDestino { get; set; }
        public string Nombres { get; set; }
        public string Cedula { get; set; }
        public string Descripcion { get; set; }
        public string SaldoTotal { get; set; }
        public string SaldoBloqueado { get; set; }
        public string SaldoDisponible { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoMoneda { get; set; }
        public string CodigoEmpresa { get; set; }
        public string NumeroId { get; set; }
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    public class clsRespuestaGrabaTransInt : clsRespuestasJSON
    {
        public bool estadoTransaccion { get; set; }
        public string tranNumeroMovimiento { get; set; }
        public string tranMensaje { get; set; }
        public string NumTransa { get; set; }
    }

    public class clsRespuestaValidaCtaDestinoTI : clsRespuestasJSON
    {
        public string sNumCuenta { get; set; }
        public string sNombres { get; set; }
        public string sCedula { get; set; }
        public string sProducto { get; set; }
        public string sEmail { get; set; }
        public bool estadoValidacion { get; set; }
    }

    public class clsRespuestaValidaCtaDestinoTI2 : clsRespuestasJSON
    {
        public List<clsRespuestaValidaCtaDestinoTI> clsrespuestaValidaCtaDestinoTI2 { get; set; }

        public bool estadoValidacion { get; set; }

    }

    //*********************************************************************
    //**************PARA LISTAR TIPOS DE INSTITUCIONES FINANCIERAS*********
    //*********************************************************************
    public class clsTipoInstitucionFin
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }

    //*********************************************************************
    //**************PARA LISTAR INSTITUCIONES FINANCIERAS******************
    //*********************************************************************
    public class clsInstitucionFin
    {
        public string Nombre { get; set; }
        public string CuentaCorriente { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }

    //*********************************************************************
    //**************PARA LISTAR TIPOS CUENTAS SPI**************************
    //*********************************************************************

    public class clsTipoCuentaSPI
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }

    //*********************************************************************
    //**************PARA GUARDAR TRANSFERENCIAS SPI************************
    //*********************************************************************
    public class clsRespuestaGrabaTransSPI : clsRespuestasJSON
    {
        public bool estadoTransaccion { get; set; }
        public string tranNumeroMovimiento { get; set; }
        public string tranMensaje { get; set; }        
    }

    public class BenficiarioTransferenciaInt
    {
        public String sCodProductoOri { get; set; } // request.codigoProducto),
        public String sNumCuentaOri { get; set; } //(request.numeroCuenta),
        public String sCodProDes { get; set; } //(request.codigoProductoBenefi),
        public String sCodNumCuenDes { get; set; } //(request.numeroCuentaBenefi),
        public String sValTrans { get; set; } //(request.valorTransaccion),
        public String sTranObservaciones { get; set; } //(request.observaciones),
        public String sCliIdentificacionDestino { get; set; } //(request.cedulaBenefi),
        public String sCliNombresCompletoDestino { get; set; } //(request.nombreCompletoBenefi.toUpperCase()),
        public String sCodSocioDes { get; set; }

    }

    //Transferencias masivas, cabecera favoritos
    public class clsListaFavoritosCabecera
    {
        public string CodigoLista { get; set; }
        public string NombreLista { get; set; }
        public string ListaPorDefecto { get; set; }
    }

    public class clsCuentaDestinoIntMasivo : clsCuentaDestinoInt
    {
        public string Habilitado { get; set; }
        public string Valor { get; set; }
        public string NombreBene { get; set; }
        public string Identificacion { get; set; }

    }


    public class clsTransaccionTranViaJSON
    {
        public List<clsBoletos> listaBoletos { get; set; }
       
        public clsRespuestasJSON sRespuesta { get; set; }
    }

    //Transferencias masivas, cabecera favoritos
    public class clsBoletos
    {
        public string estado_sonda { get; set; }
        public string estado { get; set; }
        public decimal codigo_movimiento { get; set; }
        public string codigo_tranvia { get; set; }
        public string trama { get; set; }
        public decimal total_boletos { get; set; }
        public decimal total { get; set; }
        public string fecha_hora_registro_tranvia { get; set; }
        public string fecha_hora_inicio_tranvia { get; set; }
        public string fecha_hora_fin_tranvia { get; set; }     
        public string trama_qr { get; set; }
        public string mensaje { get; set; }
        public string tramaticket { get; set; }
        public string msg_informativo { get; set; }

    }

}