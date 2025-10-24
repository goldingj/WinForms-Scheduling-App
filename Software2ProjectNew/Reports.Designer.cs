namespace Software2ProjectNew
{
    partial class Reports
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
            reportsFormLabel = new Label();
            apptTypesReportBtn = new Button();
            userScheduleBtn = new Button();
            apptsPerCustomerBtn = new Button();
            reportsDataGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)reportsDataGrid).BeginInit();
            SuspendLayout();
            // 
            // reportsFormLabel
            // 
            reportsFormLabel.AutoSize = true;
            reportsFormLabel.Font = new Font("Segoe UI", 24F);
            reportsFormLabel.Location = new Point(338, 9);
            reportsFormLabel.Name = "reportsFormLabel";
            reportsFormLabel.Size = new Size(129, 45);
            reportsFormLabel.TabIndex = 0;
            reportsFormLabel.Text = "Reports";
            // 
            // apptTypesReportBtn
            // 
            apptTypesReportBtn.Location = new Point(49, 98);
            apptTypesReportBtn.Name = "apptTypesReportBtn";
            apptTypesReportBtn.Size = new Size(130, 41);
            apptTypesReportBtn.TabIndex = 1;
            apptTypesReportBtn.Text = "Appt Types Report";
            apptTypesReportBtn.UseVisualStyleBackColor = true;
            apptTypesReportBtn.Click += apptTypesReportBtn_Click;
            // 
            // userScheduleBtn
            // 
            userScheduleBtn.Location = new Point(338, 98);
            userScheduleBtn.Name = "userScheduleBtn";
            userScheduleBtn.Size = new Size(130, 41);
            userScheduleBtn.TabIndex = 2;
            userScheduleBtn.Text = "User Schedule";
            userScheduleBtn.UseVisualStyleBackColor = true;
            userScheduleBtn.Click += userScheduleBtn_Click;
            // 
            // apptsPerCustomerBtn
            // 
            apptsPerCustomerBtn.Location = new Point(603, 98);
            apptsPerCustomerBtn.Name = "apptsPerCustomerBtn";
            apptsPerCustomerBtn.Size = new Size(141, 41);
            apptsPerCustomerBtn.TabIndex = 3;
            apptsPerCustomerBtn.Text = "Appts Per Customer";
            apptsPerCustomerBtn.UseVisualStyleBackColor = true;
            apptsPerCustomerBtn.Click += apptsPerCustomerBtn_Click;
            // 
            // reportsDataGrid
            // 
            reportsDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            reportsDataGrid.Location = new Point(36, 178);
            reportsDataGrid.Name = "reportsDataGrid";
            reportsDataGrid.RowHeadersVisible = false;
            reportsDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            reportsDataGrid.Size = new Size(740, 260);
            reportsDataGrid.TabIndex = 4;
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(reportsDataGrid);
            Controls.Add(apptsPerCustomerBtn);
            Controls.Add(userScheduleBtn);
            Controls.Add(apptTypesReportBtn);
            Controls.Add(reportsFormLabel);
            Name = "Reports";
            Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)reportsDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label reportsFormLabel;
        private Button apptTypesReportBtn;
        private Button userScheduleBtn;
        private Button apptsPerCustomerBtn;
        private DataGridView reportsDataGrid;
    }
}