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
    public partial class AddAppt : Form
    {
        private int customerId;
        public AddAppt(int customerId)
        {
            InitializeComponent();
            this.customerId=customerId;
        }

        private void AddAppt_Load(object sender, EventArgs e)
        {
            AppointmentRepo appointmentRepo = new AppointmentRepo();
            var newApptInfo = appointmentRepo.GetCustomerNameAppt(customerId);

            addApptCustomerText.Text = newApptInfo.Name;

        }

        private void addApptSaveBtn_Click(object sender, EventArgs e)
        {
            bool hasEmptyField = false;


            TimeSpan businessDayStart = new TimeSpan(9, 0, 0);
            TimeSpan businessDayEnd = new TimeSpan(17, 0, 0);

            DateTime localStart = addApptStartTimePicker.Value;
            DateTime localEnd = addApptEndTimePicker.Value;

            TimeZoneInfo estTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            DateTime estStart = TimeZoneInfo.ConvertTime(localStart, TimeZoneInfo.Local, estTimeZone);
            DateTime estEnd = TimeZoneInfo.ConvertTime(localEnd, TimeZoneInfo.Local, estTimeZone);


            TimeSpan meetingStart = estStart.TimeOfDay;
            TimeSpan meetingEnd = estEnd.TimeOfDay;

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


            if(meetingStart <  businessDayStart || meetingEnd > businessDayEnd || estStart.Date != estEnd.Date)
            {
                MessageBox.Show("All meetings must be scheduled between 9am and 5pm on the same day.");
                return;
            }

            if(estStart.DayOfWeek == DayOfWeek.Saturday || estStart.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show("Meeting can only be scheduled Monday - Friday");
                return;
            }

            DateTime utcStart = TimeZoneInfo.ConvertTimeToUtc(localStart);
            DateTime utcEnd = TimeZoneInfo.ConvertTimeToUtc(localEnd);

            


            var apptInfo = new Appointment
            {
                CustomerId = customerId,
                CustomerName = addApptCustomerText.Text.Trim(),
                Title = addApptTitleText.Text.Trim(),
                Description = addApptDescriptionText.Text.Trim(),
                Location = addApptLocationText.Text.Trim(),
                Contact = addApptContactText.Text.Trim(),
                Type = addApptTypeText.Text.Trim(),
                Url = addApptUrlText.Text.Trim(),
                StartTime = utcStart,
                EndTime = utcEnd
            };

            var appointmentRepo = new AppointmentRepo();

            bool hasOverlap = appointmentRepo.AppointmentOverlap(utcStart, utcEnd);

            if(hasOverlap)
            {
                MessageBox.Show("This time and date conflicts with another already scheduled appointment.");
                return;
            }    

            appointmentRepo.AddAppointment(apptInfo);


            this.Close();
        }

        
    }
}
