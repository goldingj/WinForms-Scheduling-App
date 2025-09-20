namespace Software2ProjectNew
{
    partial class UpdateCustomer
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
            UpdateCustomerSubmitBtn = new Button();
            UpdateCustomerPhoneText = new TextBox();
            UpdateCustomerAddressText = new TextBox();
            UpdateCustomerNameText = new TextBox();
            UpdateCustomerPhoneLabel = new Label();
            UpdateCustomerAddressLabel = new Label();
            UpdateCustomerNameLabel = new Label();
            UpdateCustomerLabel = new Label();
            SuspendLayout();
            // 
            // UpdateCustomerSubmitBtn
            // 
            UpdateCustomerSubmitBtn.Font = new Font("Segoe UI", 12F);
            UpdateCustomerSubmitBtn.Location = new Point(356, 379);
            UpdateCustomerSubmitBtn.Name = "UpdateCustomerSubmitBtn";
            UpdateCustomerSubmitBtn.Size = new Size(96, 33);
            UpdateCustomerSubmitBtn.TabIndex = 15;
            UpdateCustomerSubmitBtn.Text = "Update";
            UpdateCustomerSubmitBtn.UseVisualStyleBackColor = true;
            // 
            // UpdateCustomerPhoneText
            // 
            UpdateCustomerPhoneText.Location = new Point(310, 290);
            UpdateCustomerPhoneText.Name = "UpdateCustomerPhoneText";
            UpdateCustomerPhoneText.Size = new Size(200, 23);
            UpdateCustomerPhoneText.TabIndex = 14;
            // 
            // UpdateCustomerAddressText
            // 
            UpdateCustomerAddressText.Location = new Point(310, 206);
            UpdateCustomerAddressText.Name = "UpdateCustomerAddressText";
            UpdateCustomerAddressText.Size = new Size(200, 23);
            UpdateCustomerAddressText.TabIndex = 13;
            // 
            // UpdateCustomerNameText
            // 
            UpdateCustomerNameText.Location = new Point(310, 134);
            UpdateCustomerNameText.Name = "UpdateCustomerNameText";
            UpdateCustomerNameText.Size = new Size(200, 23);
            UpdateCustomerNameText.TabIndex = 12;
            // 
            // UpdateCustomerPhoneLabel
            // 
            UpdateCustomerPhoneLabel.AutoSize = true;
            UpdateCustomerPhoneLabel.Font = new Font("Segoe UI", 14F);
            UpdateCustomerPhoneLabel.Location = new Point(216, 288);
            UpdateCustomerPhoneLabel.Name = "UpdateCustomerPhoneLabel";
            UpdateCustomerPhoneLabel.Size = new Size(66, 25);
            UpdateCustomerPhoneLabel.TabIndex = 11;
            UpdateCustomerPhoneLabel.Text = "Phone";
            // 
            // UpdateCustomerAddressLabel
            // 
            UpdateCustomerAddressLabel.AutoSize = true;
            UpdateCustomerAddressLabel.Font = new Font("Segoe UI", 14F);
            UpdateCustomerAddressLabel.Location = new Point(216, 206);
            UpdateCustomerAddressLabel.Name = "UpdateCustomerAddressLabel";
            UpdateCustomerAddressLabel.Size = new Size(79, 25);
            UpdateCustomerAddressLabel.TabIndex = 10;
            UpdateCustomerAddressLabel.Text = "Address";
            // 
            // UpdateCustomerNameLabel
            // 
            UpdateCustomerNameLabel.AutoSize = true;
            UpdateCustomerNameLabel.Font = new Font("Segoe UI", 14F);
            UpdateCustomerNameLabel.Location = new Point(216, 129);
            UpdateCustomerNameLabel.Name = "UpdateCustomerNameLabel";
            UpdateCustomerNameLabel.Size = new Size(62, 25);
            UpdateCustomerNameLabel.TabIndex = 9;
            UpdateCustomerNameLabel.Text = "Name";
            // 
            // UpdateCustomerLabel
            // 
            UpdateCustomerLabel.AutoSize = true;
            UpdateCustomerLabel.Font = new Font("Segoe UI", 24F);
            UpdateCustomerLabel.Location = new Point(239, 27);
            UpdateCustomerLabel.Name = "UpdateCustomerLabel";
            UpdateCustomerLabel.Size = new Size(271, 45);
            UpdateCustomerLabel.TabIndex = 8;
            UpdateCustomerLabel.Text = "Update Customer";
            // 
            // UpdateCustomer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(UpdateCustomerSubmitBtn);
            Controls.Add(UpdateCustomerPhoneText);
            Controls.Add(UpdateCustomerAddressText);
            Controls.Add(UpdateCustomerNameText);
            Controls.Add(UpdateCustomerPhoneLabel);
            Controls.Add(UpdateCustomerAddressLabel);
            Controls.Add(UpdateCustomerNameLabel);
            Controls.Add(UpdateCustomerLabel);
            Name = "UpdateCustomer";
            Text = "Update Customer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button UpdateCustomerSubmitBtn;
        private TextBox UpdateCustomerPhoneText;
        private TextBox UpdateCustomerAddressText;
        private TextBox UpdateCustomerNameText;
        private Label UpdateCustomerPhoneLabel;
        private Label UpdateCustomerAddressLabel;
        private Label UpdateCustomerNameLabel;
        private Label UpdateCustomerLabel;
    }
}