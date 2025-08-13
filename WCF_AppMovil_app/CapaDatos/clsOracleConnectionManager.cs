using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class clsOracleConnectionManager
    {
        private string HOST;
        private string PORT;
        private string SERVICE_NAME;
        private string USER;
        private string PASSWORD;

        private string configuracion = "";

        private bool produccion = false;

        public clsOracleConnectionManager(bool produccion, string user, string password, string host)
        {
            this.produccion = produccion;
            USER = user;
            PASSWORD = password;
            HOST = host;
        }

        public OracleConnection GetConnection()
        {
                OracleConnection cn = produccion == true
                ? new OracleConnection(GetConnectionStringProd())
                : new OracleConnection(GetConnectionStringDev());
            return cn;
        }
        private string GetConnectionStringProd()
        {
            PORT = "1521";
            SERVICE_NAME = "coopcrea_vima2";

            SetConfig();
            return configuracion;
        }

        private string GetConnectionStringDev()
        {
            PORT = "1521";
            SERVICE_NAME = "coopcrea_vima2";
            
            SetConfig();           

            return configuracion;
        }

        private void SetConfig()
        {
            /*configuracion = "DATA SOURCE=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=" + HOST + ")(PORT=" + PORT
                + "))(CONNECT_DATA = (SERVICE_NAME = " + SERVICE_NAME
                + ")));USER ID = " + USER + "; PASSWORD = " + PASSWORD + ";";*/

            configuracion = "DATA SOURCE=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST = 10.1.198.43)(PORT= 1521))" +
                           "(CONNECT_DATA = (SERVER =  DEDICATED) (SID = dbdesa)))" +
                           ");USER ID = coopcrea; PASSWORD = a12345;";

            //      configuracion = "DATA SOURCE=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST = 192.168.0.50)(PORT= 1521))" +
            //            "(CONNECT_DATA = (SERVER =  DEDICATED) (SID = snap_desa)))" +
            //");USER ID = coopcrea; PASSWORD = coopcrea;";
        }
    }
}
