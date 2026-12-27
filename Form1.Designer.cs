namespace ServicesTray
{
    partial class Form1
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
            if (disposing)
            {
                if (updateTimer != null) updateTimer.Dispose();
                if (notifyIcon != null) notifyIcon.Dispose();
                if (contextMenuStrip != null) contextMenuStrip.Dispose();
            }
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.allServicesListbox = new System.Windows.Forms.ListBox();
            this.servicesListbox = new System.Windows.Forms.ListBox();
            this.addServiceBtn = new System.Windows.Forms.Button();
            this.deleteServiceBtn = new System.Windows.Forms.Button();
            this.debugTextBox = new System.Windows.Forms.TextBox();
            this.saveServicesBtn = new System.Windows.Forms.Button();
            this.refreshServicesList = new System.Windows.Forms.Button();
            this.serviceFilterLabel = new System.Windows.Forms.Label();
            this.serviceFilterTextBox = new System.Windows.Forms.TextBox();
            this.selectedServicesLabel = new System.Windows.Forms.Label();
            this.appInfoLabel = new System.Windows.Forms.Label();
            this.githubLinkLabel = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // allServicesListbox
            // 
            this.allServicesListbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.allServicesListbox.FormattingEnabled = true;
            this.allServicesListbox.ItemHeight = 31;
            this.allServicesListbox.Location = new System.Drawing.Point(12, 81);
            this.allServicesListbox.Name = "allServicesListbox";
            this.allServicesListbox.ScrollAlwaysVisible = true;
            this.allServicesListbox.Size = new System.Drawing.Size(368, 314);
            this.allServicesListbox.Sorted = true;
            this.allServicesListbox.TabIndex = 1;
            // 
            // servicesListbox
            // 
            this.servicesListbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.servicesListbox.FormattingEnabled = true;
            this.servicesListbox.ItemHeight = 31;
            this.servicesListbox.Location = new System.Drawing.Point(525, 42);
            this.servicesListbox.Name = "servicesListbox";
            this.servicesListbox.ScrollAlwaysVisible = true;
            this.servicesListbox.Size = new System.Drawing.Size(330, 353);
            this.servicesListbox.TabIndex = 2;
            // 
            // addServiceBtn
            // 
            this.addServiceBtn.Location = new System.Drawing.Point(413, 41);
            this.addServiceBtn.Name = "addServiceBtn";
            this.addServiceBtn.Size = new System.Drawing.Size(75, 49);
            this.addServiceBtn.TabIndex = 3;
            this.addServiceBtn.Text = ">";
            this.addServiceBtn.UseVisualStyleBackColor = true;
            this.addServiceBtn.Click += new System.EventHandler(this.addServiceBtn_Click);
            // 
            // deleteServiceBtn
            // 
            this.deleteServiceBtn.Location = new System.Drawing.Point(413, 111);
            this.deleteServiceBtn.Name = "deleteServiceBtn";
            this.deleteServiceBtn.Size = new System.Drawing.Size(75, 49);
            this.deleteServiceBtn.TabIndex = 4;
            this.deleteServiceBtn.Text = "<";
            this.deleteServiceBtn.UseVisualStyleBackColor = true;
            this.deleteServiceBtn.Click += new System.EventHandler(this.deleteServiceBtn_Click);
            // 
            // debugTextBox
            // 
            this.debugTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.debugTextBox.Location = new System.Drawing.Point(12, 12);
            this.debugTextBox.MaxLength = 999999;
            this.debugTextBox.Multiline = true;
            this.debugTextBox.Name = "debugTextBox";
            this.debugTextBox.ReadOnly = true;
            this.debugTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.debugTextBox.Size = new System.Drawing.Size(1156, 466);
            this.debugTextBox.TabIndex = 0;
            this.debugTextBox.TabStop = false;
            // 
            // saveServicesBtn
            // 
            this.saveServicesBtn.Location = new System.Drawing.Point(694, 417);
            this.saveServicesBtn.Name = "saveServicesBtn";
            this.saveServicesBtn.Size = new System.Drawing.Size(161, 45);
            this.saveServicesBtn.TabIndex = 5;
            this.saveServicesBtn.Text = "Сохранить";
            this.saveServicesBtn.UseVisualStyleBackColor = true;
            this.saveServicesBtn.Click += new System.EventHandler(this.saveServicesBtn_Click);
            // 
            // refreshServicesList
            // 
            this.refreshServicesList.Location = new System.Drawing.Point(12, 417);
            this.refreshServicesList.Name = "refreshServicesList";
            this.refreshServicesList.Size = new System.Drawing.Size(368, 45);
            this.refreshServicesList.TabIndex = 6;
            this.refreshServicesList.Text = "Обновить список служб";
            this.refreshServicesList.UseVisualStyleBackColor = true;
            this.refreshServicesList.Click += new System.EventHandler(this.refreshServicesList_Click);
            // 
            // Form1
            // 
            this.serviceFilterLabel.AutoSize = true;
            this.serviceFilterLabel.Location = new System.Drawing.Point(12, 12);
            this.serviceFilterLabel.Name = "serviceFilterLabel";
            this.serviceFilterLabel.Text = "Фильтр по имени службы:";
            this.serviceFilterTextBox.Location = new System.Drawing.Point(12, 42);
            this.serviceFilterTextBox.Name = "serviceFilterTextBox";
            this.serviceFilterTextBox.Size = new System.Drawing.Size(368, 31);
            this.serviceFilterTextBox.TabIndex = 0;
            this.serviceFilterTextBox.TextChanged += new System.EventHandler(this.serviceFilterTextBox_TextChanged);
            // 
            // selectedServicesLabel
            // 
            this.selectedServicesLabel.AutoSize = true;
            this.selectedServicesLabel.Location = new System.Drawing.Point(525, 12);
            this.selectedServicesLabel.Name = "selectedServicesLabel";
            this.selectedServicesLabel.Text = "Выбранные службы";
            // 
            // appInfoLabel
            // 
            this.appInfoLabel.AutoSize = true;
            this.appInfoLabel.Location = new System.Drawing.Point(885, 12);
            this.appInfoLabel.Name = "appInfoLabel";
            this.appInfoLabel.Text = "ServicesTray 1.1.2";
            // 
            // githubLinkLabel
            // 
            this.githubLinkLabel.AutoSize = true;
            this.githubLinkLabel.Location = new System.Drawing.Point(885, 42);
            this.githubLinkLabel.Name = "githubLinkLabel";
            this.githubLinkLabel.Text = "GitHub";
            this.githubLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.githubLinkLabel_LinkClicked);
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 490);
            this.Controls.Add(this.refreshServicesList);
            this.Controls.Add(this.serviceFilterLabel);
            this.Controls.Add(this.serviceFilterTextBox);
            this.Controls.Add(this.selectedServicesLabel);
            this.Controls.Add(this.appInfoLabel);
            this.Controls.Add(this.githubLinkLabel);
            this.Controls.Add(this.saveServicesBtn);
            this.Controls.Add(this.deleteServiceBtn);
            this.Controls.Add(this.addServiceBtn);
            this.Controls.Add(this.servicesListbox);
            this.Controls.Add(this.allServicesListbox);
            this.Controls.Add(this.debugTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "ServicesTray";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        
        private System.Windows.Forms.ListBox allServicesListbox;
        private System.Windows.Forms.ListBox servicesListbox;
        private System.Windows.Forms.Button addServiceBtn;
        private System.Windows.Forms.Button deleteServiceBtn;
        private System.Windows.Forms.TextBox debugTextBox;
        private System.Windows.Forms.Button saveServicesBtn;
        private System.Windows.Forms.Button refreshServicesList;
        private System.Windows.Forms.Label serviceFilterLabel;
        private System.Windows.Forms.TextBox serviceFilterTextBox;
        private System.Windows.Forms.Label selectedServicesLabel;
        private System.Windows.Forms.Label appInfoLabel;
        private System.Windows.Forms.LinkLabel githubLinkLabel;
    }
}

