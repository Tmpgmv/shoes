using shoes.AppControls;
using shoes.AppModels;
using shoes.AppServices;
using Shoes;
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
    public partial class OrderForm : ParentForm
    {
        public OrderForm()
        {
            InitializeComponent();
            HideAddOrderButton();
        }

        private void HideAddOrderButton()
        {            
            addOrderButton.Visible = ContextManager.user.Role == "Администратор";
        }

        private void OrderForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void OrderForm_Shown(object sender, EventArgs e)
        {
            FormManager.PrepareForm("Заказы");
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ContextManager.productForm.Show();
        }

        private void addOrderButton_Click(object sender, EventArgs e)
        {
            CreateUpdateOrderForm createUpdateOrder = new CreateUpdateOrderForm();
            DialogResult orderSaved = createUpdateOrder.ShowDialog();

            if (orderSaved == DialogResult.OK)
            {
                RefreshOrderList();
            }
        }


        public void RefreshOrderList()
        {            
            ClearOrders();
            ShowOrders();
        }

        private void ClearOrders()
        {
            flowLayoutPanel1.Controls.Clear();
        }

        private void ShowOrders()
        {
            List<Order> orders = Program.context.Order.OrderBy(o => o.Date).ToList();
            foreach (Order order in orders)
            {
                flowLayoutPanel1.Controls.Add(new OrderUserControl(order));
            }
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            RefreshOrderList();
        }
    }
}
