namespace shoes.AppControls
{
    partial class ProductUserControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.photo = new System.Windows.Forms.PictureBox();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.oldPrice = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.stock = new System.Windows.Forms.Label();
            this.unitOfMeasurement = new System.Windows.Forms.Label();
            this.price = new System.Windows.Forms.Label();
            this.supplier = new System.Windows.Forms.Label();
            this.manufacturer = new System.Windows.Forms.Label();
            this.description = new System.Windows.Forms.Label();
            this.categoryProductName = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.discount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.idLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.photo)).BeginInit();
            this.mainPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // photo
            // 
            this.photo.Location = new System.Drawing.Point(20, 20);
            this.photo.Name = "photo";
            this.photo.Size = new System.Drawing.Size(105, 105);
            this.photo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.photo.TabIndex = 0;
            this.photo.TabStop = false;
            this.photo.Click += new System.EventHandler(this.product_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainPanel.Controls.Add(this.oldPrice);
            this.mainPanel.Controls.Add(this.deleteButton);
            this.mainPanel.Controls.Add(this.stock);
            this.mainPanel.Controls.Add(this.unitOfMeasurement);
            this.mainPanel.Controls.Add(this.price);
            this.mainPanel.Controls.Add(this.supplier);
            this.mainPanel.Controls.Add(this.manufacturer);
            this.mainPanel.Controls.Add(this.description);
            this.mainPanel.Controls.Add(this.categoryProductName);
            this.mainPanel.Location = new System.Drawing.Point(145, 20);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(409, 105);
            this.mainPanel.TabIndex = 1;
            this.mainPanel.Click += new System.EventHandler(this.product_Click);
            // 
            // oldPrice
            // 
            this.oldPrice.AutoSize = true;
            this.oldPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.oldPrice.ForeColor = System.Drawing.Color.Red;
            this.oldPrice.Location = new System.Drawing.Point(110, 56);
            this.oldPrice.Name = "oldPrice";
            this.oldPrice.Size = new System.Drawing.Size(0, 13);
            this.oldPrice.TabIndex = 8;
            this.oldPrice.Click += new System.EventHandler(this.product_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.Chartreuse;
            this.deleteButton.Location = new System.Drawing.Point(320, 69);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(75, 23);
            this.deleteButton.TabIndex = 7;
            this.deleteButton.Text = "Удалить";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new System.EventHandler(this.deleteProductButton_Click);
            // 
            // stock
            // 
            this.stock.AutoSize = true;
            this.stock.Location = new System.Drawing.Point(14, 84);
            this.stock.Name = "stock";
            this.stock.Size = new System.Drawing.Size(120, 13);
            this.stock.TabIndex = 6;
            this.stock.Text = "Количество на складе";
            this.stock.Click += new System.EventHandler(this.product_Click);
            // 
            // unitOfMeasurement
            // 
            this.unitOfMeasurement.AutoSize = true;
            this.unitOfMeasurement.Location = new System.Drawing.Point(14, 69);
            this.unitOfMeasurement.Name = "unitOfMeasurement";
            this.unitOfMeasurement.Size = new System.Drawing.Size(109, 13);
            this.unitOfMeasurement.TabIndex = 5;
            this.unitOfMeasurement.Text = "Единица измерения";
            this.unitOfMeasurement.Click += new System.EventHandler(this.product_Click);
            // 
            // price
            // 
            this.price.AutoSize = true;
            this.price.Location = new System.Drawing.Point(14, 56);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(33, 13);
            this.price.TabIndex = 4;
            this.price.Text = "Цена";
            this.price.Click += new System.EventHandler(this.product_Click);
            // 
            // supplier
            // 
            this.supplier.AutoSize = true;
            this.supplier.Location = new System.Drawing.Point(14, 43);
            this.supplier.Name = "supplier";
            this.supplier.Size = new System.Drawing.Size(65, 13);
            this.supplier.TabIndex = 3;
            this.supplier.Text = "Поставщик";
            this.supplier.Click += new System.EventHandler(this.product_Click);
            // 
            // manufacturer
            // 
            this.manufacturer.AutoSize = true;
            this.manufacturer.Location = new System.Drawing.Point(14, 30);
            this.manufacturer.Name = "manufacturer";
            this.manufacturer.Size = new System.Drawing.Size(86, 13);
            this.manufacturer.TabIndex = 2;
            this.manufacturer.Text = "Производитель";
            this.manufacturer.Click += new System.EventHandler(this.product_Click);
            // 
            // description
            // 
            this.description.AutoSize = true;
            this.description.Location = new System.Drawing.Point(14, 17);
            this.description.Name = "description";
            this.description.Size = new System.Drawing.Size(57, 13);
            this.description.TabIndex = 1;
            this.description.Text = "Описание";
            this.description.Click += new System.EventHandler(this.product_Click);
            // 
            // categoryProductName
            // 
            this.categoryProductName.AutoSize = true;
            this.categoryProductName.Location = new System.Drawing.Point(14, 4);
            this.categoryProductName.Name = "categoryProductName";
            this.categoryProductName.Size = new System.Drawing.Size(215, 13);
            this.categoryProductName.TabIndex = 0;
            this.categoryProductName.Text = "Категория товара Наименование товара";
            this.categoryProductName.Click += new System.EventHandler(this.product_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.discount);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(577, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(143, 105);
            this.panel1.TabIndex = 2;
            this.panel1.Click += new System.EventHandler(this.product_Click);
            // 
            // discount
            // 
            this.discount.AutoSize = true;
            this.discount.Location = new System.Drawing.Point(48, 52);
            this.discount.Name = "discount";
            this.discount.Size = new System.Drawing.Size(44, 13);
            this.discount.TabIndex = 2;
            this.discount.Text = "Скидка";
            this.discount.Click += new System.EventHandler(this.product_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Действующая скидка";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Click += new System.EventHandler(this.product_Click);
            // 
            // idLabel
            // 
            this.idLabel.AutoSize = true;
            this.idLabel.Location = new System.Drawing.Point(691, 129);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(16, 13);
            this.idLabel.TabIndex = 3;
            this.idLabel.Text = "Id";
            // 
            // ProductUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.idLabel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.photo);
            this.Margin = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.Name = "ProductUserControl";
            this.Size = new System.Drawing.Size(740, 145);
            ((System.ComponentModel.ISupportInitialize)(this.photo)).EndInit();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox photo;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label stock;
        private System.Windows.Forms.Label unitOfMeasurement;
        private System.Windows.Forms.Label price;
        private System.Windows.Forms.Label supplier;
        private System.Windows.Forms.Label manufacturer;
        private System.Windows.Forms.Label description;
        private System.Windows.Forms.Label categoryProductName;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label discount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label oldPrice;
        private System.Windows.Forms.Label idLabel;
    }
}
