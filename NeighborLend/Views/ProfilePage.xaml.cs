using NeighborLend.Models;
using NeighborLend.Services;

namespace NeighborLend.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await DataService.Instance.LoadToolsFromFirebaseAsync();
            LoadMyTools();
        }

        private void LoadMyTools()
        {
            ProfileNameLabel.Text = DataService.Instance.CurrentUserName;
            ProfileInitialsLabel.Text = DataService.Instance.CurrentUserInitials;

            var myTools = DataService.Instance.Tools.Where(t => t.IsUserOwned).ToList();
            ProfileSubtitleLabel.Text = $"Neighborhood Equipment Steward • {myTools.Count} Tools Shared";

            BindableLayout.SetItemsSource(MyToolsList, myTools);
            ProfileEmptyState.IsVisible = myTools.Count == 0;
            MyToolsList.IsVisible = myTools.Count > 0;
        }

        private async void OnAddToolClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddToolPage));
        }

        private async void OnEditToolClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is ToolItem tool)
            {
                await Shell.Current.GoToAsync($"{nameof(EditToolPage)}?id={tool.Id}");
            }
        }

        private async void OnAboutClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AboutPage));
        }

        private async void OnSignOutClicked(object? sender, EventArgs e)
        {
            bool confirm = await DisplayAlertAsync("Sign Out", "Are you sure you want to log out of NeighborLend?", "Log Out", "Cancel");
            if (confirm)
            {
                DataService.Instance.CurrentUser = null;
                await Shell.Current.GoToAsync("//login");
            }
        }
    }
}
