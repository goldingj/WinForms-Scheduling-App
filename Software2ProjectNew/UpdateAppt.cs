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
    public partial class UpdateAppt : Form
    {
        private int appointmentId;
        private Appointment chosenAppt;
        public UpdateAppt(int appointmentId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;
        }

        
        private void UpdateAppt_Load(object sender, EventArgs e)
        {
            var repo = new AppointmentRepo();
            chosenAppt = repo.getApptInfo(appointmentId);

            updateApptCustomerText.Text = chosenAppt.CustomerName;
            updateApptTitleText.Text = chosenAppt.Title;
            updateApptDescriptionText.Text = chosenAppt.Description;
            updateApptLocationText.Text = chosenAppt.Location;
            updateApptContactText.Text = chosenAppt.Contact;
            updateApptTypeText.Text = chosenAppt.Type;
            updateApptUrlText.Text = chosenAppt.Url;
            

            //TimeZoneInfo est = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            DateTime estStart = TimeZoneInfo.ConvertTimeFromUtc(chosenAppt.StartTime, TimeZoneInfo.Local);
            DateTime estEnd = TimeZoneInfo.ConvertTimeFromUtc(chosenAppt.EndTime, TimeZoneInfo.Local);

            updateApptTimePicker.Value = estStart;
            updateApptEndTimePicker.Value = estEnd;
        }

        private void updateApptSaveBtn_Click(object sender, EventArgs e)
        {
            bool hasEmptyField = false;

            TimeSpan businessDayStart = new TimeSpan(9, 0, 0);
            TimeSpan businessDayEnd = new TimeSpan(17, 0, 0);

            DateTime localStart = updateApptTimePicker.Value;
            DateTime localEnd = updateApptEndTimePicker.Value;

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


                if (hasEmptyField)
                {
                    MessageBox.Show("All fields must be filled out");
                    return;
                }
            }

            if (meetingStart <  businessDayStart || meetingEnd > businessDayEnd || estStart.Date != estEnd.Date)
            {
                MessageBox.Show("All meetings must be scheduled between 9am and 5pm on the same day.");
                return;
            }

            if (estStart.DayOfWeek == DayOfWeek.Saturday || estStart.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show("Meeting can only be scheduled Monday - Friday");
                return;
            }

            DateTime utcStart = TimeZoneInfo.ConvertTimeToUtc(localStart);
            DateTime utcEnd = TimeZoneInfo.ConvertTimeToUtc(localEnd);

            var updatedApptInfo = new Appointment
            {
                AppointmentId = chosenAppt.AppointmentId,
                CustomerId = chosenAppt.CustomerId,
                CustomerName = updateApptCustomerText.Text.Trim(),
                Title = updateApptTitleText.Text.Trim(),
                Description = updateApptDescriptionText.Text.Trim(),
                Location = updateApptLocationText.Text.Trim(),
                Contact = updateApptContactText.Text.Trim(),
                Type = updateApptTypeText.Text.Trim(),
                Url = updateApptUrlText.Text.Trim(),
                StartTime = utcStart,
                EndTime = utcEnd
            };

            var apptRepo = new AppointmentRepo();
            apptRepo.updateAppointment(updatedApptInfo, appointmentId);

            this.Close();
        }
    }
}
