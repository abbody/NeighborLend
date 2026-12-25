using NeighborLend.Services;

namespace NeighborLend.Views
{
    public partial class LoginPage : ContentPage
    {
        private bool _isRegisterMode = false;

        public LoginPage()
        {
            InitializeComponent();
        }

        private void OnLoginTabClicked(object? sender, EventArgs e)
        {
            SetMode(false);
        }

        private void OnRegisterTabClicked(object? sender, EventArgs e)
        {
            SetMode(true);
        }

        private void OnSwitchModeTapped(object? sender, TappedEventArgs e)
        {
            SetMode(!_isRegisterMode);
        }

        private void SetMode(bool isRegister)
        {
            _isRegisterMode = isRegister;

            if (_isRegisterMode)
            {
                RegisterTabBtn.BackgroundColor = Color.FromArgb("#006948");
                RegisterTabBtn.TextColor = Colors.White;
                LoginTabBtn.BackgroundColor = Colors.Transparent;
                LoginTabBtn.TextColor = Color.FromArgb("#3D4A42");

                FullNameContainer.IsVisible = true;
                SubmitBtn.Text = "Create Member Account";
                FooterPromptLabel.Text = "Already have an account?";
                SwitchModeLabel.Text = "Log in";
            }
            else
            {
                LoginTabBtn.BackgroundColor = Color.FromArgb("#006948");
                LoginTabBtn.TextColor = Colors.White;
                RegisterTabBtn.BackgroundColor = Colors.Transparent;
                RegisterTabBtn.TextColor = Color.FromArgb("#3D4A42");

                FullNameContainer.IsVisible = false;
                SubmitBtn.Text = "Log in";
                FooterPromptLabel.Text = "Don't have an account?";
                SwitchModeLabel.Text = "Register";
            }
        }

        private async void OnSubmitClicked(object? sender, EventArgs e)
        {
            string email = EmailEntry.Text?.Trim() ?? string.Empty;
            string password = PasswordEntry.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlertAsync("Validation", "Please enter your email and password.", "OK");
                return;
            }

            SubmitBtn.IsEnabled = false;

            try
            {
                if (_isRegisterMode)
                {
                    string fullName = FullNameEntry.Text?.Trim() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(fullName))
                    {
                        await DisplayAlertAsync("Validation", "Please enter your full name.", "OK");
                        return;
                    }

                    await DataService.Instance.RegisterUserAsync(fullName, email, password);
                    await Shell.Current.GoToAsync("//main/home");
                }
                else
                {
                    var user = await DataService.Instance.LoginUserAsync(email, password);
                    if (user == null)
                    {
                        await DisplayAlertAsync("Sign In Failed", "Invalid email or password, or account not registered yet.", "OK");
                        return;
                    }

                    await Shell.Current.GoToAsync("//main/home");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Firebase Error", ex.Message, "OK");
            }
            finally
            {
                SubmitBtn.IsEnabled = true;
            }
        }

        private async void OnAboutClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AboutPage));
        }
    }
}
