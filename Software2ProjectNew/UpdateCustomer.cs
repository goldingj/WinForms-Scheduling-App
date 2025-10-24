using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software2ProjectNew
{
    public partial class UpdateCustomer : Form
    {
        private int customerId;
        public UpdateCustomer(int customerId)
        {
            InitializeComponent();
            this.customerId = customerId;
        }

        private void UpdateCustomer_Load(object sender, EventArgs e)
        {
            var repo = new CustomerRepo();
            var chosenCustomer = repo.getCustomerInfo(customerId);

            UpdateCustomerNameText.Text = chosenCustomer.Name;
            UpdateCustomerAddressText.Text = chosenCustomer.Address;
            UpdateCustomerAddressTwoText.Text = chosenCustomer.AddressTwo;
            UpdateCustomerCityText.Text = chosenCustomer.City;
            UpdateCustomerCountryText.Text = chosenCustomer.Country;
            UpdateCustomerZipText.Text = chosenCustomer.ZipCode;
            UpdateCustomerPhoneText.Text = chosenCustomer.PhoneNumber;
        }

        private void UpdateCustomerSubmitBtn_Click(object sender, EventArgs e)
        {
            bool hasEmptyField = false;

            foreach (Control control in this.Controls)
            {
                if (control is TextBox myTextBox  && string.IsNullOrEmpty(myTextBox.Text))
                {
                    hasEmptyField = true;
                    
                }
            }

            if (hasEmptyField)
            {
                MessageBox.Show("All fields must be filled out");
                return;
            }

            bool validPhoneNumber = true;

            foreach (char digit in UpdateCustomerPhoneText.Text)
            {
                if (!char.IsDigit(digit) && digit != '-')
                {
                    validPhoneNumber = false;
                    break;
                }
            }

            if (validPhoneNumber == false)
            {
                MessageBox.Show("Phone number can only contain numbers and dashes");
                return;
            }

            var repo = new CustomerRepo();

            var updatedCustomer = new Customer
            {
                CustomerId = customerId,
                Name = UpdateCustomerNameText.Text,
                Address = UpdateCustomerAddressText.Text,
                AddressTwo = UpdateCustomerAddressTwoText.Text,
                City = UpdateCustomerCityText.Text,
                Country = UpdateCustomerCountryText.Text,
                ZipCode = UpdateCustomerZipText.Text,
                PhoneNumber = UpdateCustomerPhoneText.Text
            };

            repo.updateCustomer(updatedCustomer);

            this.Close();
        }

        
    }
}
