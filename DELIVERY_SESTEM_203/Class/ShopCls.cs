using Microsoft.ReportingServices.RdlExpressions.ExpressionHostObjectModel;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Text;

namespace DELIVERY_SESTEM_203.Class
{
    internal class ShopCls
    {
        private string _id;
        private string _name;
        private string _phone;
        private string _location;
        private string _active;

        public string Id { get { return _id; } set { _id = value; } }
        public string Name { get { return _name; } set { _name = value; } }
        public string Phone { get { return _phone; } set { _phone = value; } } 
        public string Location { get { return _location; } set { _location = value; } }
        public string Active { get { return _active; } set { _active = value; } }

        public void Insert()
            
        {

            OracleCommand cmd = new OracleCommand("SHOP_INSERT", Program.cn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            // Parameters
            cmd.Parameters.Add("P_SHOPNAME", OracleDbType.NVarchar2).Value = Name;
            cmd.Parameters.Add("P_PHONE", OracleDbType.NVarchar2).Value = Phone;
            cmd.Parameters.Add("P_LOCATION", OracleDbType.NVarchar2).Value = Location;
            try
            {
                    // Execute
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Insert Successful");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Update ()
        {
            OracleCommand cmd = new OracleCommand("SHOP_UPDATE", Program.cn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("P_ID",OracleDbType.Varchar2).Value = Id;
            cmd.Parameters.Add("P_SHOPNAME", OracleDbType.NVarchar2).Value = Name;
            cmd.Parameters.Add("P_PHONE", OracleDbType.NVarchar2).Value = Phone;
            cmd.Parameters.Add("P_LOCATION", OracleDbType.NVarchar2).Value = Location;
            try
            {
                // Execute
                cmd.ExecuteNonQuery();

                MessageBox.Show("Update  Successful");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Delete()
        {
            OracleCommand cmd = new OracleCommand("SHOP_DELETE", Program.cn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("P_ID", OracleDbType.Int16).Value = Id;
            cmd.Parameters.Add("P_SMS", OracleDbType.NVarchar2, 50).Direction = ParameterDirection.Output;

            try
            {
                // Execute
                cmd.ExecuteNonQuery();
                string result = cmd.Parameters["P_SMS"].Value.ToString();
                if (result == "DELETED")
                MessageBox.Show("Delete Successful");
                else 
                    MessageBox.Show("can not delete ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public DataSet SelectRecord()
        {
            OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM SHOP_TBL", Program.cn);
            DataSet ds = new DataSet();

            try
            {
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return null; // important to avoid error
            }
        }
    }
}
