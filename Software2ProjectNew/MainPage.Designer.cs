namespace Software2ProjectNew
{
    partial class MainPage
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
            AddCustomerBtn = new Button();
            UpdateCustomerBtn = new Button();
            DeleterCustomerBtn = new Button();
            HomePageCalendar = new MonthCalendar();
            AddApptBtn = new Button();
            UpdateApptBtn = new Button();
            DeleteApptBtn = new Button();
            GenerateReportsBtn = new Button();
            customersGrid = new DataGridView();
            upcomingApptsDataGrid = new DataGridView();
            homePageApptsLabel = new Label();
            homePageCustomersLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)customersGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upcomingApptsDataGrid).BeginInit();
            SuspendLayout();
            // 
            // AddCustomerBtn
            // 
            AddCustomerBtn.Location = new Point(42, 316);
            AddCustomerBtn.Name = "AddCustomerBtn";
            AddCustomerBtn.Size = new Size(127, 23);
            AddCustomerBtn.TabIndex = 1;
            AddCustomerBtn.Text = "Add Customer";
            AddCustomerBtn.UseVisualStyleBackColor = true;
            AddCustomerBtn.Click += AddCustomerBtn_Click;
            // 
            // UpdateCustomerBtn
            // 
            UpdateCustomerBtn.Location = new Point(42, 365);
            UpdateCustomerBtn.Name = "UpdateCustomerBtn";
            UpdateCustomerBtn.Size = new Size(127, 23);
            UpdateCustomerBtn.TabIndex = 2;
            UpdateCustomerBtn.Text = "Update Customer";
            UpdateCustomerBtn.UseVisualStyleBackColor = true;
            UpdateCustomerBtn.Click += UpdateCustomerBtn_Click;
            // 
            // DeleterCustomerBtn
            // 
            DeleterCustomerBtn.Location = new Point(42, 415);
            DeleterCustomerBtn.Name = "DeleterCustomerBtn";
            DeleterCustomerBtn.Size = new Size(127, 23);
            DeleterCustomerBtn.TabIndex = 3;
            DeleterCustomerBtn.Text = "Delete Customer";
            DeleterCustomerBtn.UseVisualStyleBackColor = true;
            DeleterCustomerBtn.Click += DeleterCustomerBtn_Click;
            // 
            // HomePageCalendar
            // 
            HomePageCalendar.Location = new Point(297, 46);
            HomePageCalendar.Name = "HomePageCalendar";
            HomePageCalendar.TabIndex = 4;
            HomePageCalendar.DateChanged += HomePageCalendar_DateChanged;
            // 
            // AddApptBtn
            // 
            AddApptBtn.Location = new Point(617, 72);
            AddApptBtn.Name = "AddApptBtn";
            AddApptBtn.Size = new Size(147, 31);
            AddApptBtn.TabIndex = 6;
            AddApptBtn.Text = "Add Appointment";
            AddApptBtn.UseVisualStyleBackColor = true;
            AddApptBtn.Click += AddApptBtn_Click;
            // 
            // UpdateApptBtn
            // 
            UpdateApptBtn.Location = new Point(617, 141);
            UpdateApptBtn.Name = "UpdateApptBtn";
            UpdateApptBtn.Size = new Size(147, 31);
            UpdateApptBtn.TabIndex = 7;
            UpdateApptBtn.Text = "Update Appointment";
            UpdateApptBtn.UseVisualStyleBackColor = true;
            UpdateApptBtn.Click += UpdateApptBtn_Click;
            // 
            // DeleteApptBtn
            // 
            DeleteApptBtn.Location = new Point(617, 211);
            DeleteApptBtn.Name = "DeleteApptBtn";
            DeleteApptBtn.Size = new Size(147, 31);
            DeleteApptBtn.TabIndex = 8;
            DeleteApptBtn.Text = "Delete Appointment";
            DeleteApptBtn.UseVisualStyleBackColor = true;
            DeleteApptBtn.Click += DeleteApptBtn_Click;
            // 
            // GenerateReportsBtn
            // 
            GenerateReportsBtn.Location = new Point(617, 316);
            GenerateReportsBtn.Name = "GenerateReportsBtn";
            GenerateReportsBtn.Size = new Size(143, 53);
            GenerateReportsBtn.TabIndex = 9;
            GenerateReportsBtn.Text = "Generate Reports";
            GenerateReportsBtn.UseVisualStyleBackColor = true;
            GenerateReportsBtn.Click += GenerateReportsBtn_Click;
            // 
            // customersGrid
            // 
            customersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            customersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            customersGrid.Location = new Point(12, 46);
            customersGrid.MultiSelect = false;
            customersGrid.Name = "customersGrid";
            customersGrid.RowHeadersVisible = false;
            customersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customersGrid.Size = new Size(194, 246);
            customersGrid.TabIndex = 10;
            // 
            // upcomingApptsDataGrid
            // 
            upcomingApptsDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            upcomingApptsDataGrid.Location = new Point(250, 288);
            upcomingApptsDataGrid.Name = "upcomingApptsDataGrid";
            upcomingApptsDataGrid.RowHeadersVisible = false;
            upcomingApptsDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            upcomingApptsDataGrid.Size = new Size(321, 150);
            upcomingApptsDataGrid.TabIndex = 11;
            // 
            // homePageApptsLabel
            // 
            homePageApptsLabel.AutoSize = true;
            homePageApptsLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            homePageApptsLabel.Location = new Point(333, 250);
            homePageApptsLabel.Name = "homePageApptsLabel";
            homePageApptsLabel.Size = new Size(139, 25);
            homePageApptsLabel.TabIndex = 12;
            homePageApptsLabel.Text = "Appointments";
            // 
            // homePageCustomersLabel
            // 
            homePageCustomersLabel.AutoSize = true;
            homePageCustomersLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            homePageCustomersLabel.Location = new Point(12, 19);
            homePageCustomersLabel.Name = "homePageCustomersLabel";
            homePageCustomersLabel.Size = new Size(106, 25);
            homePageCustomersLabel.TabIndex = 13;
            homePageCustomersLabel.Text = "Customers";
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(homePageCustomersLabel);
            Controls.Add(homePageApptsLabel);
            Controls.Add(upcomingApptsDataGrid);
            Controls.Add(customersGrid);
            Controls.Add(GenerateReportsBtn);
            Controls.Add(DeleteApptBtn);
            Controls.Add(UpdateApptBtn);
            Controls.Add(AddApptBtn);
            Controls.Add(HomePageCalendar);
            Controls.Add(DeleterCustomerBtn);
            Controls.Add(UpdateCustomerBtn);
            Controls.Add(AddCustomerBtn);
            Name = "MainPage";
            Text = "Home";
            Load += MainPage_Load;
            ((System.ComponentModel.ISupportInitialize)customersGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)upcomingApptsDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button AddCustomerBtn;
        private Button UpdateCustomerBtn;
        private Button DeleterCustomerBtn;
        private MonthCalendar HomePageCalendar;
        private Button AddApptBtn;
        private Button UpdateApptBtn;
        private Button DeleteApptBtn;
        private Button GenerateReportsBtn;
        private DataGridView customersGrid;
        private DataGridView upcomingApptsDataGrid;
        private Label homePageApptsLabel;
        private Label homePageCustomersLabel;
    }
}