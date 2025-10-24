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

    }
}
