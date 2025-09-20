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
            Upcoming = new ListBox();
            AddApptBtn = new Button();
            UpdateApptBtn = new Button();
            DeleteApptBtn = new Button();
            GenerateReportsBtn = new Button();
            customersGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)customersGrid).BeginInit();
            SuspendLayout();
            // 
            // AddCustomerBtn
            // 
            AddCustomerBtn.Location = new Point(42, 300);
            AddCustomerBtn.Name = "AddCustomerBtn";
            AddCustomerBtn.Size = new Size(127, 23);
            AddCustomerBtn.TabIndex = 1;
            AddCustomerBtn.Text = "Add Customer";
            AddCustomerBtn.UseVisualStyleBackColor = true;
            AddCustomerBtn.Click += AddCustomerBtn_Click;
            // 
            // UpdateCustomerBtn
            // 
            UpdateCustomerBtn.Location = new Point(42, 346);
            UpdateCustomerBtn.Name = "UpdateCustomerBtn";
            UpdateCustomerBtn.Size = new Size(127, 23);
            UpdateCustomerBtn.TabIndex = 2;
            UpdateCustomerBtn.Text = "Update Customer";
            UpdateCustomerBtn.UseVisualStyleBackColor = true;
            // 
            // DeleterCustomerBtn
            // 
            DeleterCustomerBtn.Location = new Point(42, 395);
            DeleterCustomerBtn.Name = "DeleterCustomerBtn";
            DeleterCustomerBtn.Size = new Size(127, 23);
            DeleterCustomerBtn.TabIndex = 3;
            DeleterCustomerBtn.Text = "Delete Customer";
            DeleterCustomerBtn.UseVisualStyleBackColor = true;
            // 
            // HomePageCalendar
            // 
            HomePageCalendar.Location = new Point(297, 46);
            HomePageCalendar.Name = "HomePageCalendar";
            HomePageCalendar.TabIndex = 4;
            // 
            // Upcoming
            // 
            Upcoming.FormattingEnabled = true;
            Upcoming.ItemHeight = 15;
            Upcoming.Location = new Point(244, 278);
            Upcoming.Name = "Upcoming";
            Upcoming.Size = new Size(326, 124);
            Upcoming.TabIndex = 5;
            // 
            // AddApptBtn
            // 
            AddApptBtn.Location = new Point(617, 72);
            AddApptBtn.Name = "AddApptBtn";
            AddApptBtn.Size = new Size(147, 31);
            AddApptBtn.TabIndex = 6;
            AddApptBtn.Text = "Add Appointment";
            AddApptBtn.UseVisualStyleBackColor = true;
            // 
            // UpdateApptBtn
            // 
            UpdateApptBtn.Location = new Point(617, 141);
            UpdateApptBtn.Name = "UpdateApptBtn";
            UpdateApptBtn.Size = new Size(147, 31);
            UpdateApptBtn.TabIndex = 7;
            UpdateApptBtn.Text = "Update Appointment";
            UpdateApptBtn.UseVisualStyleBackColor = true;
            // 
            // DeleteApptBtn
            // 
            DeleteApptBtn.Location = new Point(617, 211);
            DeleteApptBtn.Name = "DeleteApptBtn";
            DeleteApptBtn.Size = new Size(147, 31);
            DeleteApptBtn.TabIndex = 8;
            DeleteApptBtn.Text = "Delete Appointment";
            DeleteApptBtn.UseVisualStyleBackColor = true;
            // 
            // GenerateReportsBtn
            // 
            GenerateReportsBtn.Location = new Point(617, 316);
            GenerateReportsBtn.Name = "GenerateReportsBtn";
            GenerateReportsBtn.Size = new Size(143, 53);
            GenerateReportsBtn.TabIndex = 9;
            GenerateReportsBtn.Text = "Generate Reports";
            GenerateReportsBtn.UseVisualStyleBackColor = true;
            // 
            // customersGrid
            // 
            customersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            customersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            customersGrid.Location = new Point(12, 26);
            customersGrid.MultiSelect = false;
            customersGrid.Name = "customersGrid";
            customersGrid.RowHeadersVisible = false;
            customersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customersGrid.Size = new Size(194, 246);
            customersGrid.TabIndex = 10;
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(customersGrid);
            Controls.Add(GenerateReportsBtn);
            Controls.Add(DeleteApptBtn);
            Controls.Add(UpdateApptBtn);
            Controls.Add(AddApptBtn);
            Controls.Add(Upcoming);
            Controls.Add(HomePageCalendar);
            Controls.Add(DeleterCustomerBtn);
            Controls.Add(UpdateCustomerBtn);
            Controls.Add(AddCustomerBtn);
            Name = "MainPage";
            Text = "Home";
            Load += MainPage_Load;
            ((System.ComponentModel.ISupportInitialize)customersGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button AddCustomerBtn;
        private Button UpdateCustomerBtn;
        private Button DeleterCustomerBtn;
        private MonthCalendar HomePageCalendar;
        private ListBox Upcoming;
        private Button AddApptBtn;
        private Button UpdateApptBtn;
        private Button DeleteApptBtn;
        private Button GenerateReportsBtn;
        private DataGridView customersGrid;
    }
}