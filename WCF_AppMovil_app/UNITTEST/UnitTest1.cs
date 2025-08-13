using CapaDatosDocumentos;
using CapaModelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UNITTEST
{
    [TestClass]
    public class UnitTest1
    {

        /*  public void TestMethod1()
          {
              clsDocumentosDPFSmart smart = new clsDocumentosDPFSmart();
              string nombreDoc, ruta;
              clsRespuestasJSON resp;

              smart.ImprimirDocumentoV2("46422", out nombreDoc, out ruta, out resp);

              Console.WriteLine("Nombre DOc: {0} |||| Ruta {1} ||||| Resp: {2}", nombreDoc, ruta, resp.DescripcionError);

              Assert.AreEqual("0", resp.CodigoError);
          }*/

        [TestMethod]
        public void TestMethodAutorizacion()
        {
              clsDocumentos cred = new clsDocumentos();
              string nombreDoc, ruta;
              clsRespuestasJSON resp;
            string sMensajeError;
            string sTipoError;
            string sPagareFirmado;
            // cred.ImprimeAutorizacion("171648", "8116", "0105613707" ,
            //     out nombreDoc, out ruta, out resp);

            //  cred.impSolicitudCredito2("15.4","48","1","CREDITO SMART","171648","26",
            //   "1", "8116",                 out nombreDoc, out ruta, out resp);


            //   cred.ImprimeTablaCreditoPDF("SALUD", "ARIEL SEGOVIA", "171648",  "8116", out nombreDoc, out ruta, out resp);

            //cred.ImpPagarePDF("ARIEL SEGOVIA","0105382253", "171648", "8116", out nombreDoc, out ruta, out resp);

           //cred.FirmarDocumento("Pagare_171648.pdf", "Pagare_171648.pdf", "Pagare_171648.pdf", "Pagare_171648.pdf", "Pagare_171648.pdf", "C:\\PagaresCreditoLinea\\Pagare_171648.pdf", "C:\\PagaresCreditoLinea\\Pagare_171648.pdf", "C:\\PagaresCreditoLinea\\Pagare_171648.pdf", "C:\\PagaresCreditoLinea\\Pagare_171648.pdf", "C:\\PagaresCreditoLinea\\Pagare_171648.pdf", "171648",
           //                   "ARIEL SEGOVIA", "0105382253", "8116", out sMensajeError, out sTipoError, out sPagareFirmado);



            //   Console.WriteLine("Nombre DOc: {0} |||| Ruta {1} ||||| Resp: {2}", nombreDoc, ruta, resp.DescripcionError);

            //Assert.AreEqual("0", resp.CodigoError);

            // clsDocumentosDPFSmart smart = new clsDocumentosDPFSmart();
            //string nombreDoc, ruta;
            //clsRespuestasJSON resp;

            //smart.ImprimirDocumentoV2("59417", out nombreDoc, out ruta, out resp);

            //Console.WriteLine("Nombre DOc: {0} |||| Ruta {1} ||||| Resp: {2}", nombreDoc, ruta, resp.DescripcionError);
           // Console.WriteLine("Firma: {0} ||||  {1} |||||  {2}", sMensajeError, sTipoError, sPagareFirmado);
           //
            // Assert.AreEqual("0", resp.CodigoError);
        }
    }
}
