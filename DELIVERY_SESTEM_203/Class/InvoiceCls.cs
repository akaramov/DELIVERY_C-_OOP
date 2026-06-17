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
    internal class InvoiceCls
    {
       
        private string _id;
        private string _invoiceno;
        private string _date;
        private string _shopid;
        private string _userid;
        private string _active;

        public string Id { get { return _id; } set { _id = value; } }
        public string InvoiceNo { get { return _invoiceno; } set { _invoiceno = value; } }
        public string InvoiceDate { get { return _date; } set { _date = value; } }
        public string ShopID{ get { return _shopid; } set { _shopid = value; } }
        public string UserID { get { return _userid; } set { _userid = value; } }
        public string Active { get { return _active; } set { _active = value; } }

        public void Insert()

        {

            OracleCommand cmd = new OracleCommand("INVOICE_INSERT", Program.cn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            // Parameters
            cmd.Parameters.Add("P_INVOICEDATE", OracleDbType.Date).Value = Convert.ToDateTime(InvoiceDate);
            cmd.Parameters.Add("P_SHOPID", OracleDbType.Int16).Value = Convert.ToInt16(ShopID);
            cmd.Parameters.Add("P_USERID", OracleDbType.Int64).Value = Convert.ToInt64(UserID);
            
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
        public void Update()
        {
            OracleCommand cmd = new OracleCommand("INVOICE_UPDATE", Program.cn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("P_ID", OracleDbType.Int16).Value = Id;
            cmd.Parameters.Add("P_INVOICEDATE", OracleDbType.Date).Value = Convert.ToDateTime(InvoiceDate);
            cmd.Parameters.Add("P_SHOPID", OracleDbType.Int16).Value = ShopID;
            cmd.Parameters.Add("P_USERID", OracleDbType.Int64).Value = UserID;
            try
            {
                // Execute
                cmd.ExecuteNonQuery();

                MessageBox.Show("Update  Successful ");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Delete()
        {
            OracleCommand cmd = new OracleCommand("INVOICE_DELETE", Program.cn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("P_ID", OracleDbType.Int16).Value = Convert.ToInt16(Id);
            //cmd.Parameters.Add("P_SMS", OracleDbType.NVarchar2, 50).Direction = ParameterDirection.Output;

            try
            {
                // Execute
                cmd.ExecuteNonQuery();
                //string result = cmd.Parameters["P_SMS"].Value.ToString();
                //if (result == "DELETED")
                    MessageBox.Show("Delete Successful");
                //else
                //    MessageBox.Show("can not delete ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public DataSet SelectRecord()
        {
            OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM INVOICE_V", Program.cn);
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
        public DataSet SelectShop()
        {
            OracleDataAdapter da = new OracleDataAdapter("SELECT ID,SHOPNAME FROM SHOP_TBL", Program.cn);
            DataSet ds = new DataSet();
            try
            {
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return null;
            }
        }
    }
}
