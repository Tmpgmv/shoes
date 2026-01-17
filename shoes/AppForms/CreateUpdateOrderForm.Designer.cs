namespace shoes.AppForms
{
    partial class CreateUpdateOrderForm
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
            System.Windows.Forms.Label idOrderLabel;
            System.Windows.Forms.Label dateLabel;
            System.Windows.Forms.Label deliveryDateLabel;
            System.Windows.Forms.Label officeIdLabel;
            System.Windows.Forms.Label clientIdLabel;
            System.Windows.Forms.Label statusLabel;
            this.grablevskiy_shoes1DataSet = new shoes.grablevskiy_shoes1DataSet();
            this.orderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.orderTableAdapter = new shoes.grablevskiy_shoes1DataSetTableAdapters.OrderTableAdapter();
            this.tableAdapterManager = new shoes.grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager();
            this.idOrderLabel1 = new System.Windows.Forms.Label();
            this.dateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.deliveryDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.officeIdComboBox = new System.Windows.Forms.ComboBox();
            this.officeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clientIdComboBox = new System.Windows.Forms.ComboBox();
            this.userBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.statusComboBox = new System.Windows.Forms.ComboBox();
            this.officeTableAdapter = new shoes.grablevskiy_shoes1DataSetTableAdapters.OfficeTableAdapter();
            this.userTableAdapter = new shoes.grablevskiy_shoes1DataSetTableAdapters.UserTableAdapter();
            this.saveButton = new System.Windows.Forms.Button();
            idOrderLabel = new System.Windows.Forms.Label();
            dateLabel = new System.Windows.Forms.Label();
            deliveryDateLabel = new System.Windows.Forms.Label();
            officeIdLabel = new System.Windows.Forms.Label();
            clientIdLabel = new System.Windows.Forms.Label();
            statusLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grablevskiy_shoes1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.officeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.saveButton);
            this.splitContainer1.Panel2.Controls.Add(idOrderLabel);
            this.splitContainer1.Panel2.Controls.Add(this.idOrderLabel1);
            this.splitContainer1.Panel2.Controls.Add(dateLabel);
            this.splitContainer1.Panel2.Controls.Add(this.dateDateTimePicker);
            this.splitContainer1.Panel2.Controls.Add(deliveryDateLabel);
            this.splitContainer1.Panel2.Controls.Add(this.deliveryDateDateTimePicker);
            this.splitContainer1.Panel2.Controls.Add(officeIdLabel);
            this.splitContainer1.Panel2.Controls.Add(this.officeIdComboBox);
            this.splitContainer1.Panel2.Controls.Add(clientIdLabel);
            this.splitContainer1.Panel2.Controls.Add(this.clientIdComboBox);
            this.splitContainer1.Panel2.Controls.Add(statusLabel);
            this.splitContainer1.Panel2.Controls.Add(this.statusComboBox);
            this.splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            // 
            // idOrderLabel
            // 
            idOrderLabel.AutoSize = true;
            idOrderLabel.Location = new System.Drawing.Point(248, 19);
            idOrderLabel.Name = "idOrderLabel";
            idOrderLabel.Size = new System.Drawing.Size(19, 14);
            idOrderLabel.TabIndex = 0;
            idOrderLabel.Text = "Id:";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Location = new System.Drawing.Point(248, 46);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new System.Drawing.Size(64, 14);
            dateLabel.TabIndex = 2;
            dateLabel.Text = "Дата заказа:";
            // 
            // deliveryDateLabel
            // 
            deliveryDateLabel.AutoSize = true;
            deliveryDateLabel.Location = new System.Drawing.Point(248, 72);
            deliveryDateLabel.Name = "deliveryDateLabel";
            deliveryDateLabel.Size = new System.Drawing.Size(70, 14);
            deliveryDateLabel.TabIndex = 4;
            deliveryDateLabel.Text = "Дата выдачи:";
            // 
            // officeIdLabel
            // 
            officeIdLabel.AutoSize = true;
            officeIdLabel.Location = new System.Drawing.Point(248, 97);
            officeIdLabel.Name = "officeIdLabel";
            officeIdLabel.Size = new System.Drawing.Size(112, 14);
            officeIdLabel.TabIndex = 6;
            officeIdLabel.Text = "Адрес пункта выдачи:";
            // 
            // clientIdLabel
            // 
            clientIdLabel.AutoSize = true;
            clientIdLabel.Location = new System.Drawing.Point(248, 125);
            clientIdLabel.Name = "clientIdLabel";
            clientIdLabel.Size = new System.Drawing.Size(44, 14);
            clientIdLabel.TabIndex = 8;
            clientIdLabel.Text = "Клиент:";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new System.Drawing.Point(248, 153);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new System.Drawing.Size(43, 14);
            statusLabel.TabIndex = 12;
            statusLabel.Text = "Статус:";
            // 
            // grablevskiy_shoes1DataSet
            // 
            this.grablevskiy_shoes1DataSet.DataSetName = "grablevskiy_shoes1DataSet";
            this.grablevskiy_shoes1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // orderBindingSource
            // 
            this.orderBindingSource.DataMember = "Order";
            this.orderBindingSource.DataSource = this.grablevskiy_shoes1DataSet;
            // 
            // orderTableAdapter
            // 
            this.orderTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ManufacturerTableAdapter = null;
            this.tableAdapterManager.OfficeTableAdapter = null;
            this.tableAdapterManager.OrderProductTableAdapter = null;
            this.tableAdapterManager.OrderTableAdapter = this.orderTableAdapter;
            this.tableAdapterManager.ProductTableAdapter = null;
            this.tableAdapterManager.SupplierTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = shoes.grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UserTableAdapter = null;
            // 
            // idOrderLabel1
            // 
            this.idOrderLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "IdOrder", true));
            this.idOrderLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Tag", this.orderBindingSource, "IdOrder", true));
            this.idOrderLabel1.Location = new System.Drawing.Point(375, 19);
            this.idOrderLabel1.Name = "idOrderLabel1";
            this.idOrderLabel1.Size = new System.Drawing.Size(200, 23);
            this.idOrderLabel1.TabIndex = 1;
            this.idOrderLabel1.Text = "--";
            // 
            // dateDateTimePicker
            // 
            this.dateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.orderBindingSource, "Date", true));
            this.dateDateTimePicker.Location = new System.Drawing.Point(375, 42);
            this.dateDateTimePicker.Name = "dateDateTimePicker";
            this.dateDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.dateDateTimePicker.TabIndex = 3;
            // 
            // deliveryDateDateTimePicker
            // 
            this.deliveryDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.orderBindingSource, "DeliveryDate", true));
            this.deliveryDateDateTimePicker.Location = new System.Drawing.Point(375, 68);
            this.deliveryDateDateTimePicker.Name = "deliveryDateDateTimePicker";
            this.deliveryDateDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.deliveryDateDateTimePicker.TabIndex = 5;
            this.deliveryDateDateTimePicker.Validating += new System.ComponentModel.CancelEventHandler(this.deliveryDateDateTimePicker_Validating);
            // 
            // officeIdComboBox
            // 
            this.officeIdComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.orderBindingSource, "OfficeId", true));
            this.officeIdComboBox.DataSource = this.officeBindingSource;
            this.officeIdComboBox.DisplayMember = "Address";
            this.officeIdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.officeIdComboBox.FormattingEnabled = true;
            this.officeIdComboBox.Location = new System.Drawing.Point(375, 94);
            this.officeIdComboBox.Name = "officeIdComboBox";
            this.officeIdComboBox.Size = new System.Drawing.Size(200, 22);
            this.officeIdComboBox.TabIndex = 7;
            this.officeIdComboBox.ValueMember = "IdOffice";
            // 
            // officeBindingSource
            // 
            this.officeBindingSource.DataMember = "Office";
            this.officeBindingSource.DataSource = this.grablevskiy_shoes1DataSet;
            // 
            // clientIdComboBox
            // 
            this.clientIdComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.orderBindingSource, "ClientId", true));
            this.clientIdComboBox.DataSource = this.userBindingSource;
            this.clientIdComboBox.DisplayMember = "FullName";
            this.clientIdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.clientIdComboBox.FormattingEnabled = true;
            this.clientIdComboBox.Location = new System.Drawing.Point(375, 122);
            this.clientIdComboBox.Name = "clientIdComboBox";
            this.clientIdComboBox.Size = new System.Drawing.Size(200, 22);
            this.clientIdComboBox.TabIndex = 9;
            this.clientIdComboBox.ValueMember = "IdUser";
            // 
            // userBindingSource
            // 
            this.userBindingSource.DataMember = "User";
            this.userBindingSource.DataSource = this.grablevskiy_shoes1DataSet;
            // 
            // statusComboBox
            // 
            this.statusComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "Status", true));
            this.statusComboBox.DisplayMember = "Новый";
            this.statusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusComboBox.FormattingEnabled = true;
            this.statusComboBox.Items.AddRange(new object[] {
            "Новый ",
            "Завершен"});
            this.statusComboBox.Location = new System.Drawing.Point(375, 150);
            this.statusComboBox.Name = "statusComboBox";
            this.statusComboBox.Size = new System.Drawing.Size(200, 22);
            this.statusComboBox.TabIndex = 13;
            this.statusComboBox.ValueMember = "Новый";
            // 
            // officeTableAdapter
            // 
            this.officeTableAdapter.ClearBeforeFill = true;
            // 
            // userTableAdapter
            // 
            this.userTableAdapter.ClearBeforeFill = true;
            // 
            // saveButton
            // 
            this.saveButton.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.saveButton.Location = new System.Drawing.Point(251, 204);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(324, 23);
            this.saveButton.TabIndex = 14;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // CreateUpdateOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "CreateUpdateOrderForm";
            this.Text = "CreateUpdateOrder";
            this.Load += new System.EventHandler(this.CreateUpdateOrderForm_Load);
            this.Shown += new System.EventHandler(this.CreateUpdateOrderForm_Shown);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grablevskiy_shoes1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.officeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private grablevskiy_shoes1DataSet grablevskiy_shoes1DataSet;
        private System.Windows.Forms.BindingSource orderBindingSource;
        private grablevskiy_shoes1DataSetTableAdapters.OrderTableAdapter orderTableAdapter;
        private grablevskiy_shoes1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Label idOrderLabel1;
        private System.Windows.Forms.DateTimePicker dateDateTimePicker;
        private System.Windows.Forms.DateTimePicker deliveryDateDateTimePicker;
        private System.Windows.Forms.ComboBox officeIdComboBox;
        private System.Windows.Forms.ComboBox clientIdComboBox;
        private System.Windows.Forms.ComboBox statusComboBox;
        private System.Windows.Forms.BindingSource officeBindingSource;
        private grablevskiy_shoes1DataSetTableAdapters.OfficeTableAdapter officeTableAdapter;
        private System.Windows.Forms.BindingSource userBindingSource;
        private grablevskiy_shoes1DataSetTableAdapters.UserTableAdapter userTableAdapter;
        private System.Windows.Forms.Button saveButton;
    }
}