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
    public partial class ParentForm : Form
    {
        public ParentForm()
        {
            InitializeComponent();
            HideLogoutButton();
            ContextManager.parentForm = this;
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            AuthManager.logout((ParentForm)((Button)sender).Parent.Parent.Parent);
        }

        public void ShowLogoutButton()
        {
            logoutButton.Visible = true;
        }

        public void HideLogoutButton()
        {
            logoutButton.Visible = false;
        }

        public void SetFullNameAndRole()
        {
            this.fullNameLabel.Text = ContextManager.user.FullName;
            this.roleLabel.Text = ContextManager.user.Role;
        }

        public void SetTitle(string title)
        {
            string tmpTitle = "ООО \"Обувь\": " + title;
            this.Text = tmpTitle;
            this.titleLabel.Text = title;
        }
    }
}
