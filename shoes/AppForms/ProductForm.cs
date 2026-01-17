using shoes.AppServices;
using Shoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using shoes.AppModels;
using shoes.AppControls;
using System.Data.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;

namespace shoes.AppForms
{
    internal class ProductForm : ParentForm
    {
        private List<Product> _products;
        private GroupBox sort;
        private RadioButton moreFirst;
        private RadioButton fewerFirst;
        private Button ordersButton;
        private Button addProductButton;
        private Label label2;
        private TextBox search;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel1;
        private grablevskiy_shoes1DataSet grablevskiy_shoes1DataSet;
        private BindingSource supplierBindingSource;
        private System.ComponentModel.IContainer components;
        private grablevskiy_shoes1DataSetTableAdapters.SupplierTableAdapter supplierTableAdapter;
        private grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private ComboBox supplierComboBox;
        private Panel advancedPanel;
        private SplitContainer splitContainer2;

        public ProductForm()
        {
            InitializeComponent();
        }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.addProductButton = new System.Windows.Forms.Button();
            this.ordersButton = new System.Windows.Forms.Button();
            this.advancedPanel = new System.Windows.Forms.Panel();
            this.search = new System.Windows.Forms.TextBox();
            this.sort = new System.Windows.Forms.GroupBox();
            this.moreFirst = new System.Windows.Forms.RadioButton();
            this.fewerFirst = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.supplierComboBox = new System.Windows.Forms.ComboBox();
            this.supplierBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.grablevskiy_shoes1DataSet = new shoes.grablevskiy_shoes1DataSet();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.supplierTableAdapter = new shoes.grablevskiy_shoes1DataSetTableAdapters.SupplierTableAdapter();
            this.tableAdapterManager = new shoes.grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.advancedPanel.SuspendLayout();
            this.sort.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.supplierBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grablevskiy_shoes1DataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.splitContainer1.SplitterDistance = 76;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.AutoScroll = true;
            this.splitContainer2.Panel1.Controls.Add(this.addProductButton);
            this.splitContainer2.Panel1.Controls.Add(this.ordersButton);
            this.splitContainer2.Panel1.Controls.Add(this.advancedPanel);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.flowLayoutPanel1);
            this.splitContainer2.Size = new System.Drawing.Size(800, 350);
            this.splitContainer2.SplitterDistance = 46;
            this.splitContainer2.TabIndex = 0;
            // 
            // addProductButton
            // 
            this.addProductButton.Location = new System.Drawing.Point(603, 13);
            this.addProductButton.Name = "addProductButton";
            this.addProductButton.Size = new System.Drawing.Size(92, 23);
            this.addProductButton.TabIndex = 12;
            this.addProductButton.Text = "Добавить товар";
            this.addProductButton.UseVisualStyleBackColor = true;
            this.addProductButton.Visible = false;
            this.addProductButton.Click += new System.EventHandler(this.addProductButton_Click);
            // 
            // ordersButton
            // 
            this.ordersButton.Location = new System.Drawing.Point(701, 13);
            this.ordersButton.Name = "ordersButton";
            this.ordersButton.Size = new System.Drawing.Size(92, 23);
            this.ordersButton.TabIndex = 13;
            this.ordersButton.Text = "Заказы";
            this.ordersButton.UseVisualStyleBackColor = true;
            this.ordersButton.Visible = false;
            this.ordersButton.Click += new System.EventHandler(this.ordersButton_Click);
            // 
            // advancedPanel
            // 
            this.advancedPanel.Controls.Add(this.search);
            this.advancedPanel.Controls.Add(this.sort);
            this.advancedPanel.Controls.Add(this.label2);
            this.advancedPanel.Controls.Add(this.label1);
            this.advancedPanel.Controls.Add(this.supplierComboBox);
            this.advancedPanel.Location = new System.Drawing.Point(4, 4);
            this.advancedPanel.Name = "advancedPanel";
            this.advancedPanel.Size = new System.Drawing.Size(559, 40);
            this.advancedPanel.TabIndex = 0;
            this.advancedPanel.Visible = false;
            // 
            // search
            // 
            this.search.Location = new System.Drawing.Point(453, 14);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(100, 20);
            this.search.TabIndex = 10;
            this.search.TextChanged += new System.EventHandler(this.search_TextChanged);
            // 
            // sort
            // 
            this.sort.Controls.Add(this.moreFirst);
            this.sort.Controls.Add(this.fewerFirst);
            this.sort.Location = new System.Drawing.Point(3, 3);
            this.sort.Name = "sort";
            this.sort.Size = new System.Drawing.Size(171, 33);
            this.sort.TabIndex = 7;
            this.sort.TabStop = false;
            this.sort.Text = "Количество на складе";
            // 
            // moreFirst
            // 
            this.moreFirst.AutoSize = true;
            this.moreFirst.Checked = true;
            this.moreFirst.Location = new System.Drawing.Point(91, 13);
            this.moreFirst.Name = "moreFirst";
            this.moreFirst.Size = new System.Drawing.Size(61, 18);
            this.moreFirst.TabIndex = 1;
            this.moreFirst.TabStop = true;
            this.moreFirst.Text = "Больше";
            this.moreFirst.UseVisualStyleBackColor = true;
            this.moreFirst.CheckedChanged += new System.EventHandler(this.moreFirst_CheckedChanged);
            // 
            // fewerFirst
            // 
            this.fewerFirst.AutoSize = true;
            this.fewerFirst.Location = new System.Drawing.Point(7, 13);
            this.fewerFirst.Name = "fewerFirst";
            this.fewerFirst.Size = new System.Drawing.Size(64, 18);
            this.fewerFirst.TabIndex = 0;
            this.fewerFirst.Text = "Меньше";
            this.fewerFirst.UseVisualStyleBackColor = true;
            this.fewerFirst.CheckedChanged += new System.EventHandler(this.fewerFirst_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(416, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 14);
            this.label2.TabIndex = 11;
            this.label2.Text = "Поиск";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(186, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 14);
            this.label1.TabIndex = 9;
            this.label1.Text = "Поставщик";
            // 
            // supplierComboBox
            // 
            this.supplierComboBox.DataSource = this.supplierBindingSource;
            this.supplierComboBox.DisplayMember = "SupplierName";
            this.supplierComboBox.FormattingEnabled = true;
            this.supplierComboBox.Location = new System.Drawing.Point(246, 13);
            this.supplierComboBox.Name = "supplierComboBox";
            this.supplierComboBox.Size = new System.Drawing.Size(158, 22);
            this.supplierComboBox.TabIndex = 13;
            this.supplierComboBox.ValueMember = "IdSupplier";
            this.supplierComboBox.SelectedIndexChanged += new System.EventHandler(this.supplierComboBox_SelectedIndexChanged);
            // 
            // supplierBindingSource
            // 
            this.supplierBindingSource.DataMember = "Supplier";
            this.supplierBindingSource.DataSource = this.grablevskiy_shoes1DataSet;
            // 
            // grablevskiy_shoes1DataSet
            // 
            this.grablevskiy_shoes1DataSet.DataSetName = "grablevskiy_shoes1DataSet";
            this.grablevskiy_shoes1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 20);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(800, 300);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // supplierTableAdapter
            // 
            this.supplierTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ManufacturerTableAdapter = null;
            this.tableAdapterManager.OfficeTableAdapter = null;
            this.tableAdapterManager.OrderProductTableAdapter = null;
            this.tableAdapterManager.OrderTableAdapter = null;
            this.tableAdapterManager.ProductTableAdapter = null;
            this.tableAdapterManager.SupplierTableAdapter = this.supplierTableAdapter;
            this.tableAdapterManager.UpdateOrder = shoes.grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UserTableAdapter = null;
            // 
            // ProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "ProductForm";
            this.Text = "ProductForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ProductForm_FormClosed);
            this.Load += new System.EventHandler(this.ProductForm_Load);
            this.Shown += new System.EventHandler(this.ProductForm_Shown);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.advancedPanel.ResumeLayout(false);
            this.advancedPanel.PerformLayout();
            this.sort.ResumeLayout(false);
            this.sort.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.supplierBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grablevskiy_shoes1DataSet)).EndInit();
            this.ResumeLayout(false);

        }

        private void ProductForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void ProductForm_Shown(object sender, EventArgs e)
        {
            FormManager.PrepareForm("Товары");
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            SelectProducts();
            ShowAdvancedPanel();
            ShowAddProductButton();
            ShowOrdersButton();
            ShowProducts();
            FillSupplier();

        }

        private void ShowOrdersButton()
        {
            if (ContextManager.user.Role == "Администратор" || ContextManager.user.Role == "Менеджер")
            {
                ordersButton.Visible = true;
            }
        }

        private void ShowAddProductButton()
            {
                if (ContextManager.user.Role == "Администратор")
                {
                    addProductButton.Visible = true;
                }
            }

        /// <summary>
        /// Только менеджер и администратор могут сортировать, фильтровать и искать товары.
        /// </summary>
        private void ShowAdvancedPanel()
        {
            if (ContextManager.user.Role == "Администратор" || ContextManager.user.Role == "Менеджер") { 
                advancedPanel.Visible = true;
            }
        }

        private void ClearProducts() 
        {
            flowLayoutPanel1.Controls.Clear();
        }

        private void ShowProducts()
        {
            foreach (Product product in _products)
            {
                flowLayoutPanel1.Controls.Add(new shoes.AppControls.ProductUserControl(product));
            }
        }

        private void SelectProducts()
        {
            string searchInput = search.Text.Trim();

            bool fewerFirstInput = fewerFirst.Checked;

            int supplierId = GetSupplierId();

            IQueryable<Product> tmpProducts = Program.context.Product;

            if (searchInput != "")
            {
                tmpProducts = tmpProducts.Where(obj => DbFunctions.Like(obj.Sku, "%" + searchInput + "%")
                || DbFunctions.Like(obj.ProductName, "%" + searchInput + "%")
                || DbFunctions.Like(obj.UnitOfMeasurement, "%" + searchInput + "%")
                || DbFunctions.Like(obj.Category, "%" + searchInput + "%")
                || DbFunctions.Like(obj.Description, "%" + searchInput + "%")
                || DbFunctions.Like(obj.Photo, "%" + searchInput + "%")
                );
            }

            if (fewerFirstInput)
            {
                tmpProducts = tmpProducts.OrderBy(p => p.Stock);
            }
            else
            {
                // PKGH 
                // Кнопки "Больше" и "Меньше" объединены в группу. При этом "Больше" по умолчанию включена.
                // Поэтому здесь не может быть значение false.
                Debug.Assert(moreFirst.Checked);                
                tmpProducts = tmpProducts.OrderByDescending(p => p.Stock);
            }

            if (supplierId > 0) // PKGH 0 - "Все поставщики".
            {
                tmpProducts = tmpProducts.Where(p => p.SupplierId == supplierId);
            }

            _products = tmpProducts.ToList();
        }

        private int GetSupplierId()
        {            
            int id = 0;
            var selected = supplierComboBox.SelectedItem;

            if (selected != null)
            {
                id = ((shoes.AppModels.Supplier)selected).IdSupplier;
            }

            return id;
        }

        public void RefreshProductList()
        {
            ClearProducts();
            SelectProducts();
            ShowProducts();
        }

        private void FillSupplier()
        {
            List<Supplier> suppliers = Program.context.Supplier.OrderBy(s => s.SupplierName).ToList();
            Supplier supplier = new Supplier();
            supplier.SupplierName = "Все поставщики";
            suppliers.Insert(0, supplier);

            supplierBindingSource.DataSource = suppliers;
        }



        private void fewerFirst_CheckedChanged(object sender, EventArgs e)
        {
            RefreshProductList();
        }

        private void moreFirst_CheckedChanged(object sender, EventArgs e)
        {
            RefreshProductList();
        }

        private void supplierComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshProductList();
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            RefreshProductList();
        }

        private void addProductButton_Click(object sender, EventArgs e)
        {
            CreateUpdateProductForm createUpdateProduct = new CreateUpdateProductForm();
            DialogResult productSaved = createUpdateProduct.ShowDialog();

            if (productSaved == DialogResult.OK)
            {
                RefreshProductList();
            }
        }

        private void ordersButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            OrderForm orderForm = new OrderForm();            
            ContextManager.orderForm = orderForm;
            orderForm.Show();
        }
    }
}
