using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software2ProjectNew
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void apptTypesReportBtn_Click(object sender, EventArgs e)
        {
            var apptRepo = new AppointmentRepo();
            var reportInfo = apptRepo.apptsByMonthReport();

            reportsDataGrid.DataSource = reportInfo.Select(i => new { i.Month, i.Type, i.Count }).ToList();

            reportsDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void userScheduleBtn_Click(object sender, EventArgs e)
        {
            var apptRepo = new AppointmentRepo();
            var getSchedule = apptRepo.userScheduleReport();

            var scheduleInfo = getSchedule.Select(a => new
            {
                User = a.user,
                Title = a.title,
                Type = a.type,
                Start = a.start,
                End = a.end
            })
                .ToList();

            reportsDataGrid.DataSource = scheduleInfo;
            reportsDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void apptsPerCustomerBtn_Click(object sender, EventArgs e)
        {
            
            var apptRepo = new AppointmentRepo();
            var reportInfo = apptRepo.customerApptsReport();

            if(reportInfo.Count == 0)
            {
                MessageBox.Show("no records found");
                return;
            }

            var listForReport = reportInfo.Select(r => new { CustomerName = r.CustomerName, ApptCount = r.AppointmentCount})
                    .ToList();  

            reportsDataGrid.DataSource = listForReport;
            reportsDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
    }
}
