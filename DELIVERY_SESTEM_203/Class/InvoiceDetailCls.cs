using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203.Class
{
    internal class InvoiceDetailCls
    {
        // ─── Properties ────────────────────────────────────────────────────────
        public string Id { get; set; }
        public string InvoiceId { get; set; }
        public string ProductId { get; set; }
        public string Price { get; set; }
        public string ShipPrice { get; set; }
        public string CarShipPrice { get; set; }
        public string ShipperId { get; set; }
        public string AlreadyMove { get; set; }
        public string DeliveryType { get; set; }
        public string AlreadyPaid { get; set; }
        public string Status { get; set; }

        // ══════════════════════════════════════════════════════════════════════
        // INSERT
        // ══════════════════════════════════════════════════════════════════════
        public void Insert()
        {
            try
            {
                using (OracleCommand cmd = new OracleCommand("INVOICEDETAIL_INSERT", Program.cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddDetailParameters(cmd);
                    cmd.ExecuteNonQuery();
                    ShowSuccess("Record inserted successfully.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Insert failed.", ex);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // UPDATE
        // ══════════════════════════════════════════════════════════════════════
        public void Update()
        {
            try
            {
                using (OracleCommand cmd = new OracleCommand("INVOICEDETAIL_UPDATE", Program.cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_ID", OracleDbType.Int32).Value = ToInt(Id);
                    AddDetailParameters(cmd);
                    cmd.ExecuteNonQuery();
                    ShowSuccess("Record updated successfully.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Update failed.", ex);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // DELETE
        // ══════════════════════════════════════════════════════════════════════
        public void Delete()
        {
            try
            {
                using (OracleCommand cmd = new OracleCommand("INVOICEDETAIL_DELETE", Program.cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_ID", OracleDbType.Int32).Value = ToInt(Id);
                    cmd.ExecuteNonQuery();
                    ShowSuccess("Record deleted successfully.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Delete failed.", ex);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // SELECT — Invoice Details by Invoice ID
        // ══════════════════════════════════════════════════════════════════════
        public DataSet SelectRecord(string invoiceId)
        {
            const string query = "SELECT * FROM INVOICEDETAIL_TBL WHERE INVOICEID = :invoiceId";

            try
            {
                using (OracleDataAdapter da = new OracleDataAdapter(query, Program.cn))
                {
                    da.SelectCommand.Parameters.Add(":invoiceId", OracleDbType.Int32).Value = ToInt(invoiceId);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to load invoice details.", ex);
                return null;
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // SELECT — Shippers
        // ══════════════════════════════════════════════════════════════════════
        public DataSet SelectShippers()
        {
            const string query = "SELECT ID, SHIPPERNAME FROM SHIPPER_TBL";

            try
            {
                using (OracleDataAdapter da = new OracleDataAdapter(query, Program.cn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to load shippers.", ex);
                return null;
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // SELECT — Products
        // ══════════════════════════════════════════════════════════════════════
        public DataSet SelectProducts()
        {
            const string query = "SELECT ID, PRODUCTNAME FROM PRODUCT_TBL";

            try
            {
                using (OracleDataAdapter da = new OracleDataAdapter(query, Program.cn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to load products.", ex);
                return null;
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // PRIVATE HELPERS
        // ══════════════════════════════════════════════════════════════════════

        /// <summary>Adds shared parameters used by both Insert and Update.</summary>
        private void AddDetailParameters(OracleCommand cmd)
        {
            cmd.Parameters.Add("P_INVOICEID", OracleDbType.Int32).Value = ToInt(InvoiceId);
            cmd.Parameters.Add("P_PRODUCTID", OracleDbType.Int32).Value = ToInt(ProductId);
            cmd.Parameters.Add("P_PRICE", OracleDbType.Decimal).Value = ToDecimal(Price);
            cmd.Parameters.Add("P_SHIP_PRICE", OracleDbType.Decimal).Value = ToDecimal(ShipPrice);
            cmd.Parameters.Add("P_CAR_SHIP_PRICE", OracleDbType.Decimal).Value = ToDecimal(CarShipPrice);
            cmd.Parameters.Add("P_SHIPPERID", OracleDbType.Int32).Value = ToInt(ShipperId);
            cmd.Parameters.Add("P_ALREADY_MOVE", OracleDbType.Int32).Value = ToInt(AlreadyMove);
            cmd.Parameters.Add("P_DELIVERYTPYE", OracleDbType.NVarchar2).Value = DeliveryType; // DB typo — kept as-is
            cmd.Parameters.Add("P_ALREAD_PAID", OracleDbType.Int32).Value = ToInt(AlreadyPaid); // DB typo — kept as-is
            cmd.Parameters.Add("P_STATUS", OracleDbType.NVarchar2).Value = Status;
        }

        private static int ToInt(string value) => int.TryParse(value, out int i) ? i : 0;
        private static decimal ToDecimal(string value) => decimal.TryParse(value, out decimal d) ? d : 0m;

        private static void ShowSuccess(string message)
            => MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void ShowError(string message, Exception ex)
            => MessageBox.Show($"{message}\n\nDetails: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}