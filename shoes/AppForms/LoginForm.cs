using shoes.AppExceptions;
using shoes.AppServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace shoes.AppForms
{
    public partial class LoginForm : ParentForm
    {
        public LoginForm()
        {
            InitializeComponent();
            ContextManager.parentForm.SetTitle("Вход");
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            try
            {
                AuthManager.login(loginTextBox.Text, passwordTextBox.Text, this);
            }
            catch (UnauthorizedException ex)
            {
                MessageBox.Show(ex.Message, ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void guestButton_Click(object sender, EventArgs e)
        {
            AuthManager.login("g", "g", this);
        }
    }
}
