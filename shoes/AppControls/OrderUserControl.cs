using shoes.AppForms;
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

namespace shoes.AppControls
{
    public partial class OrderUserControl : UserControl
    {
        private Order _order;
        public OrderUserControl(Order order)
        {
            InitializeComponent();            
            _order = order;
            ShowData();
            HideDeleteButton();
        }

        private void HideDeleteButton()
        {
            deleteButton.Visible = ContextManager.user.Role == "Администратор";
        }

        private void ShowData()
        {
            orderIdlabel.Text = "ID: " + _order.IdOrder.ToString();
            deliveryDateLabel.Text = string.Format("{0:dd.MM.yyyy}", _order.DeliveryDate); ;
            orderDateLabel.Text = "Дата заказа: " + string.Format("{0:dd.MM.yyyy}", _order.Date);
            officeLabel.Text = "Адрес пункта выдачи: " + _order.Office.Address;
            statusLabel.Text = "Статус заказа: " + _order.Status;            
        }

        private void deleteOrderButton_Click(object sender, EventArgs e)
        {
            DialogResult toBeDeleted = MessageBox.Show("Удалить?", "Удалить?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (toBeDeleted == DialogResult.OK)
            {
                try
                {
                    Program.context.Order.Remove(_order);
                    Program.context.SaveChanges();
                    MessageBox.Show("Удалено", "Удалено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ContextManager.orderForm.RefreshOrderList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось удалить заказ.",
                        "Не удалось удалить заказ.",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void order_Click(object sender, EventArgs e)
        {
            if (ContextManager.user.Role != "Администратор")
            {
                return;
            }

            CreateUpdateOrderForm createUpdateOrder = new CreateUpdateOrderForm(_order);
            DialogResult orderSaved = createUpdateOrder.ShowDialog();

            if (orderSaved == DialogResult.OK)
            {
                ContextManager.orderForm.RefreshOrderList();
            }
        }

    }
}
