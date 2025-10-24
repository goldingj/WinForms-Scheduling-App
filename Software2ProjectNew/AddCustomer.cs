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
    public partial class AddCustomer : Form
    {
        public AddCustomer()
        {
            InitializeComponent();
        }

        private void AddCustomerSubmitBtn_Click(object sender, EventArgs e)
        {
            bool hasEmptyField = false;

            foreach(Control control in this.Controls)
            {
                if (control is TextBox myTextBox  && string.IsNullOrEmpty(myTextBox.Text) )
                {
                    hasEmptyField = true;
                }
            }

            if(hasEmptyField)
            {
                MessageBox.Show("All fields must be filled out");
                return;
            }

            bool validPhoneNumber = true;

            foreach (char digit in AddCustomerPhoneText.Text)
            {
                if(!char.IsDigit(digit) && digit != '-')
                {
                    validPhoneNumber = false;
                    break;
                }
            }

            if(validPhoneNumber == false)
            {
                MessageBox.Show("Phone number can only contain numbers and dashes");
                return;
            }

            var customerInfo = new Customer
            {
                Name = AddCustomerNameText.Text.Trim(),
                Address = AddCustomerAddressText.Text.Trim(),
                AddressTwo = AddCustomerAddressTwoText.Text.Trim(),
                City = AddCustomerCityText.Text.Trim(),
                ZipCode = AddCustomerZipText.Text.Trim(),
                PhoneNumber = AddCustomerPhoneText.Text.Trim(),
                Country = AddCustomerCountryText.Text.Trim()
            };

            var customerRepo = new CustomerRepo();
            customerRepo.AddCustomer(customerInfo);

            this.Close();
        }
    }
}
