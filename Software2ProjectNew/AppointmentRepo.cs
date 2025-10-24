using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Software2ProjectNew
{
    public class AppointmentRepo
    {
        private string databaseConnection;


        public AppointmentRepo()
        {
            databaseConnection = ConfigurationManager.ConnectionStrings["ClientScheduleConnection"].ConnectionString;
        }

        public CustomerListItem GetCustomerNameAppt(int customerId)
        {
            CustomerListItem customerInformation = null;
            string Name;

            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string customerInfo = @"SELECT customerName FROM customer WHERE customerId = @customerId";

                using (MySqlCommand command = new MySqlCommand(customerInfo, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);

                    using(var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customerInformation = new CustomerListItem()
                            {
                                Name = reader.GetString("customerName"),
                                Id = customerId
                            };
                        }
                    }
                }
            }
            return customerInformation;
        }

        public bool AppointmentOverlap(DateTime startTime, DateTime endTime, int? appointmentId = null)
        {
            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string overlapAptSql = @"SELECT COUNT(*) FROM appointment
                                        WHERE (start < @end AND end > @start)";
                if (appointmentId.HasValue)
                {
                    overlapAptSql += "AND appointmentId <> @appointmentId";
                }

                using (MySqlCommand command = new MySqlCommand(overlapAptSql, connection))
                {
                    command.Parameters.AddWithValue("@start", startTime);
                    command.Parameters.AddWithValue("@end", endTime);

                    if(appointmentId.HasValue)
                    {
                        command.Parameters.AddWithValue("@appointmentId", appointmentId);
                    }

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void AddAppointment(Appointment apptInfo)
        {
            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

              
                string addApptSql = @"INSERT INTO appointment (customerId, userId, title, description, location, contact, type, url, start, end, createDate, createdBy, lastUpdateBy) VALUES(@customerId, @userId, @title, @description, @location, @contact, @type, @url, @start, @end, @createDate, @createdBy, @lastUpdateBy)";

                using (MySqlCommand command = new MySqlCommand(addApptSql, connection))
                {
                    command.Parameters.AddWithValue("@customerId", apptInfo.CustomerId);
                    command.Parameters.AddWithValue("@userId", 1);
                    command.Parameters.AddWithValue("@title", apptInfo.Title);
                    command.Parameters.AddWithValue("@description", apptInfo.Description);
                    command.Parameters.AddWithValue("@location", apptInfo.Location);
                    command.Parameters.AddWithValue("@contact", apptInfo.Contact);
                    command.Parameters.AddWithValue("@type", apptInfo.Type);
                    command.Parameters.AddWithValue("@url", apptInfo.Url);
                    command.Parameters.AddWithValue("@start", apptInfo.StartTime);
                    command.Parameters.AddWithValue("@end", apptInfo.EndTime);
                    command.Parameters.AddWithValue("@createDate", DateTime.Now);
                    command.Parameters.AddWithValue("@createdBy", "test");
                    command.Parameters.AddWithValue("@lastUpdateBy", "test");

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<AppointmentListItem> ApptsByDate(DateTime apptDate)
        {
            var appointments = new List<AppointmentListItem>();

            using(MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string apptsSql = @"SELECT appointmentId, customerName, location, start, end FROM appointment 
                                   JOIN customer ON appointment.customerId = customer.customerId
                                    WHERE DATE(start) = @date";

                using(MySqlCommand command = new MySqlCommand(apptsSql, connection))
                {
                    command.Parameters.AddWithValue("@date", apptDate);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime apptStart = reader.GetDateTime("start");
                            DateTime apptEnd = reader.GetDateTime("end");
                            DateTime localStartTime = TimeZoneInfo.ConvertTimeFromUtc(apptStart, TimeZoneInfo.Local);
                            DateTime localEndTime = TimeZoneInfo.ConvertTimeFromUtc(apptEnd, TimeZoneInfo.Local);

                            appointments.Add(new AppointmentListItem()
                            {
                                AppointmentId = reader.GetInt32("appointmentId"),
                                Name = reader.GetString("customerName"),
                                Location = reader.GetString("location"),
                                Start = localStartTime,
                                End = localEndTime
                            });
                        }
                    }
                }
            }
            return appointments;
        }



        public Appointment getApptInfo(int appointmentId)
        {
            Appointment appt = null;

            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();


                string apptSql = @"SELECT appointmentId, appointment.customerId, customerName, title, description, location, contact, type, url, start, end FROM appointment
                                  JOIN customer ON appointment.customerId = customer.customerId
                                   WHERE appointment.appointmentId = @appointmentId";

                using (MySqlCommand command = new MySqlCommand(apptSql, connection))
                {
                    command.Parameters.AddWithValue("@appointmentId", appointmentId);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            appt = new Appointment
                            {
                                AppointmentId = reader.GetInt32("appointmentId"),
                                CustomerId = reader.GetInt32("customerId"),
                                CustomerName = reader.GetString("customerName"),
                                Title = reader.GetString("title"),
                                Description = reader.GetString("description"),
                                Location = reader.GetString("location"),
                                Contact = reader.GetString("contact"),
                                Type = reader.GetString("type"),
                                Url = reader.GetString("url"),
                                StartTime = reader.GetDateTime("start"),
                                EndTime = reader.GetDateTime("end")
                            };
                        }

                    }
                }
            }
            return appt;
        }

        public void updateAppointment(Appointment apptToUpdate, int appointmentId)
        {
            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string updateSql = @"UPDATE appointment SET customerId = @customerId, userId = @userId, title = @title, description = @description, `location` = @location, contact = @contact, `type` = @type, url = @url, `start` = @start, `end` = @end, createDate = @createDate, createdBy = @createdBy, lastUpdateBy = @lastUpdateBy
                                       WHERE appointmentId = @appointmentId";


                using (MySqlCommand command = new MySqlCommand(updateSql, connection))
                {
                    command.Parameters.AddWithValue("@appointmentId", appointmentId);
                    command.Parameters.AddWithValue("@customerId", apptToUpdate.CustomerId);
                    command.Parameters.AddWithValue("@userId", 1);
                    command.Parameters.AddWithValue("@title", apptToUpdate.Title);
                    command.Parameters.AddWithValue("@description", apptToUpdate.Description);
                    command.Parameters.AddWithValue("@location", apptToUpdate.Location);
                    command.Parameters.AddWithValue("@contact", apptToUpdate.Contact);
                    command.Parameters.AddWithValue("@type", apptToUpdate.Type);
                    command.Parameters.AddWithValue("@url", apptToUpdate.Url);
                    command.Parameters.AddWithValue("@start", apptToUpdate.StartTime);
                    command.Parameters.AddWithValue("@end", apptToUpdate.EndTime);
                    command.Parameters.AddWithValue("@createDate", DateTime.Now);
                    command.Parameters.AddWithValue("@createdBy", "test");
                    command.Parameters.AddWithValue("@lastUpdateBy", "test");

                    command.ExecuteNonQuery();
                }
            }
        }

        public void deleteAppt(int appointmentId)
        {
            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string deleteApptSql = @"DELETE FROM appointment WHERE appointmentId = @appointmentId";

                using (MySqlCommand command = new MySqlCommand(deleteApptSql, connection))
                {
                    command.Parameters.AddWithValue("@appointmentId", appointmentId);

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<(string Month, string Type, int Count)> apptsByMonthReport()
        {
            var results = new List<(string, string, int)>();

            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string typeSql = @"SELECT type, start FROM appointment";

                using(MySqlCommand command = new MySqlCommand(typeSql, connection))
                using(var reader = command.ExecuteReader())
                {

                    var appts = new List<(string Type, DateTime Start)>();

                    while (reader.Read())
                    {
                        appts.Add((
                            reader.GetString("type"),
                            reader.GetDateTime("start")
                            ));
                    }

                    var groupedAppts = appts.GroupBy(i => new
                    {
                        Month = i.Start.ToString("MMMM"),
                        i.Type
                    })
                        .Select(j => (j.Key.Month, j.Key.Type, Count: j.Count()))
                        .OrderBy(k => (DateTime.ParseExact(k.Month, "MMMM", null).Month))
                        .ToList();

                    results.AddRange(groupedAppts);

                }
            }
            return results;
        }
       
        public List<(string user, string title, string type, DateTime start, DateTime end)> userScheduleReport()
        {
            var results = new List<(string, string, string, DateTime, DateTime)>();

            using(MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string reportSql = @"SELECT user.userName, appointment.title, appointment.type, appointment.start, appointment.end
                                    FROM appointment
                                    JOIN user ON appointment.userId = user.userId
                                    ORDER BY user.userName, appointment.start";

                using(MySqlCommand command = new MySqlCommand(reportSql, connection))
                using(var reader =  command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime apptStart = reader.GetDateTime("start");
                        DateTime apptEnd = reader.GetDateTime("end");
                        DateTime localStartTime = TimeZoneInfo.ConvertTimeFromUtc(apptStart, TimeZoneInfo.Local);
                        DateTime localEndTime = TimeZoneInfo.ConvertTimeFromUtc(apptEnd, TimeZoneInfo.Local);

                        results.Add((
                            reader.GetString("userName"),
                            reader.GetString("title"),
                            reader.GetString("type"),
                            localStartTime,
                            localEndTime
                            ));
                    }
                }

                
            }

            return results;
        }

        public List<(string CustomerName, int AppointmentCount)> customerApptsReport()
        {
            var results = new List<(string, int)>();

            using(MySqlConnection connection = new MySqlConnection(databaseConnection))
            {
                connection.Open();

                string reportSql = @"SELECT customer.customerName, appointment.appointmentId FROM appointment
                                    JOIN customer ON appointment.customerId = customer.customerId";

                using(MySqlCommand command = new MySqlCommand(reportSql, connection))
                using(var reader = command.ExecuteReader())
                {
                    var apptList = new List<(string CustomerName, int appointmentId)>();
                    while (reader.Read())
                    {
                        apptList.Add((
                            reader.GetString("customerName"),
                            reader.GetInt32("appointmentId")
                            ));
                    }

                    var apptGroups = apptList.GroupBy(i => i.CustomerName)
                        .Select(j => (CustomerName: j.Key, AppointmentCount: j.Count()))
                        .OrderByDescending(k => k.AppointmentCount)
                        .ToList();

                    results.AddRange(apptGroups);
                }
            }

            return results;
        }

    }
}
