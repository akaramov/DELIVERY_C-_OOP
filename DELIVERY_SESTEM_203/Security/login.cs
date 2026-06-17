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

namespace DELIVERY_SESTEM_203.Security
{
    public partial class login : Form
    {
        LoginCls oLog = new LoginCls();

        public login()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string result = oLog.Login(txtUsername.Text.ToUpper(), txtPassword.Text);
            if (result == "LOGIN SUCCESS")
            {
                MessageBox.Show("LOGIN SUCCESSFULL ! ");
                MainForm main = new MainForm(oLog.userid,txtUsername.Text);
                main.Show();
                this.Hide ();

            }
            else if (result == "INVALID PASSWORD")
            {
                MessageBox.Show("INVALID PASSWORD Please Try Again!");
                txtPassword.Text = "";
                txtPassword.Focus();
            }
            else
            {
                MessageBox.Show("INVALID USERNAME Please Try Again!");
                txtUsername.Text = "";
                txtUsername.Focus();
            }
        }

        private void login_Load(object sender, EventArgs e)
        {
            AcceptButton = btnLogin;
        }
    }
}
