using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software2ProjectNew
{
    public class CustomerRepo
    {
        private string databaseConnection;

        public CustomerRepo()
        {
            databaseConnection = ConfigurationManager.ConnectionStrings["ClientScheduleConnection"].ConnectionString;
        }

        public void AddCustomer(Customer c)
        { 

            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                int countryId;
                int cityId;
                int addressId;
                string addCountrySql = "SELECT countryId FROM country WHERE country = @country";
                string addCitySql = "SELECT cityId FROM city WHERE city = @city AND countryId = @countryId";
                string addNameSql = "SELECT customerId FROM customer WHERE customerName = @customerName AND addressId = @addressId";
                string addAddressPhoneSql = "SELECT addressId FROM address WHERE address = @address AND address2 = @address2 AND cityId = @cityId AND postalCode = @postalCode AND phone = @phone";

                using (MySqlCommand countryCommand = new MySqlCommand(addCountrySql, connection))
                {
                    countryCommand.Parameters.AddWithValue("@country", c.Country);
                    object result = countryCommand.ExecuteScalar();

                    if(result != null)
                    {
                        countryId = Convert.ToInt32(result);
                    }
                    else
                    {
                        using (MySqlCommand countryInsert = new MySqlCommand("INSERT INTO country (country, createDate, createdBy, lastUpdate, lastUpdateBy) VALUES (@country, @createDate, @createdBy, @lastupdate, @lastUpdateby); SELECT LAST_INSERT_ID();", connection))
                        {
                           countryInsert.Parameters.AddWithValue("@country", c.Country);
                            countryInsert.Parameters.AddWithValue("@createDate", DateTime.Now);
                            countryInsert.Parameters.AddWithValue("@createdBy", "test");
                            countryInsert.Parameters.AddWithValue("@lastUpdate", DateTime.Now);
                            countryInsert.Parameters.AddWithValue("@lastUpdateBy", "test");

                            countryId = Convert.ToInt32(countryInsert.ExecuteScalar());
                        }
                    }
                   

                }

                using(MySqlCommand cityCommand = new MySqlCommand(addCitySql, connection))
                {
                    
                    cityCommand.Parameters.AddWithValue("@city", c.City);
                    cityCommand.Parameters.AddWithValue("@countryId", countryId);

                    object result = cityCommand.ExecuteScalar();
                    if(result != null)
                    {
                        cityId = Convert.ToInt32(result);
                    }
                    else
                    {
                        using (MySqlCommand cityInsert = new MySqlCommand("INSERT INTO city (city, countryId, createDate, createdBy, lastUpdate, lastUpdateBy) VALUES (@city, @countryId, @createDate, @createdBy, @lastUpdate, @lastUpdateBy); SELECT LAST_INSERT_ID();", connection))
                        {
                            cityInsert.Parameters.AddWithValue("@city", c.City);
                            cityInsert.Parameters.AddWithValue("@countryId", countryId);
                            cityInsert.Parameters.AddWithValue("@createDate", DateTime.Now);
                            cityInsert.Parameters.AddWithValue("@createdBy", "test");
                            cityInsert.Parameters.AddWithValue("@lastUpdate", DateTime.Now);
                            cityInsert.Parameters.AddWithValue("@lastUpdateBy", "test");

                            cityId = Convert.ToInt32(cityInsert.ExecuteScalar());
                        }
                    }
                    
                }

                using (MySqlCommand command1 = new MySqlCommand(addAddressPhoneSql, connection))
                {
                    command1.Parameters.AddWithValue("@address", c.Address);
                    command1.Parameters.AddWithValue("@address2", c.AddressTwo);
                    command1.Parameters.AddWithValue("@cityId", cityId);
                    command1.Parameters.AddWithValue("@postalCode", c.ZipCode);
                    command1.Parameters.AddWithValue("@phone", c.PhoneNumber);
                    command1.Parameters.AddWithValue("@lastUpdate", DateTime.Now);
                    command1.Parameters.AddWithValue("@lastUpdateBy", "test");

                    object result = command1.ExecuteScalar();

                    if (result != null)
                    {
                        addressId = Convert.ToInt32(result);
                    }
                    else
                    {
                        using (MySqlCommand addressInsert = new MySqlCommand("INSERT INTO address (address, address2, cityId, postalCode, phone, createDate, createdBy, lastUpdate, lastUpdateby) VALUES (@address, @address2, @cityId, @postalCode, @phone, @createDate, @createdBy, @lastUpdate, @lastUpdateBy); SELECT LAST_INSERT_ID();", connection))
                        {
                            addressInsert.Parameters.AddWithValue("@address", c.Address);
                            addressInsert.Parameters.AddWithValue("@address2", c.AddressTwo);
                            addressInsert.Parameters.AddWithValue("@cityId", cityId);
                            addressInsert.Parameters.AddWithValue("@postalCode", c.ZipCode);
                            addressInsert.Parameters.AddWithValue("@phone", c.PhoneNumber);
                            addressInsert.Parameters.AddWithValue("@createDate", DateTime.Now);
                            addressInsert.Parameters.AddWithValue("@createdBy", "test");
                            addressInsert.Parameters.AddWithValue("@lastUpdate", DateTime.Now);
                            addressInsert.Parameters.AddWithValue("@lastUpdateBy", "test");

                            addressId = Convert.ToInt32(addressInsert.ExecuteScalar());
                        }
                    }
                    
                }

                using (MySqlCommand command = new MySqlCommand(addNameSql, connection))
                {
                    command.Parameters.AddWithValue("@addressId", addressId);
                    command.Parameters.AddWithValue("@customerName", c.Name);
                    command.Parameters.AddWithValue("@lastUpdate", DateTime.Now);
                    command.Parameters.AddWithValue("@lastUpdateBy", "test");
                    object result = command.ExecuteScalar();
                       
                    if (result == null)
                    {
                        using (MySqlCommand nameInsert = new MySqlCommand("INSERT INTO customer (customerName, addressId, active, createDate, createdBy, lastUpdate, lastUpdateBy) VALUES (@customerName, @addressId, @active, @createDate, @createdBy, @lastUpdate, @lastUpdateBy);", connection))
                        {
                            nameInsert.Parameters.AddWithValue("@addressId", addressId);
                            nameInsert.Parameters.AddWithValue("@active", 1);
                            nameInsert.Parameters.AddWithValue("@customerName", c.Name);
                            nameInsert.Parameters.AddWithValue("@createDate", DateTime.Now);
                            nameInsert.Parameters.AddWithValue("@createdBy", "test");
                            nameInsert.Parameters.AddWithValue("@lastUpdate", DateTime.Now);
                            nameInsert.Parameters.AddWithValue("@lastUpdateBy", "test");

                            nameInsert.ExecuteNonQuery();
                        }
                    }
                    
                }

                
            }
            
        }

        public List<CustomerListItem> GetCustomerList()
        {
            var allCustomers = new List<CustomerListItem>();

            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string allCustomerSql = @"SELECT customerName, customerId FROM customer";

                using (MySqlCommand command = new MySqlCommand(allCustomerSql, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allCustomers.Add(new CustomerListItem
                        {
                            Name = reader.GetString("customerName"),
                            Id = reader.GetInt32("customerId")
                        });
                    }
                }
            } 
            return allCustomers;
        }


        public Customer getCustomerInfo(int customerId)
        {
            Customer customer = null;

            using(MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                
                string addressSql = @"SELECT customerName, address, address2, postalCode, phone, city, country FROM customer
                                    INNER JOIN address ON customer.addressId = address.addressId
                                    INNER JOIN city ON address.cityId = city.cityId
                                    INNER JOIN country ON city.countryId = country.countryId
                                    WHERE customer.customerId = @customerId";

                using (MySqlCommand command = new MySqlCommand(addressSql, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);

                    using (var reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            customer = new Customer
                            {
                                Name = reader.GetString("customerName"),
                                Address = reader.GetString("address"),
                                AddressTwo = reader.GetString("address2"),
                                PhoneNumber = reader.GetString("phone"),
                                City = reader.GetString("city"),
                                ZipCode = reader.GetString("postalCode"),
                                Country = reader.GetString("country")
                            };
                        }
                        
                    }
                }
            }
            return customer;
        }

        public void updateCustomer(Customer customer)
        {
            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string updateCustomerSql = @"UPDATE customer
                                    INNER JOIN address ON customer.addressId = address.addressId
                                    INNER JOIN city ON address.cityId = city.cityId
                                    INNER JOIN country ON city.countryId = country.countryId
                                    SET customer.customerName = @name,
                                    address.address = @address,
                                    address.address2 = @address2,
                                    address.postalCode = @zipCode,
                                    address.phone = @phone,
                                    city.city = @city,
                                    country.country = @country
                                    WHERE customer.customerId = @customerId";

                using (MySqlCommand command = new MySqlCommand(updateCustomerSql, connection))
                {
                    command.Parameters.AddWithValue("@name", customer.Name);
                    command.Parameters.AddWithValue("@address", customer.Address);
                    command.Parameters.AddWithValue("@address2", customer.AddressTwo);
                    command.Parameters.AddWithValue("@zipCode", customer.ZipCode);
                    command.Parameters.AddWithValue("@phone", customer.PhoneNumber);
                    command.Parameters.AddWithValue("@city", customer.City);
                    command.Parameters.AddWithValue("@country", customer.Country);
                    command.Parameters.AddWithValue("@customerId", customer.CustomerId);

                    command.ExecuteNonQuery();
                }
            }
        }

        public bool customerHasAppts(int customerId)
        {
            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string checkForAppts = @"SELECT COUNT(*) FROM appointment WHERE customerId = @customerId";

                using(MySqlCommand command = new MySqlCommand(checkForAppts, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void deleteCustomer(int customerId)
        {
            using(MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string deleteCustomerSql = @"DELETE FROM customer WHERE customerId = @customerId";

                using (MySqlCommand command = new MySqlCommand(deleteCustomerSql, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
    
}
