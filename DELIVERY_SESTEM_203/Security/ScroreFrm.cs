using DELIVERY_SESTEM_203.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203.Setup
{
    public partial class ScroreFrm : Form
    {
        Score sc = new Score();
        public ScroreFrm()
        {
            InitializeComponent();
            Closetxt();
        }
        private void Closetxt()
        {
            txtStuID.Enabled = false;
            txtSubjectId.Enabled = false;
            txtMidterm.Enabled = false;
            txtFinal.Enabled = false;
        }
         private void opentxt()
        {
            txtStuID.Enabled = true;
            txtSubjectId.Enabled = true;
            txtMidterm.Enabled = true;
            txtFinal.Enabled = true;
            txtStuID.Focus();
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            txtFinal.Clear();
            txtSubjectId.Clear();
            txtMidterm.Clear();
            txtStuID.Clear();
            txtStuID.Focus();
            opentxt();
            btnLoaddata.PerformClick();
            
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtStuID.Text != "")
            {
                sc.SubjectId = int.Parse(txtSubjectId.Text);
                sc.StudentId = int.Parse(txtStuID.Text);
                sc.Midterm = int.Parse(txtMidterm.Text);
                sc.Final = int.Parse(txtFinal.Text);
                sc.Insert();
                txtFinal.Clear();
                txtSubjectId.Clear();
                txtMidterm.Clear();
                txtStuID.Clear();
                txtStuID.Focus();
                btnLoaddata.PerformClick();
               
            }
            else
            {
                MessageBox.Show("Error" );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if ( txtStuID.Text != "")
            {
                sc.SubjectId = int.Parse(txtSubjectId.Text);
                sc.StudentId = int.Parse(txtStuID.Text);
                sc.Midterm = int.Parse(txtMidterm.Text);
                sc.Final = int.Parse(txtFinal.Text);
                sc.Update();
            }
        }
        private void btnLoaddata_Click(object sender, EventArgs e)
        {
            dgvuser.DataSource = sc.SelectRecord().Tables[0];
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvuser.SelectedRows.Count >0)
            {
                DataGridViewRow row = dgvuser.SelectedRows[0];
                sc.SubjectId = Convert.ToInt32(row.Cells["SubjectId"].Value);
                sc.StudentId = Convert.ToInt32(row.Cells["StudentId"].Value);
                sc.Delete();
                btnLoaddata.PerformClick();
                txtFinal.Clear();
                txtSubjectId.Clear();
                txtMidterm.Clear();
                txtStuID.Clear();
            }
            else
            {
                MessageBox.Show ("Error");
            }
        }
        private void dgvuser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtStuID.Text = dgvuser.CurrentRow.Cells["STUDENTID"].Value.ToString();
            txtSubjectId.Text = dgvuser.CurrentRow.Cells["SUBJECTID"].Value.ToString();
            txtMidterm.Text = dgvuser.CurrentRow.Cells["MIDTERM"].Value.ToString();
            txtFinal.Text = dgvuser.CurrentRow.Cells["FINAL"].Value.ToString();
            opentxt();
        }

        private void dgvuser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
