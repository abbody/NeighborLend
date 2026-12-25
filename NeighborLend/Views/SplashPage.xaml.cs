namespace NeighborLend.Views
{
    public partial class SplashPage : ContentPage
    {
        public SplashPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // Optional brief delay, then auto-navigate to Login if user doesn't press button
            await Task.Delay(2000);
            if (Navigation != null && Navigation.NavigationStack.Count > 0 && Navigation.NavigationStack[^1] == this)
            {
                await Shell.Current.GoToAsync("//login");
            }
        }

        private async void OnGetStartedClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//login");
        }
    }
}

