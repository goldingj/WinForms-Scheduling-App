using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Configuration;

namespace Software2ProjectNew
{
    public class Customer
    {

        public string Name { get; set; }
        public string Address { get; set; }
        public string AddressTwo { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public int CustomerId { get; set; }

        /*public void addCustomer(string name, string address, string phoneNumber)
        {
            this.Name = name;
            this.Address = address;
            this.PhoneNumber = phoneNumber;

            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string addCustomerSql = "INSERT INTO CUSTOMER (customerName) VALUES (@name)";
                string addAddressPhoneSql = "INSERT INTO ADDRESS (address) VALUES (@address, @phone)";

                using (MySqlCommand command = new MySqlCommand(addCustomerSql, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                }

                using (MySqlCommand command1 = new MySqlCommand(addAddressPhoneSql, connection))
                {
                    command1.Parameters.AddWithValue("@address", address);
                    command1.Parameters.AddWithValue("@phone", phoneNumber);
                }
            } 
        }*/

    }
}
