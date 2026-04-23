using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace validationAndVerifation
{
    public partial class Form1 : Form
    {
        public string uname = "shihan";
        public string pass = "1234";
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnLogin(object sender, EventArgs e)
        {

            lblerrorUname.Text = lblerrorPassword.Text = "";
            if (string.IsNullOrEmpty(txtUname.Text))
            {
                lblerrorUname.Text = "please enter your Name";
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                lblerrorPassword.Text = "please enter your Password";
            }

            //for verification

            if (txtUname.Text != "" && txtPassword.Text != "")
            {
                if (txtUname.Text == uname && txtPassword.Text == pass)
                {
                    MessageBox.Show("Successfully loged in","successfull");
                    Home h1 = new Home(txtUname.Text);
                    h1.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Plese enter a valid Username and Password","Error");
                }
            }
        }
    }
}
