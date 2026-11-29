namespace Lab10_part1
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
            var savedUser = Preferences.Get("Name", "User");
            WelcomeLabel.Text = $"Welcome, {savedUser}!";
        }

        private async void OpenPage1_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Page1());
        }

        private async void Logout_Clicked(object sender, EventArgs e)
        {
            Preferences.Remove("Name");
            Preferences.Remove("Pass");
            await Navigation.PopAsync();
        }
    }
}
// Updated from cloned repo
