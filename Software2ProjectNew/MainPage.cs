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
        public MainPage()
        {
            InitializeComponent();
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            var repo = new CustomerRepo();
            var loadCustomers = repo.GetCustomerList();

            customersGrid.DataSource = loadCustomers;

            customersGrid.Columns[1].Width = 50;
        }

        private void RefreshCustomerList()
        {
            var repo = new CustomerRepo();
            var loadCustomers = repo.GetCustomerList();

            customersGrid.DataSource = null;
            customersGrid.DataSource = loadCustomers;
        }

        private void AddCustomerBtn_Click(object sender, EventArgs e)
        {
            AddCustomer addCustomer = new AddCustomer();
            addCustomer.ShowDialog();

            RefreshCustomerList();
        }

        
    }
}
