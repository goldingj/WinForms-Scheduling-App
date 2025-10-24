namespace Software2ProjectNew
{
    partial class LoginPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LoginTitleLabel = new Label();
            LoginUsernameText = new TextBox();
            LoginUsernameLabel = new Label();
            LoginPasswordText = new TextBox();
            LoginPasswordLabel = new Label();
            LoginPasswordBtn = new Button();
            LoginUserLocationLabel = new Label();
            LoginUserLocationValue = new Label();
            LoginUserLocationText = new TextBox();
            SuspendLayout();
            // 
            // LoginTitleLabel
            // 
            LoginTitleLabel.AutoSize = true;
            LoginTitleLabel.Font = new Font("Segoe UI", 24F);
            LoginTitleLabel.Location = new Point(297, 36);
            LoginTitleLabel.Name = "LoginTitleLabel";
            LoginTitleLabel.Size = new Size(204, 45);
            LoginTitleLabel.TabIndex = 0;
            LoginTitleLabel.Text = "MyScheduler";
            // 
            // LoginUsernameText
            // 
            LoginUsernameText.Location = new Point(321, 166);
            LoginUsernameText.Name = "LoginUsernameText";
            LoginUsernameText.Size = new Size(146, 23);
            LoginUsernameText.TabIndex = 1;
            // 
            // LoginUsernameLabel
            // 
            LoginUsernameLabel.AutoSize = true;
            LoginUsernameLabel.Font = new Font("Segoe UI", 16F);
            LoginUsernameLabel.Location = new Point(343, 119);
            LoginUsernameLabel.Name = "LoginUsernameLabel";
            LoginUsernameLabel.Size = new Size(111, 30);
            LoginUsernameLabel.TabIndex = 2;
            LoginUsernameLabel.Text = "Username";
            // 
            // LoginPasswordText
            // 
            LoginPasswordText.Location = new Point(321, 302);
            LoginPasswordText.Name = "LoginPasswordText";
            LoginPasswordText.Size = new Size(146, 23);
            LoginPasswordText.TabIndex = 3;
            // 
            // LoginPasswordLabel
            // 
            LoginPasswordLabel.AutoSize = true;
            LoginPasswordLabel.Font = new Font("Segoe UI", 16F);
            LoginPasswordLabel.Location = new Point(343, 249);
            LoginPasswordLabel.Name = "LoginPasswordLabel";
            LoginPasswordLabel.Size = new Size(103, 30);
            LoginPasswordLabel.TabIndex = 4;
            LoginPasswordLabel.Text = "Password";
            // 
            // LoginPasswordBtn
            // 
            LoginPasswordBtn.Location = new Point(354, 380);
            LoginPasswordBtn.Name = "LoginPasswordBtn";
            LoginPasswordBtn.Size = new Size(75, 23);
            LoginPasswordBtn.TabIndex = 5;
            LoginPasswordBtn.Text = "Login";
            LoginPasswordBtn.UseVisualStyleBackColor = true;
            LoginPasswordBtn.Click += LoginPasswordBtn_Click;
            // 
            // LoginUserLocationLabel
            // 
            LoginUserLocationLabel.AutoSize = true;
            LoginUserLocationLabel.Location = new Point(271, 426);
            LoginUserLocationLabel.Name = "LoginUserLocationLabel";
            LoginUserLocationLabel.Size = new Size(83, 15);
            LoginUserLocationLabel.TabIndex = 6;
            LoginUserLocationLabel.Text = "user-location :";
            // 
            // LoginUserLocationValue
            // 
            LoginUserLocationValue.AutoSize = true;
            LoginUserLocationValue.Location = new Point(416, 345);
            LoginUserLocationValue.Name = "LoginUserLocationValue";
            LoginUserLocationValue.Size = new Size(0, 15);
            LoginUserLocationValue.TabIndex = 7;
            // 
            // LoginUserLocationText
            // 
            LoginUserLocationText.Location = new Point(360, 423);
            LoginUserLocationText.Name = "LoginUserLocationText";
            LoginUserLocationText.Size = new Size(141, 23);
            LoginUserLocationText.TabIndex = 8;
            // 
            // LoginPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LoginUserLocationText);
            Controls.Add(LoginUserLocationValue);
            Controls.Add(LoginUserLocationLabel);
            Controls.Add(LoginPasswordBtn);
            Controls.Add(LoginPasswordLabel);
            Controls.Add(LoginPasswordText);
            Controls.Add(LoginUsernameLabel);
            Controls.Add(LoginUsernameText);
            Controls.Add(LoginTitleLabel);
            Name = "LoginPage";
            Text = "Login";
            Load += LoginPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LoginTitleLabel;
        private TextBox LoginUsernameText;
        private Label LoginUsernameLabel;
        private TextBox LoginPasswordText;
        private Label LoginPasswordLabel;
        private Button LoginPasswordBtn;
        private Label LoginUserLocationLabel;
        private Label LoginUserLocationValue;
        private TextBox LoginUserLocationText;
    }
}
