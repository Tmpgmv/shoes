using Microsoft.VisualStudio.TestTools.UnitTesting;
using shoes.AppModels;
using shoes.AppServices;
using Shoes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shoes.AppForms
{
    public partial class CreateUpdateOrderForm : ParentForm
    {
        private Order _order;
        public CreateUpdateOrderForm()
        {
            InitializeComponent();
            _order = new Order();
            Program.context.Order.Add(_order);
            statusComboBox.SelectedIndex = 0;
        }

        public CreateUpdateOrderForm(Order order)
        {
            InitializeComponent();
            _order = order;
            FillForm();
        }

        private void CreateUpdateOrderForm_Shown(object sender, EventArgs e)
        {
            FormManager.PrepareForm("Добавить/редактировать заказ", false);
        }

        private void orderBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.orderBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.grablevskiy_shoes1DataSet);

        }

        private void orderBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.orderBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.grablevskiy_shoes1DataSet);

        }

        private void orderBindingNavigatorSaveItem_Click_2(object sender, EventArgs e)
        {
            this.Validate();
            this.orderBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.grablevskiy_shoes1DataSet);

        }

        private int GenerateNextReceiptCode()
        {            
            Order order = Program.context.Order.OrderByDescending(o=>o.ReceiptCode).FirstOrDefault();

            return order.ReceiptCode + 1;
        }

        private void CreateUpdateOrderForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "grablevskiy_shoes1DataSet.User". При необходимости она может быть перемещена или удалена.
            //this.userTableAdapter.Fill(this.grablevskiy_shoes1DataSet.User);
            
            string[] excludedValues = { "a", "c", "m", "g" };            
            userBindingSource.DataSource = Program.context.User.Where(u => !excludedValues.Contains(u.FullName)).ToList();

            // TODO: данная строка кода позволяет загрузить данные в таблицу "grablevskiy_shoes1DataSet.Office". При необходимости она может быть перемещена или удалена.
            this.officeTableAdapter.Fill(this.grablevskiy_shoes1DataSet.Office);            
        }

        private void FillForm()
        {
            // throw new NotImplementedException();
            //if (_order.IdOrder != 0)
            //{
                idOrderLabel1.Text = _order.IdOrder.ToString();
                dateDateTimePicker.Value = _order.Date;
                deliveryDateDateTimePicker.Value = _order.DeliveryDate;
                clientIdComboBox.SelectedValue = _order.ClientId;
                statusComboBox.Text = _order.Status;
            //}
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Иправьте ошибки в форме перед сохранением.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillModelFields();
            try
            {
                Program.context.SaveChanges();
                MessageBox.Show("Данные сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillModelFields()
        {
            _order.OfficeId = (int)officeIdComboBox.SelectedValue;
            _order.ClientId = (int)clientIdComboBox.SelectedValue;
            _order.Date = dateDateTimePicker.Value;
            _order.ReceiptCode = GenerateNextReceiptCode();
            _order.DeliveryDate = deliveryDateDateTimePicker.Value;
            _order.Status = statusComboBox.SelectedItem.ToString();
        }

        private void deliveryDateDateTimePicker_Validating(object sender, CancelEventArgs e)
        {
            if (deliveryDateDateTimePicker.Value.Date < dateDateTimePicker.Value.Date) 
            {
                e.Cancel = true; // PKGH Предотвратить потерю фокуса.
                FormManager.ErrorProvider.SetError(deliveryDateDateTimePicker, "Дата выдачи не может быть меньше даты заказа!");
            }
            else
            {
                FormManager.ErrorProvider.SetError(deliveryDateDateTimePicker, null);
            }
        }
    }
}
