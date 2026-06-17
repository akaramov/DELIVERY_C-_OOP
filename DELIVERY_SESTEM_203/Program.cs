using DELIVERY_SESTEM_203.Security;
using DELIVERY_SESTEM_203.Setup;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203
{
    internal static class Program
    {
        public static OracleConnection cn = new OracleConnection("Data Source=localhost:1521/xe;User Id=bbu203;Password=admin123;");

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                cn.Open();
                //MessageBox.Show("Connection succesfull");
            }
            catch (Exception xe)
            {
                MessageBox.Show(xe.ToString () );
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new login());
        }
    }
}
