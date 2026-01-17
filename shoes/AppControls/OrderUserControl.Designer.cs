namespace shoes.AppControls
{
    partial class OrderUserControl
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
            this.orderDateLabel = new System.Windows.Forms.Label();
            this.officeLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.orderIdlabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.deliveryDateLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // orderDateLabel
            // 
            this.orderDateLabel.AutoSize = true;
            this.orderDateLabel.Location = new System.Drawing.Point(18, 91);
            this.orderDateLabel.Name = "orderDateLabel";
            this.orderDateLabel.Size = new System.Drawing.Size(72, 13);
            this.orderDateLabel.TabIndex = 7;
            this.orderDateLabel.Text = "Дата заказа";
            this.orderDateLabel.Click += new System.EventHandler(this.order_Click);
            // 
            // officeLabel
            // 
            this.officeLabel.AutoSize = true;
            this.officeLabel.Location = new System.Drawing.Point(18, 67);
            this.officeLabel.Name = "officeLabel";
            this.officeLabel.Size = new System.Drawing.Size(115, 13);
            this.officeLabel.TabIndex = 6;
            this.officeLabel.Text = "Адрес пункта выдачи";
            this.officeLabel.Click += new System.EventHandler(this.order_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(18, 42);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(41, 13);
            this.statusLabel.TabIndex = 5;
            this.statusLabel.Text = "Статус";
            this.statusLabel.Click += new System.EventHandler(this.order_Click);
            // 
            // orderIdlabel
            // 
            this.orderIdlabel.AutoSize = true;
            this.orderIdlabel.Location = new System.Drawing.Point(18, 18);
            this.orderIdlabel.Name = "orderIdlabel";
            this.orderIdlabel.Size = new System.Drawing.Size(16, 13);
            this.orderIdlabel.TabIndex = 4;
            this.orderIdlabel.Text = "Id";
            this.orderIdlabel.Click += new System.EventHandler(this.order_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.deliveryDateLabel);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(633, 18);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(86, 86);
            this.panel1.TabIndex = 8;
            this.panel1.Click += new System.EventHandler(this.order_Click);
            // 
            // deliveryDateLabel
            // 
            this.deliveryDateLabel.AutoSize = true;
            this.deliveryDateLabel.Location = new System.Drawing.Point(11, 49);
            this.deliveryDateLabel.Name = "deliveryDateLabel";
            this.deliveryDateLabel.Size = new System.Drawing.Size(33, 13);
            this.deliveryDateLabel.TabIndex = 10;
            this.deliveryDateLabel.Text = "Дата";
            this.deliveryDateLabel.Click += new System.EventHandler(this.order_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Дата доставки";
            this.label1.Click += new System.EventHandler(this.order_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.deleteButton.Location = new System.Drawing.Point(541, 81);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(75, 23);
            this.deleteButton.TabIndex = 11;
            this.deleteButton.Text = "Удалить";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new System.EventHandler(this.deleteOrderButton_Click);
            // 
            // OrderUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.orderDateLabel);
            this.Controls.Add(this.officeLabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.orderIdlabel);
            this.Margin = new System.Windows.Forms.Padding(20, 0, 0, 20);
            this.Name = "OrderUserControl";
            this.Size = new System.Drawing.Size(738, 124);
            this.Click += new System.EventHandler(this.order_Click);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label orderDateLabel;
        private System.Windows.Forms.Label officeLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label orderIdlabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label deliveryDateLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button deleteButton;
    }
}
