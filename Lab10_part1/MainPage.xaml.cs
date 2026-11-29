using Microsoft.Data.SqlClient;

namespace Lab10_part1
{
    public partial class MainPage : ContentPage
    {
        private readonly string connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=Lab9_part2;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (Preferences.ContainsKey("Name"))
            {
                await Navigation.PushAsync(new WelcomePage());
            }
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            string username = txt1.Text?.Trim() ?? string.Empty;
            string password = txt2.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Alert", "Please enter username and password.", "OK");
                return;
            }

            try
            {
                using var con = new SqlConnection(connectionString);
                await con.OpenAsync();

                string sql = "SELECT * FROM [dbo].[usertable] WHERE username = @username AND userpass = @userpass";
                using var comm = new SqlCommand(sql, con);
                comm.Parameters.AddWithValue("@username", username);
                comm.Parameters.AddWithValue("@userpass", password);

                using var reader = await comm.ExecuteReaderAsync();
                if (reader.Read())
                {
                    Preferences.Set("Name", username);
                    Preferences.Set("Pass", password);

                    await Navigation.PushAsync(new WelcomePage());
                }
                else
                {
                    await DisplayAlert("Alert", "Wrong username or password", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void Register_Clicked(object sender, EventArgs e)
        {
            string username = txt1.Text?.Trim() ?? string.Empty;
            string password = txt2.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Alert", "Enter username and password to register.", "OK");
                return;
            }

            try
            {
                using var con = new SqlConnection(connectionString);
                await con.OpenAsync();

                string checkSql = "SELECT COUNT(1) FROM [dbo].[usertable] WHERE username = @username";
                using var checkCmd = new SqlCommand(checkSql, con);
                checkCmd.Parameters.AddWithValue("@username", username);

                int exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());
                if (exists > 0)
                {
                    await DisplayAlert("Alert", "Username already exists.", "OK");
                    return;
                }

                string insertSql = "INSERT INTO [dbo].[usertable] ([username], [userpass]) VALUES (@username, @userpass)";
                using var cmd = new SqlCommand(insertSql, con);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@userpass", password);

                await cmd.ExecuteNonQueryAsync();

                //txt1.Text = string.Empty;
                txt2.Text = string.Empty;

                await DisplayAlert("Success", "Account registered successfully.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}
// Lab 11 login page update
