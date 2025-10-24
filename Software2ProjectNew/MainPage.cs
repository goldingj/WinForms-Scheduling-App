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
    public partial class MainPage : Form
    {
        private CustomerRepo customerRepo;
        private AppointmentRepo appointmentRepo;

        public MainPage()
        {
            InitializeComponent();
            customerRepo = new CustomerRepo();
            appointmentRepo = new AppointmentRepo();
        }

        private void LoadApptsByDate(DateTime apptDate)
        {
            var repo = new AppointmentRepo();
            var dailyAppts = repo.ApptsByDate(apptDate);

            upcomingApptsDataGrid.DataSource = dailyAppts;

            //checkForApptsUpcoming();
        }

        private void checkForApptsUpcoming()
        {
            DateTime now = DateTime.Now;
            DateTime addFifteenMinutes = now.AddMinutes(15);

            bool apptSoon = false;

            foreach (DataGridViewRow apptsRow in upcomingApptsDataGrid.Rows)
            {
                if (apptsRow.DataBoundItem is AppointmentListItem appt)
                {
                    DateTime startTime = appt.Start;

                    if (startTime >= now && startTime <= addFifteenMinutes)
                    {
                        apptSoon = true;
                    }
                }
            }

            if (apptSoon)
            {
                MessageBox.Show("You have an appointment starting in the next fifteen minutes or less");
            }

        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            var repo = new CustomerRepo();
            var loadCustomers = repo.GetCustomerList();


            HomePageCalendar.SetDate(DateTime.Today);
            LoadApptsByDate(DateTime.Today);

            customersGrid.DataSource = loadCustomers;

            customersGrid.Columns[1].Width = 50;

            checkForApptsUpcoming();

        }

        private void RefreshCustomerList()
        {
            var loadCustomers = customerRepo.GetCustomerList();

            customersGrid.DataSource = null;
            customersGrid.DataSource = loadCustomers;
        }

        private void RefreshApptList(DateTime date)
        {
            var apptList = appointmentRepo.ApptsByDate(date);
            upcomingApptsDataGrid.DataSource = apptList;
            upcomingApptsDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


        }

        private void AddCustomerBtn_Click(object sender, EventArgs e)
        {
            AddCustomer addCustomer = new AddCustomer();
            addCustomer.ShowDialog();

            RefreshCustomerList();
        }

        private void UpdateCustomerBtn_Click(object sender, EventArgs e)
        {
            if (customersGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = customersGrid.SelectedRows[0];
            }
            else
            {
                MessageBox.Show("Must select a customer to update.");
                return;
            }

            var selectedCustomer = (CustomerListItem)customersGrid.SelectedRows[0].DataBoundItem;
            int customerId = selectedCustomer.Id;

            UpdateCustomer updateCustomer = new UpdateCustomer(customerId);

            updateCustomer.ShowDialog();

        }

        private void DeleterCustomerBtn_Click(object sender, EventArgs e)
        {

            if (customersGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = customersGrid.SelectedRows[0];
            }
            else
            {
                MessageBox.Show("Must select a customer to delete.");
                return;
            }

            var selectedCustomer = (CustomerListItem)customersGrid.SelectedRows[0].DataBoundItem;
            int customerId = selectedCustomer.Id;

            var areYouSure = MessageBox.Show(
                $"Are you sure you want to delete {selectedCustomer.Name}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
                );

            if (areYouSure == DialogResult.Yes)
            {
                CustomerRepo customerRepo = new CustomerRepo();

                if (customerRepo.customerHasAppts(customerId))
                {
                    MessageBox.Show("This customer has future appointments. All appointments must be deleted first.");
                    return;
                }

                customerRepo.deleteCustomer(customerId);

                RefreshCustomerList();

            }

        }

        private void AddApptBtn_Click(object sender, EventArgs e)
        {
            if (customersGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = customersGrid.SelectedRows[0];
            }
            else
            {
                MessageBox.Show("Must select a customer to delete.");
                return;
            }

            var selectedCustomer = (CustomerListItem)customersGrid.SelectedRows[0].DataBoundItem;
            int customerId = selectedCustomer.Id;

            AddAppt newAppt = new AddAppt(customerId);

            newAppt.ShowDialog();

            RefreshApptList(HomePageCalendar.SelectionStart);

        }

        private void UpdateApptBtn_Click(object sender, EventArgs e)
        {
            if (upcomingApptsDataGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = upcomingApptsDataGrid.SelectedRows[0];
            }
            else
            {
                MessageBox.Show("Must select an appointment to update.");
                return;
            }

            var selectedAppointment = (AppointmentListItem)upcomingApptsDataGrid.SelectedRows[0].DataBoundItem;

            UpdateAppt updateAppt = new UpdateAppt(selectedAppointment.AppointmentId);

            updateAppt.ShowDialog();
            RefreshApptList(HomePageCalendar.SelectionStart);

        }

        private void DeleteApptBtn_Click(object sender, EventArgs e)
        {
            if (upcomingApptsDataGrid.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = upcomingApptsDataGrid.SelectedRows[0];
            }
            else
            {
                MessageBox.Show("Must select an appointment to update.");
                return;
            }

            var selectedAppointment = (AppointmentListItem)upcomingApptsDataGrid.SelectedRows[0].DataBoundItem;
            int appointmentId = selectedAppointment.AppointmentId;

            var areYouSure = MessageBox.Show(
                $"Are you sure you want to delete {selectedAppointment.Name}'s appointment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
                );

            if (areYouSure == DialogResult.Yes)
            {
                AppointmentRepo apptRepo = new AppointmentRepo();

                apptRepo.deleteAppt(appointmentId);


            }

            RefreshApptList(HomePageCalendar.SelectionStart);
        }

        private void HomePageCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            DateTime chosenDate = e.Start.Date;

            var repo = new AppointmentRepo();
            var dailyAppt = repo.ApptsByDate(chosenDate);

            upcomingApptsDataGrid.DataSource = dailyAppt;
            LoadApptsByDate(e.Start.Date);
        }

        private void GenerateReportsBtn_Click(object sender, EventArgs e)
        {
            var reportsForm = new Reports();
            reportsForm.ShowDialog();
        }
    }
}
