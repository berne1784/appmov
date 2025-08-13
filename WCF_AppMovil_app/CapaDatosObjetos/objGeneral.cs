using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CapaDatosObjetos
{
    public class objGeneral
    {
        string sUser, sPassword, sServidor;

        public objGeneral(string pUser, string pPassword, string pServidor)
        {
            sUser = pUser;
            sPassword = pPassword;
            sServidor = pServidor;
        }
        public objGeneral()
        { }

        public string SServidor
        {
            get { return sServidor; }
            set { sServidor = value; }
        }

        public string SPassword
        {
            get { return sPassword; }
            set { sPassword = value; }
        }

        public string SUser
        {
            get { return sUser; }
            set { sUser = value; }
        }

    }

    public class objUsario
    {
        string sCodSocio, sMontoMax, sPLazoMax, sMontoSolicitado, sTipoTablaAmortiza, sPlazo,sTipoCredito, sMensaje, sPass, sCodUserSocio, 
               sNombreMaquina, sNomSocio, sValidaPagina, sSumaCredNovados, sNumCredNovado1, sNumCredNovado2, sCodigoPlazo, sValidaSolicitud,
               sMontoTotalCredNovado, sSumaCreditoNovNS;

        byte[] sFotoSocio;

        public string SSumaCreditoNovNS//--Suma el monto de los credito no seleccionado de la Novacion
        {
            get { return sSumaCreditoNovNS; }
            set { sSumaCreditoNovNS = value; }
        }

        public string SMontoTotalCredNovado
        {
            get { return sMontoTotalCredNovado; }
            set { sMontoTotalCredNovado = value; }
        }

        public string SValidaSolicitud
        {
            get { return sValidaSolicitud; }
            set { sValidaSolicitud = value; }
        }

        public string SCodigoPlazo
        {
            get { return sCodigoPlazo; }
            set { sCodigoPlazo = value; }
        }

        public string SNumCredNovado1
        {
            get { return sNumCredNovado1; }
            set { sNumCredNovado1 = value; }
        }

        public string SNumCredNovado2
        {
            get { return sNumCredNovado2; }
            set { sNumCredNovado2 = value; }
        }

        public string SSumaCredNovados
        {
            get { return sSumaCredNovados; }
            set { sSumaCredNovados = value; }
        }

        public string SValidaPagina
        {
            get { return sValidaPagina; }
            set { sValidaPagina = value; }
        }

        public string SNomSocio
        {
            get { return sNomSocio; }
            set { sNomSocio = value; }
        }
        public string SNombreMaquina
        {
            get { return sNombreMaquina; }
            set { sNombreMaquina = value; }
        }
        public string SCodigoUserSocio
        {
            get { return sCodUserSocio; }
            set { sCodUserSocio = value; }
        }

        public string SPass
        {
            get { return sPass; }
            set { sPass = value; }
        }

        public string SMensaje
        {
            get { return sMensaje; }
            set { sMensaje = value; }
        }

        public byte [] SFotoSocio
        {
            get { return sFotoSocio; }
            set { sFotoSocio = value; }
        }

        //Fin Variables de Pagina Web Anterior STA ISABEL
        public string SCodSocio
        {
            get { return sCodSocio; }
            set { sCodSocio = value; }
        }

        public string SMontoMax
        {
            get { return sMontoMax; }
            set { sMontoMax = value; }
        }

        public string SPLazoMax
        {
            get { return sPLazoMax; }
            set { sPLazoMax = value; }
        }

        public string SMontoSolicitado
        {
            get { return sMontoSolicitado; }
            set { sMontoSolicitado = value; }
        }

        public string STipoTablaAmortiza
        {
            get { return sTipoTablaAmortiza; }
            set { sTipoTablaAmortiza = value; }
        }

        public string SPlazo
        {
            get { return sPlazo; }
            set { sPlazo = value; }
        }

        public string STipoCredito
        {
            get { return sTipoCredito; }
            set { sTipoCredito = value; }
        }

        string sCredValue;

        public string SCredValue
        {
            get { return sCredValue; }
            set { sCredValue = value; }
        }


        string sCedula, sNombreSocio, sTelefono, sCelular, sEmail, sDireccion;

        public string SCedula
        {
            get { return sCedula; }
            set { sCedula = value; }
        }
        public string SNombreSocio
        {
            get { return sNombreSocio; }
            set { sNombreSocio = value; }
        }

        public string STelefono
        {
            get { return sTelefono; }
            set { sTelefono = value; }
        }

        public string SCelular
        {
            get { return sCelular; }
            set { sCelular = value; }
        }

        public string SEmail
        {
            get { return sEmail; }
            set { sEmail = value; }
        }

        public string SDireccion
        {
            get { return sDireccion; }
            set { sDireccion = value; }
        }

        string sRequisitosNegados;
        public string SRequisitosNegados
        {
            get { return sRequisitosNegados; }
            set { sRequisitosNegados = value; }
        }

        string sTasaInteres;
        public string STasaInteres
        {
            get { return sTasaInteres; }
            set { sTasaInteres = value; }
        }

        string sCodDestinoEconomico, sDescDestinoEconomico;
        public string SCodDestinoEconomico
        {
            get { return sCodDestinoEconomico; }
            set { sCodDestinoEconomico = value; }
        }

        public string SDescDestinoEconomico
        {
            get { return sDescDestinoEconomico; }
            set { sDescDestinoEconomico = value; }
        }

        string sNumCredito;
        public string SNumCredito
        {
            get { return sNumCredito; }
            set { sNumCredito = value; }
        }

        string sTituloPagina;
        public string STituloPagina
        {
            get { return sTituloPagina; }
            set { sTituloPagina = value; }
        }

        string sValidaImagen;
        public string SValidaImagen
        {
            get { return sValidaImagen; }
            set { sValidaImagen = value; }
        }

        string sObsCaliRequisitos;
        public string SObsCaliRequisitos
        {
            get { return sObsCaliRequisitos; }
            set { sObsCaliRequisitos = value; }
        }

        string sCodigoSucusalSocio;
        public string SCodigoSucusalSocio
        {
            get { return sCodigoSucusalSocio; }
            set { sCodigoSucusalSocio = value; }
        }

        string sCodigoEncuesta;
        public string SCodigoEncuesta
        {
            get { return sCodigoEncuesta; }
            set { sCodigoEncuesta = value; }
        }

        string sCadenaValores;
        public string SCadenaValores
        {
            get { return sCadenaValores; }
            set { sCadenaValores = value; }
        }

        string sValidaAcceso;
        public string SValidaAcceso
        {
            get { return sValidaAcceso; }
            set { sValidaAcceso = value; }
        }

        string sTipoUsuario;
        public string STipoUsuario
        {
            get { return sTipoUsuario; }
            set { sTipoUsuario = value; }
        }
    }
}
