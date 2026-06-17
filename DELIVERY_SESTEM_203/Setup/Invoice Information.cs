using DELIVERY_SESTEM_203.Class;
using System;
using System.Data;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203.Setup
{
    public partial class Invoice_Information : Form
    {
        // ─── Fields ────────────────────────────────────────────────────────────
        private readonly InvoiceCls _invoice = new InvoiceCls();
        private readonly InvoiceDetailCls _invoiceDetail = new InvoiceDetailCls();
        private readonly string _userId;

        private enum FormMode { Add, Update }
        private FormMode _headerMode = FormMode.Add;
        private FormMode _detailMode = FormMode.Add;

        // ─── Constructor ───────────────────────────────────────────────────────
        public Invoice_Information(string userId)
        {
            InitializeComponent();

            _userId = userId ?? throw new ArgumentNullException(nameof(userId));
            txtUserID.Text = _userId;
            dtDate.Format = DateTimePickerFormat.Short;

            LoadShops();
            LoadShippers();
            LoadProducts();
            LoadInvoices();
        }

        // ══════════════════════════════════════════════════════════════════════
        // DATA LOADING
        // ══════════════════════════════════════════════════════════════════════

        private void LoadInvoices()
        {
            try
            {
                DataSet ds = _invoice.SelectRecord();
                dgvDatasource.DataSource = ds?.Tables[0];
                dtDate.Focus();
            }
            catch (Exception ex)
            {
                ShowError("Failed to load invoices.", ex);
            }
        }

        private void LoadInvoiceDetails(string invoiceId)
        {
            try
            {
                DataSet ds = _invoiceDetail.SelectRecord(invoiceId);
                dgvInvoiceDetail.DataSource = ds?.Tables[0];
            }
            catch (Exception ex)
            {
                ShowError("Failed to load invoice details.", ex);
            }
        }

        private void LoadShops()
        {
            try
            {
                DataSet ds = _invoice.SelectShop();
                if (ds == null || ds.Tables.Count == 0) return;

                cmbShop.DataSource = ds.Tables[0];
                cmbShop.DisplayMember = "SHOPNAME";
                cmbShop.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                ShowError("Failed to load shops.", ex);
            }
        }

        private void LoadShippers()
        {
            try
            {
                DataSet ds = _invoiceDetail.SelectShippers();
                if (ds == null || ds.Tables.Count == 0) return;

                cbmShipper.DataSource = ds.Tables[0];
                cbmShipper.DisplayMember = "SHIPPERNAME";
                cbmShipper.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                ShowError("Failed to load shippers.", ex);
            }
        }

        private void LoadProducts()
        {
            try
            {
                DataSet ds = _invoiceDetail.SelectProducts();
                if (ds == null || ds.Tables.Count == 0) return;

                cmbProduct.DataSource = ds.Tables[0];
                cmbProduct.DisplayMember = "PRODUCTNAME";
                cmbProduct.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                ShowError("Failed to load products.", ex);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // INVOICE HEADER — Grid Selection
        // ══════════════════════════════════════════════════════════════════════

        private void dgvDatasource_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvDatasource.Rows[e.RowIndex];

                txtID.Text = GetCellValue(row, "ID");
                txtInvoiceno.Text = GetCellValue(row, "INVOICENO");
                txtUserID.Text = GetCellValue(row, "USERID");

                if (DateTime.TryParse(GetCellValue(row, "INVOICEDATE"), out DateTime invoiceDate))
                    dtDate.Value = invoiceDate;

                cmbShop.SelectedValue = GetCellValue(row, "SHOPID");
                chkActive.Checked = GetCellValue(row, "ACTIVE") == "1";

                SetHeaderMode(FormMode.Update);
                LoadInvoiceDetails(txtID.Text);
            }
            catch (Exception ex)
            {
                ShowError("Failed to populate invoice fields.", ex);
            }
        }

        // Required by Designer.cs — do not remove
        private void dgvDatasource_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // ══════════════════════════════════════════════════════════════════════
        // INVOICE HEADER — Save / Update / Delete
        // ══════════════════════════════════════════════════════════════════════

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateHeader()) return;

            try
            {
                MapHeaderToModel();

                if (_headerMode == FormMode.Add)
                    _invoice.Insert();
                else
                    _invoice.Update();

                SetHeaderMode(FormMode.Add);
                LoadInvoices();
            }
            catch (Exception ex)
            {
                ShowError("Failed to save invoice.", ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearHeaderFields();
            SetHeaderMode(FormMode.Add);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvDatasource.CurrentRow == null) return;

            string invoiceId = GetCellValue(dgvDatasource.CurrentRow, "ID");
            if (string.IsNullOrEmpty(invoiceId)) return;

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this invoice?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _invoice.Id = invoiceId;
                _invoice.Delete();
                LoadInvoices();
            }
            catch (Exception ex)
            {
                ShowError("Failed to delete invoice.", ex);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // INVOICE DETAIL — Grid Selection
        // ══════════════════════════════════════════════════════════════════════

        private void dgvInvoiceDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvInvoiceDetail.CurrentRow == null) return;

            try
            {
                DataGridViewRow row = dgvInvoiceDetail.Rows[e.RowIndex];

                txtInvoicesID.Text = GetCellValue(row, "ID");
                txtInvoice.Text = GetCellValue(row, "INVOICEID");
                txtPrice.Text = GetCellValue(row, "PRICE");
                txtShipPrice.Text = GetCellValue(row, "SHIP_PRICE");
                txtCarPrice.Text = GetCellValue(row, "CAR_SHIP_PRICE");

                cmbProduct.SelectedValue = GetCellValue(row, "PRODUCTID");
                cbmShipper.SelectedValue = GetCellValue(row, "SHIPPERID");
                cmbType.Text = GetCellValue(row, "DELIVERYTPYE");
                cmbStatus.Text = GetCellValue(row, "STATUS");

                chkMove.Checked = GetCellValue(row, "ALREADY_MOVE") == "1";
                chkPaid.Checked = GetCellValue(row, "ALREAD_PAID") == "1";

                SetDetailMode(FormMode.Update);
            }
            catch (Exception ex)
            {
                ShowError("Failed to populate detail fields.", ex);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // INVOICE DETAIL — Save / Update
        // ══════════════════════════════════════════════════════════════════════

        private void bntSaveInvoice_Click(object sender, EventArgs e)
        {
            if (!ValidateDetail()) return;

            try
            {
                MapDetailToModel();

                if (_detailMode == FormMode.Add)
                    _invoiceDetail.Insert();
                else
                    _invoiceDetail.Update();

                LoadInvoiceDetails(txtInvoicesID.Text);
                SetDetailMode(FormMode.Add);
            }
            catch (Exception ex)
            {
                ShowError("Failed to save invoice detail.", ex);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // MAPPING HELPERS
        // ══════════════════════════════════════════════════════════════════════

        private void MapHeaderToModel()
        {
            if (_headerMode == FormMode.Update)
                _invoice.Id = txtID.Text;

            _invoice.InvoiceDate = dtDate.Value.ToString("yyyy-MM-dd");
            _invoice.ShopID = cmbShop.SelectedValue?.ToString();
            _invoice.UserID = txtUserID.Text;
        }

        private void MapDetailToModel()
        {
            if (_detailMode == FormMode.Update)
                _invoiceDetail.Id = txtInvoicesID.Text;

            _invoiceDetail.InvoiceId = txtInvoicesID.Text;
            _invoiceDetail.ProductId = cmbProduct.SelectedValue?.ToString() ?? cmbProduct.Text;
            _invoiceDetail.Price = txtPrice.Text;
            _invoiceDetail.ShipPrice = txtShipPrice.Text;
            _invoiceDetail.CarShipPrice = txtCarPrice.Text;
            _invoiceDetail.ShipperId = cbmShipper.SelectedValue?.ToString() ?? cbmShipper.Text;
            _invoiceDetail.AlreadyMove = chkMove.Checked ? "1" : "0";
            _invoiceDetail.AlreadyPaid = chkPaid.Checked ? "1" : "0";
            _invoiceDetail.DeliveryType = cmbType.Text;
            _invoiceDetail.Status = cmbStatus.Text;
        }

        // ══════════════════════════════════════════════════════════════════════
        // VALIDATION
        // ══════════════════════════════════════════════════════════════════════

        private bool ValidateHeader()
        {
            if (cmbShop.SelectedValue == null)
            {
                ShowWarning("Please select a shop.");
                cmbShop.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtUserID.Text))
            {
                ShowWarning("User ID is required.");
                return false;
            }
            return true;
        }

        private bool ValidateDetail()
        {
            if (string.IsNullOrWhiteSpace(txtInvoicesID.Text) && _detailMode == FormMode.Update)
            {
                ShowWarning("No detail record selected.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out _))
            {
                ShowWarning("Please enter a valid price.");
                txtPrice.Focus();
                return false;
            }
            return true;
        }

        // ══════════════════════════════════════════════════════════════════════
        // UI STATE HELPERS
        // ══════════════════════════════════════════════════════════════════════

        private void SetHeaderMode(FormMode mode)
        {
            _headerMode = mode;
            btnInsert.Text = mode == FormMode.Add ? "Save" : "Update";
        }

        private void SetDetailMode(FormMode mode)
        {
            _detailMode = mode;
            bntSaveInvoice.Text = mode == FormMode.Add ? "Save" : "Update";
        }

        private void ClearHeaderFields()
        {
            txtID.Text = string.Empty;
            txtInvoiceno.Text = string.Empty;
            txtUserID.Text = _userId;
            dtDate.Value = DateTime.Today;
            chkActive.Checked = false;
        }

        // ══════════════════════════════════════════════════════════════════════
        // UTILITY
        // ══════════════════════════════════════════════════════════════════════

        /// <summary>Safely reads a cell value, returning an empty string if null.</summary>
        private static string GetCellValue(DataGridViewRow row, string columnName)
            => row.Cells[columnName].Value?.ToString() ?? string.Empty;

        private static void ShowError(string message, Exception ex)
            => MessageBox.Show($"{message}\n\nDetails: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

        private static void ShowWarning(string message)
            => MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}