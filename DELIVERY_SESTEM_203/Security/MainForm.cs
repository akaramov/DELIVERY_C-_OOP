using DELIVERY_SESTEM_203.Report;
using DELIVERY_SESTEM_203.Setup;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203.Security
{
    public partial class MainForm : Form
    {
        string id;
        string name;
        public MainForm(string _name, string _id)
        {
            InitializeComponent();
            this.id = _id;
            this.name = _name;
            toolID.Text = _id;
            toolName.Text = _name; 
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();

        }

        private void shopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShopFrm shop = new ShopFrm();
            shop.StartPosition = FormStartPosition.CenterScreen;
            shop.Show();
        }

        private void inToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Invoice_Information invoice = new Invoice_Information(toolID.Text);
            invoice.StartPosition = FormStartPosition.CenterScreen;
            invoice.Show();
        }

        private void invoiceSamaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void invoiceSamaryToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            InvoiceSummaryRpt invoiceSummary = new InvoiceSummaryRpt();
            invoiceSummary.StartPosition = FormStartPosition.CenterScreen;
            invoiceSummary.Show();
        }
    }
}
