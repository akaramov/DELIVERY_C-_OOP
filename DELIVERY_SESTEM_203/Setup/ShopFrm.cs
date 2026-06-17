using DELIVERY_SESTEM_203.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DELIVERY_SESTEM_203.Setup
{
    public partial class ShopFrm : Form
    {
        ShopCls shop = new ShopCls();
        public ShopFrm()
        {
            InitializeComponent();
            loadData();
            Closetext();

        }

        private void loadData()
        {
            dgvdata.DataSource = shop.SelectRecord().Tables[0];
            btnDelete.Enabled = false;
            btnInsert.Enabled = false;
            btnUpdate.Enabled = false;
        }
        private void ClearText()
        {
            txtID.Clear();
            txtName.Clear();
            txtLocation.Clear();
            txtPhone.Clear();
        }
        private void Closetext()
        {
            txtID.Enabled = false;
            txtName.Enabled = false;
            txtLocation.Enabled = false;
            txtPhone.Enabled = false;
        }
        private  void Opentext()
        {
            txtID.Enabled = false;
            txtName.Enabled = true;
            txtLocation.Enabled = true;
            txtPhone.Enabled=true;  
        }
        private void OpenBtn()
        {
           btnUpdate.Enabled = true;
            btnInsert.Enabled = true;
            btnDelete.Enabled = true;
            btnInsert.Enabled = true;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearText();
            txtID.Focus();
            OpenBtn();
            btnUpdate.Enabled = false;
            btnDelete.Enabled= false;
            Opentext();
        }

        private void dgvdata_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtID.Text = dgvdata.CurrentRow.Cells["Id"].Value.ToString();
            txtName.Text=dgvdata.CurrentRow.Cells["SHOPNAME"].Value.ToString();
            txtPhone.Text = dgvdata.CurrentRow.Cells["PHONE"].Value.ToString();
            txtLocation.Text = dgvdata.CurrentRow.Cells["LOCATION"].Value.ToString();
            Opentext();
            OpenBtn();
            btnInsert.Enabled = false;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            shop.Name = txtName.Text;
            shop.Phone = txtPhone.Text;
            shop.Location= txtLocation.Text;
            shop.Insert();
            loadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            shop.Id = txtID.Text;
            shop.Name = txtName.Text;
            shop.Phone = txtPhone.Text;
            shop.Location= txtLocation.Text;
            shop.Update();
            ClearText();
            loadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //txtID.Enabled = true;
            shop.Id = txtID.Text;
            shop.Delete();
            ClearText();
            loadData();
        }
    }
}
