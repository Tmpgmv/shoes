namespace shoes.AppForms
{
    partial class CreateUpdateProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label skuLabel;
            System.Windows.Forms.Label unitOfMeasurementLabel;
            System.Windows.Forms.Label priceLabel;
            System.Windows.Forms.Label supplierIdLabel;
            System.Windows.Forms.Label manufacturerIdLabel;
            System.Windows.Forms.Label categoryLabel;
            System.Windows.Forms.Label discountLabel;
            System.Windows.Forms.Label stockLabel;
            System.Windows.Forms.Label descriptionLabel;
            System.Windows.Forms.Label photoLabel;
            System.Windows.Forms.Label productNameLabel;
            this.saveProductButton = new System.Windows.Forms.Button();
            this.grablevskiy_shoes1DataSet = new shoes.grablevskiy_shoes1DataSet();
            this.productBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productTableAdapter = new shoes.grablevskiy_shoes1DataSetTableAdapters.ProductTableAdapter();
            this.tableAdapterManager = new shoes.grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager();
            this.skuTextBox = new System.Windows.Forms.TextBox();
            this.productNameComboBox = new System.Windows.Forms.ComboBox();
            this.unitOfMeasurementComboBox = new System.Windows.Forms.ComboBox();
            this.priceTextBox = new System.Windows.Forms.TextBox();
            this.supplierIdComboBox = new System.Windows.Forms.ComboBox();
            this.supplierBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.manufacturerIdComboBox = new System.Windows.Forms.ComboBox();
            this.manufacturerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoryComboBox = new System.Windows.Forms.ComboBox();
            this.discountNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.stockNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.photoTextBox = new System.Windows.Forms.TextBox();
            this.supplierTableAdapter = new shoes.grablevskiy_shoes1DataSetTableAdapters.SupplierTableAdapter();
            this.manufacturerTableAdapter = new shoes.grablevskiy_shoes1DataSetTableAdapters.ManufacturerTableAdapter();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.openFileDialogButton = new System.Windows.Forms.Button();
            skuLabel = new System.Windows.Forms.Label();
            unitOfMeasurementLabel = new System.Windows.Forms.Label();
            priceLabel = new System.Windows.Forms.Label();
            supplierIdLabel = new System.Windows.Forms.Label();
            manufacturerIdLabel = new System.Windows.Forms.Label();
            categoryLabel = new System.Windows.Forms.Label();
            discountLabel = new System.Windows.Forms.Label();
            stockLabel = new System.Windows.Forms.Label();
            descriptionLabel = new System.Windows.Forms.Label();
            photoLabel = new System.Windows.Forms.Label();
            productNameLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grablevskiy_shoes1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.supplierBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.manufacturerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.openFileDialogButton);
            this.splitContainer1.Panel2.Controls.Add(this.skuTextBox);
            this.splitContainer1.Panel2.Controls.Add(this.productNameComboBox);
            this.splitContainer1.Panel2.Controls.Add(this.unitOfMeasurementComboBox);
            this.splitContainer1.Panel2.Controls.Add(this.priceTextBox);
            this.splitContainer1.Panel2.Controls.Add(this.supplierIdComboBox);
            this.splitContainer1.Panel2.Controls.Add(this.manufacturerIdComboBox);
            this.splitContainer1.Panel2.Controls.Add(this.categoryComboBox);
            this.splitContainer1.Panel2.Controls.Add(this.discountNumericUpDown);
            this.splitContainer1.Panel2.Controls.Add(this.stockNumericUpDown);
            this.splitContainer1.Panel2.Controls.Add(this.descriptionTextBox);
            this.splitContainer1.Panel2.Controls.Add(this.photoTextBox);
            this.splitContainer1.Panel2.Controls.Add(skuLabel);
            this.splitContainer1.Panel2.Controls.Add(productNameLabel);
            this.splitContainer1.Panel2.Controls.Add(unitOfMeasurementLabel);
            this.splitContainer1.Panel2.Controls.Add(priceLabel);
            this.splitContainer1.Panel2.Controls.Add(supplierIdLabel);
            this.splitContainer1.Panel2.Controls.Add(manufacturerIdLabel);
            this.splitContainer1.Panel2.Controls.Add(categoryLabel);
            this.splitContainer1.Panel2.Controls.Add(discountLabel);
            this.splitContainer1.Panel2.Controls.Add(stockLabel);
            this.splitContainer1.Panel2.Controls.Add(descriptionLabel);
            this.splitContainer1.Panel2.Controls.Add(photoLabel);
            this.splitContainer1.Panel2.Controls.Add(this.saveProductButton);
            this.splitContainer1.Size = new System.Drawing.Size(1200, 611);
            this.splitContainer1.SplitterDistance = 105;
            // 
            // skuLabel
            // 
            skuLabel.AutoSize = true;
            skuLabel.Location = new System.Drawing.Point(339, 22);
            skuLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            skuLabel.Name = "skuLabel";
            skuLabel.Size = new System.Drawing.Size(71, 19);
            skuLabel.TabIndex = 22;
            skuLabel.Text = "Артикул:";
            // 
            // unitOfMeasurementLabel
            // 
            unitOfMeasurementLabel.AutoSize = true;
            unitOfMeasurementLabel.Location = new System.Drawing.Point(339, 95);
            unitOfMeasurementLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            unitOfMeasurementLabel.Name = "unitOfMeasurementLabel";
            unitOfMeasurementLabel.Size = new System.Drawing.Size(150, 19);
            unitOfMeasurementLabel.TabIndex = 26;
            unitOfMeasurementLabel.Text = "Единица измерения:";
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Location = new System.Drawing.Point(339, 133);
            priceLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new System.Drawing.Size(49, 19);
            priceLabel.TabIndex = 28;
            priceLabel.Text = "Цена:";
            // 
            // supplierIdLabel
            // 
            supplierIdLabel.AutoSize = true;
            supplierIdLabel.Location = new System.Drawing.Point(339, 168);
            supplierIdLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            supplierIdLabel.Name = "supplierIdLabel";
            supplierIdLabel.Size = new System.Drawing.Size(94, 19);
            supplierIdLabel.TabIndex = 30;
            supplierIdLabel.Text = "Поставщик:";
            // 
            // manufacturerIdLabel
            // 
            manufacturerIdLabel.AutoSize = true;
            manufacturerIdLabel.Location = new System.Drawing.Point(339, 206);
            manufacturerIdLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            manufacturerIdLabel.Name = "manufacturerIdLabel";
            manufacturerIdLabel.Size = new System.Drawing.Size(123, 19);
            manufacturerIdLabel.TabIndex = 32;
            manufacturerIdLabel.Text = "Производитель:";
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Location = new System.Drawing.Point(339, 244);
            categoryLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new System.Drawing.Size(137, 19);
            categoryLabel.TabIndex = 34;
            categoryLabel.Text = "Категория товара:";
            // 
            // discountLabel
            // 
            discountLabel.AutoSize = true;
            discountLabel.Location = new System.Drawing.Point(339, 278);
            discountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            discountLabel.Name = "discountLabel";
            discountLabel.Size = new System.Drawing.Size(165, 19);
            discountLabel.TabIndex = 36;
            discountLabel.Text = "Действующая скидка:";
            // 
            // stockLabel
            // 
            stockLabel.AutoSize = true;
            stockLabel.Location = new System.Drawing.Point(339, 314);
            stockLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            stockLabel.Name = "stockLabel";
            stockLabel.Size = new System.Drawing.Size(135, 19);
            stockLabel.TabIndex = 38;
            stockLabel.Text = "Кол-во на складе:";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new System.Drawing.Point(339, 353);
            descriptionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new System.Drawing.Size(131, 19);
            descriptionLabel.TabIndex = 40;
            descriptionLabel.Text = "Описание товара:";
            // 
            // photoLabel
            // 
            photoLabel.AutoSize = true;
            photoLabel.Location = new System.Drawing.Point(339, 388);
            photoLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            photoLabel.Name = "photoLabel";
            photoLabel.Size = new System.Drawing.Size(52, 19);
            photoLabel.TabIndex = 42;
            photoLabel.Text = "Фото:";
            // 
            // productNameLabel
            // 
            productNameLabel.AutoSize = true;
            productNameLabel.Location = new System.Drawing.Point(339, 57);
            productNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            productNameLabel.Name = "productNameLabel";
            productNameLabel.Size = new System.Drawing.Size(166, 19);
            productNameLabel.TabIndex = 24;
            productNameLabel.Text = "Наименование товара:";
            // 
            // saveProductButton
            // 
            this.saveProductButton.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.saveProductButton.Location = new System.Drawing.Point(338, 422);
            this.saveProductButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.saveProductButton.Name = "saveProductButton";
            this.saveProductButton.Size = new System.Drawing.Size(597, 31);
            this.saveProductButton.TabIndex = 22;
            this.saveProductButton.Text = "Сохранить";
            this.saveProductButton.UseVisualStyleBackColor = false;
            this.saveProductButton.Click += new System.EventHandler(this.saveProductButton_Click);
            // 
            // grablevskiy_shoes1DataSet
            // 
            this.grablevskiy_shoes1DataSet.DataSetName = "grablevskiy_shoes1DataSet";
            this.grablevskiy_shoes1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productBindingSource
            // 
            this.productBindingSource.DataMember = "Product";
            this.productBindingSource.DataSource = this.grablevskiy_shoes1DataSet;
            // 
            // productTableAdapter
            // 
            this.productTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ManufacturerTableAdapter = null;
            this.tableAdapterManager.OfficeTableAdapter = null;
            this.tableAdapterManager.OrderProductTableAdapter = null;
            this.tableAdapterManager.OrderTableAdapter = null;
            this.tableAdapterManager.ProductTableAdapter = this.productTableAdapter;
            this.tableAdapterManager.SupplierTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = shoes.grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UserTableAdapter = null;
            // 
            // skuTextBox
            // 
            this.skuTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productBindingSource, "Sku", true));
            this.skuTextBox.Location = new System.Drawing.Point(510, 14);
            this.skuTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.skuTextBox.Name = "skuTextBox";
            this.skuTextBox.Size = new System.Drawing.Size(422, 26);
            this.skuTextBox.TabIndex = 43;
            this.skuTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.skuTextBox_Validating);
            // 
            // productNameComboBox
            // 
            this.productNameComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productBindingSource, "ProductName", true));
            this.productNameComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.productNameComboBox.FormattingEnabled = true;
            this.productNameComboBox.Items.AddRange(new object[] {
            "Ботинки",
            "Кеды",
            "Кроссовки",
            "Полуботинки",
            "Сапоги",
            "Тапочки",
            "Туфли"});
            this.productNameComboBox.Location = new System.Drawing.Point(510, 49);
            this.productNameComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.productNameComboBox.Name = "productNameComboBox";
            this.productNameComboBox.Size = new System.Drawing.Size(422, 27);
            this.productNameComboBox.TabIndex = 45;
            this.productNameComboBox.Validating += new System.ComponentModel.CancelEventHandler(this.productNameComboBox_Validating);
            // 
            // unitOfMeasurementComboBox
            // 
            this.unitOfMeasurementComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productBindingSource, "UnitOfMeasurement", true));
            this.unitOfMeasurementComboBox.DisplayMember = "шт.";
            this.unitOfMeasurementComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.unitOfMeasurementComboBox.FormattingEnabled = true;
            this.unitOfMeasurementComboBox.Items.AddRange(new object[] {
            "шт."});
            this.unitOfMeasurementComboBox.Location = new System.Drawing.Point(510, 87);
            this.unitOfMeasurementComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.unitOfMeasurementComboBox.Name = "unitOfMeasurementComboBox";
            this.unitOfMeasurementComboBox.Size = new System.Drawing.Size(422, 27);
            this.unitOfMeasurementComboBox.TabIndex = 47;
            this.unitOfMeasurementComboBox.Validating += new System.ComponentModel.CancelEventHandler(this.unitOfMeasurementComboBox_Validating);
            // 
            // priceTextBox
            // 
            this.priceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productBindingSource, "Price", true));
            this.priceTextBox.Location = new System.Drawing.Point(510, 125);
            this.priceTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.priceTextBox.Name = "priceTextBox";
            this.priceTextBox.Size = new System.Drawing.Size(422, 26);
            this.priceTextBox.TabIndex = 49;
            this.priceTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.priceTextBox_Validating);
            // 
            // supplierIdComboBox
            // 
            this.supplierIdComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productBindingSource, "SupplierId", true));
            this.supplierIdComboBox.DataSource = this.supplierBindingSource;
            this.supplierIdComboBox.DisplayMember = "SupplierName";
            this.supplierIdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.supplierIdComboBox.FormattingEnabled = true;
            this.supplierIdComboBox.Location = new System.Drawing.Point(510, 160);
            this.supplierIdComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.supplierIdComboBox.Name = "supplierIdComboBox";
            this.supplierIdComboBox.Size = new System.Drawing.Size(422, 27);
            this.supplierIdComboBox.TabIndex = 51;
            this.supplierIdComboBox.ValueMember = "IdSupplier";
            this.supplierIdComboBox.Validating += new System.ComponentModel.CancelEventHandler(this.supplierIdComboBox_Validating);
            // 
            // supplierBindingSource
            // 
            this.supplierBindingSource.DataMember = "Supplier";
            this.supplierBindingSource.DataSource = this.grablevskiy_shoes1DataSet;
            // 
            // manufacturerIdComboBox
            // 
            this.manufacturerIdComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productBindingSource, "ManufacturerId", true));
            this.manufacturerIdComboBox.DataSource = this.manufacturerBindingSource;
            this.manufacturerIdComboBox.DisplayMember = "ManufacturerName";
            this.manufacturerIdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.manufacturerIdComboBox.FormattingEnabled = true;
            this.manufacturerIdComboBox.Location = new System.Drawing.Point(510, 198);
            this.manufacturerIdComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.manufacturerIdComboBox.Name = "manufacturerIdComboBox";
            this.manufacturerIdComboBox.Size = new System.Drawing.Size(422, 27);
            this.manufacturerIdComboBox.TabIndex = 53;
            this.manufacturerIdComboBox.ValueMember = "IdManufacturer";
            this.manufacturerIdComboBox.Validating += new System.ComponentModel.CancelEventHandler(this.manufacturerIdComboBox_Validating);
            // 
            // manufacturerBindingSource
            // 
            this.manufacturerBindingSource.DataMember = "Manufacturer";
            this.manufacturerBindingSource.DataSource = this.grablevskiy_shoes1DataSet;
            // 
            // categoryComboBox
            // 
            this.categoryComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productBindingSource, "Category", true));
            this.categoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categoryComboBox.FormattingEnabled = true;
            this.categoryComboBox.Items.AddRange(new object[] {
            "Женская обувь",
            "Мужская обувь"});
            this.categoryComboBox.Location = new System.Drawing.Point(510, 236);
            this.categoryComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.categoryComboBox.Name = "categoryComboBox";
            this.categoryComboBox.Size = new System.Drawing.Size(422, 27);
            this.categoryComboBox.TabIndex = 55;
            this.categoryComboBox.Validating += new System.ComponentModel.CancelEventHandler(this.categoryComboBox_Validating);
            // 
            // discountNumericUpDown
            // 
            this.discountNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productBindingSource, "Discount", true));
            this.discountNumericUpDown.Location = new System.Drawing.Point(510, 274);
            this.discountNumericUpDown.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.discountNumericUpDown.Name = "discountNumericUpDown";
            this.discountNumericUpDown.Size = new System.Drawing.Size(424, 26);
            this.discountNumericUpDown.TabIndex = 57;
            // 
            // stockNumericUpDown
            // 
            this.stockNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productBindingSource, "Stock", true));
            this.stockNumericUpDown.Location = new System.Drawing.Point(510, 309);
            this.stockNumericUpDown.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.stockNumericUpDown.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.stockNumericUpDown.Name = "stockNumericUpDown";
            this.stockNumericUpDown.Size = new System.Drawing.Size(424, 26);
            this.stockNumericUpDown.TabIndex = 59;
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productBindingSource, "Description", true));
            this.descriptionTextBox.Location = new System.Drawing.Point(510, 345);
            this.descriptionTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(422, 26);
            this.descriptionTextBox.TabIndex = 61;
            this.descriptionTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.descriptionTextBox_Validating);
            // 
            // photoTextBox
            // 
            this.photoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productBindingSource, "Photo", true));
            this.photoTextBox.Enabled = false;
            this.photoTextBox.Location = new System.Drawing.Point(510, 380);
            this.photoTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.photoTextBox.Name = "photoTextBox";
            this.photoTextBox.Size = new System.Drawing.Size(256, 26);
            this.photoTextBox.TabIndex = 63;
            // 
            // supplierTableAdapter
            // 
            this.supplierTableAdapter.ClearBeforeFill = true;
            // 
            // manufacturerTableAdapter
            // 
            this.manufacturerTableAdapter.ClearBeforeFill = true;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // openFileDialogButton
            // 
            this.openFileDialogButton.Location = new System.Drawing.Point(778, 377);
            this.openFileDialogButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.openFileDialogButton.Name = "openFileDialogButton";
            this.openFileDialogButton.Size = new System.Drawing.Size(156, 31);
            this.openFileDialogButton.TabIndex = 64;
            this.openFileDialogButton.Text = "Файл";
            this.openFileDialogButton.UseVisualStyleBackColor = true;
            this.openFileDialogButton.Click += new System.EventHandler(this.openFileDialogButton_Click);
            // 
            // CreateUpdateProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 611);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "CreateUpdateProduct";
            this.Text = "CreateUpdateProduct";
            this.Load += new System.EventHandler(this.CreateUpdateProduct_Load);
            this.Shown += new System.EventHandler(this.CreateUpdateProduct_Shown);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grablevskiy_shoes1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.supplierBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.manufacturerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockNumericUpDown)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button saveProductButton;
        private grablevskiy_shoes1DataSet grablevskiy_shoes1DataSet;
        private System.Windows.Forms.BindingSource productBindingSource;
        private grablevskiy_shoes1DataSetTableAdapters.ProductTableAdapter productTableAdapter;
        private grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox skuTextBox;
        private System.Windows.Forms.ComboBox productNameComboBox;
        private System.Windows.Forms.ComboBox unitOfMeasurementComboBox;
        private System.Windows.Forms.TextBox priceTextBox;
        private System.Windows.Forms.ComboBox supplierIdComboBox;
        private System.Windows.Forms.ComboBox manufacturerIdComboBox;
        private System.Windows.Forms.ComboBox categoryComboBox;
        private System.Windows.Forms.NumericUpDown discountNumericUpDown;
        private System.Windows.Forms.NumericUpDown stockNumericUpDown;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.TextBox photoTextBox;
        private System.Windows.Forms.BindingSource supplierBindingSource;
        private grablevskiy_shoes1DataSetTableAdapters.SupplierTableAdapter supplierTableAdapter;
        private System.Windows.Forms.BindingSource manufacturerBindingSource;
        private grablevskiy_shoes1DataSetTableAdapters.ManufacturerTableAdapter manufacturerTableAdapter;
        private System.Windows.Forms.Button openFileDialogButton;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}