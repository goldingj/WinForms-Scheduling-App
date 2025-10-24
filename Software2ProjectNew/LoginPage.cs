using System.CodeDom;
using System.Net.Http;
using System.Text.Json;
using MySql.Data.MySqlClient;
using System.Resources;
using System.Globalization;
using System.Threading;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System.Configuration;
using Org.BouncyCastle.Asn1;

namespace Software2ProjectNew
{
    public partial class LoginPage : Form
    {
        ResourceManager rm;
        private string databaseConnection = ConfigurationManager.ConnectionStrings["ClientScheduleConnection"].ConnectionString;
        private static HttpClient client = new HttpClient();
        public LoginPage()
        { 

            InitializeComponent();

            rm = new ResourceManager("Software2ProjectNew.Languages", typeof(LoginPage).Assembly);
            
        }

        private async Task <string> getLocationInfoAsync()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("http://ip-api.com/json/");

                if (response.IsSuccessStatusCode)
                {
                    string responseJson = await response.Content.ReadAsStringAsync();

                    using (JsonDocument doc = JsonDocument.Parse(responseJson))
                    {
                        string city = doc.RootElement.GetProperty("city").GetString();
                        string country = doc.RootElement.GetProperty("country").GetString();
                        string countryCode = doc.RootElement.GetProperty("countryCode").GetString();

                        LoginUserLocationText.Text = $"{city} - {country}";

                        return (countryCode);
                    }
                }
            }
            catch (Exception ex)
            {
                LoginUserLocationText.Text = $"Error: {ex}";
            }

            return null;

        }



        private void UseLanguages()
        {
            CultureInfo ci = Thread.CurrentThread.CurrentUICulture;

            LoginUsernameLabel.Text = rm.GetString("UsernameText", ci);
            LoginPasswordLabel.Text = rm.GetString("PasswordText", ci);
            LoginPasswordBtn.Text = rm.GetString("LoginButton", ci);
            this.Text = rm.GetString("PageName", ci);
            LoginTitleLabel.Text = rm.GetString("LoginTitle", ci);
            LoginUserLocationLabel.Text = rm.GetString("UserLocation", ci);
        }
        private async void LoginPage_Load(object sender, EventArgs e)
        {
            await getLocationInfoAsync();
            var region = RegionInfo.CurrentRegion.TwoLetterISORegionName;



            string cultureCode = region == "FR" ? "fr-FR" : "en-US";
            var culture = new CultureInfo(cultureCode);

            Thread.CurrentThread.CurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;

                
            UseLanguages();
        }


        private bool LoginValidation(string username, string password)
        {
            using (MySqlConnection connection = new MySqlConnection(databaseConnection))
            {

                connection.Open();

                string loginSql = "SELECT COUNT(*) FROM user WHERE BINARY userName = @username AND BINARY password = @password";

                using (MySqlCommand command = new MySqlCommand(loginSql, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }
        private async void LoginPasswordBtn_Click(object sender, EventArgs e)
        {
            
            string countryCode = await getLocationInfoAsync();
            string region = RegionInfo.CurrentRegion.TwoLetterISORegionName;
            string cultureCode = region == "FR" ? "fr-FR" : "en-US";
            CultureInfo ci = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentUICulture = ci;
            Thread.CurrentThread.CurrentCulture = ci;

            string username = LoginUsernameText.Text;
            string password = LoginPasswordText.Text;

            if (LoginValidation(username, password))
            {
                MainPage mainPage = new MainPage();
                LogFile.LoginAttempt(username, true);
                mainPage.Show();

                this.Hide();
            }
            else
            {
                
                string loginUnsuccessful = rm.GetString("LoginError", ci);
                LogFile.LoginAttempt(username, false);
                MessageBox.Show(loginUnsuccessful);
            }

            
        }
    }
}

