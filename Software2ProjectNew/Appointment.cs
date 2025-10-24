using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software2ProjectNew
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int CustomerId {  get; set; }
        public string CustomerName { get; set; }
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string Contact {  get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public DateTime Date{  get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

    }
}
