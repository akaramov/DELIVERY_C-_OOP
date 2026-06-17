using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Oracle.ManagedDataAccess.Client; // Using the modern Oracle managed driver

namespace DELIVERY_SESTEM_203.Report
{
    public partial class InvoiceSummaryRpt : Form
    {
        public InvoiceSummaryRpt()
        {
            InitializeComponent();
        }

        private void InvoiceSummaryRpt_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Fetch data from Oracle View using the correct Oracle Client
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM INVOICE_SUMMARY_V", Program.cn);
                DataSet ds = new DataSet();
                da.Fill(ds);

                // 2. Clear old data and set up Local Report
                reportViewer1.ProcessingMode = ProcessingMode.Local;

                // Fixed path to match 'InvoiceSummaryRpt.rdlc' from your Solution Explorer
                reportViewer1.LocalReport.ReportEmbeddedResource = "DELIVERY_SESTEM_203.Report.InvoiceSummaryRpt.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();

                // 3. Bind data (Verify if "DataSet2" matches your RDLC report dataset name exactly)
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables[0]));

                // 4. Refresh the viewer to display data
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            // Keeping this empty or removing it from designer to avoid double-rendering runs
        }
    }
}