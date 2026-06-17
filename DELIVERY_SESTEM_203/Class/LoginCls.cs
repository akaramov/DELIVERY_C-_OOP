using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203.Class
{
    internal class LoginCls
    {
        public  string userid = "";
        public string Login(string username, string password)
        {
            {
                using (OracleCommand cmd = new OracleCommand("LOGIN_SYSTEM", Program.cn))
                {
                    string sms = "";  //get massage from sms cmd paramater oracle 

                    try
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("P_USERNAME", OracleDbType.NVarchar2,50).Value = username;
                        cmd.Parameters.Add("P_PASSOWORD", OracleDbType.NVarchar2,10).Value = password;
                        //out put parameter 
                        cmd.Parameters.Add("P_SMS", OracleDbType.NVarchar2, 200).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("P_ID", OracleDbType.Int64).Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        sms = cmd.Parameters["P_SMS"].Value.ToString();
                        userid = cmd.Parameters["P_ID"].Value.ToString() ;

                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.ToString());
                        sms = e.ToString();
                    }
                    return sms;
                }
            }

        }
    }
}
