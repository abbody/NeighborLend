using NeighborLend.Models;
using NeighborLend.Services;

namespace NeighborLend.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await DataService.Instance.LoadToolsFromFirebaseAsync();

            var tools = DataService.Instance.Tools.Take(4).ToList();
            BindableLayout.SetItemsSource(ToolsContainer, tools);
            HomeEmptyState.IsVisible = tools.Count == 0;
            ToolsContainer.IsVisible = tools.Count > 0;
        }

        private async void OnAddToolClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddToolPage));
        }

        private async void OnViewAllClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//main/browse");
        }

        private async void OnProfileTapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("//main/profile");
        }

        private async void OnToolCardTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is ToolItem tool)
            {
                await Shell.Current.GoToAsync($"{nameof(ToolDetailsPage)}?id={tool.Id}");
            }
        }

        private async void OnBorrowClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is ToolItem tool)
            {
                if (tool.IsUserOwned)
                {
                    await DisplayAlertAsync("Your Tool", "You added this tool to the community pool and cannot borrow your own tool.", "OK");
                    return;
                }
                await Shell.Current.GoToAsync($"{nameof(ToolDetailsPage)}?id={tool.Id}");
            }
        }
    }
}
