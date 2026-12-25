using NeighborLend.Models;
using NeighborLend.Services;

namespace NeighborLend.Views
{
    public partial class BrowsePage : ContentPage
    {
        private string _selectedCategory = "all";

        public BrowsePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await DataService.Instance.LoadToolsFromFirebaseAsync();
            FilterTools();
        }

        private void OnCategoryClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string cat)
            {
                _selectedCategory = cat;
                UpdateCategoryButtonStyles();
                FilterTools();
            }
        }

        private void UpdateCategoryButtonStyles()
        {
            if (CategoryPillsContainer == null) return;

            foreach (var child in CategoryPillsContainer.Children)
            {
                if (child is Button b && b.CommandParameter is string param)
                {
                    bool isSelected = string.Equals(param, _selectedCategory, StringComparison.OrdinalIgnoreCase);
                    b.BackgroundColor = isSelected ? Color.FromArgb("#006948") : Colors.White;
                    b.TextColor = isSelected ? Colors.White : Color.FromArgb("#3D4A42");
                    b.FontAttributes = isSelected ? FontAttributes.Bold : FontAttributes.None;
                }
            }
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            ClearSearchBtn.IsVisible = !string.IsNullOrWhiteSpace(e.NewTextValue);
            FilterTools();
        }

        private void OnClearSearchClicked(object? sender, EventArgs e)
        {
            SearchEntry.Text = string.Empty;
        }

        private void OnResetCategoriesClicked(object? sender, EventArgs e)
        {
            _selectedCategory = "all";
            SearchEntry.Text = string.Empty;
            UpdateCategoryButtonStyles();
            FilterTools();
        }

        private void FilterTools()
        {
            var query = SearchEntry.Text?.Trim().ToLowerInvariant() ?? string.Empty;
            var list = DataService.Instance.Tools.AsEnumerable();

            if (_selectedCategory != "all")
            {
                list = list.Where(t => 
                    string.Equals(t.CategoryKey, _selectedCategory, StringComparison.OrdinalIgnoreCase) ||
                    t.Category.Contains(_selectedCategory, StringComparison.OrdinalIgnoreCase) ||
                    MatchesCategoryAlias(t.Category, _selectedCategory));
            }

            if (!string.IsNullOrEmpty(query))
            {
                list = list.Where(t => t.Title.ToLowerInvariant().Contains(query)
                                    || t.Category.ToLowerInvariant().Contains(query)
                                    || t.Description.ToLowerInvariant().Contains(query));
            }

            var result = list.ToList();
            BindableLayout.SetItemsSource(BrowseToolsList, result);

            EquipmentCountLabel.Text = $"{result.Count} Available";
            bool isEmpty = result.Count == 0;
            EmptyStateContainer.IsVisible = isEmpty;
            BrowseToolsList.IsVisible = !isEmpty;
        }

        private static bool MatchesCategoryAlias(string toolCategory, string categoryKey)
        {
            if (string.IsNullOrWhiteSpace(toolCategory)) return false;

            return categoryKey switch
            {
                "power" => toolCategory.Contains("Power", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Drill", StringComparison.OrdinalIgnoreCase),
                "wood" => toolCategory.Contains("Wood", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Saw", StringComparison.OrdinalIgnoreCase),
                "garden" => toolCategory.Contains("Yard", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Lawn", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Garden", StringComparison.OrdinalIgnoreCase),
                "hand" => toolCategory.Contains("Hand", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Mechanic", StringComparison.OrdinalIgnoreCase),
                "measurement" => toolCategory.Contains("Measure", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Level", StringComparison.OrdinalIgnoreCase),
                "washers" => toolCategory.Contains("Pressure", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Washer", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Vacuum", StringComparison.OrdinalIgnoreCase),
                "painting" => toolCategory.Contains("Paint", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Decorat", StringComparison.OrdinalIgnoreCase),
                "ladders" => toolCategory.Contains("Ladder", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Access", StringComparison.OrdinalIgnoreCase),
                "plumbing" => toolCategory.Contains("Plumb", StringComparison.OrdinalIgnoreCase),
                "electrical" => toolCategory.Contains("Electr", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Test", StringComparison.OrdinalIgnoreCase),
                "moving" => toolCategory.Contains("Mov", StringComparison.OrdinalIgnoreCase) || toolCategory.Contains("Lift", StringComparison.OrdinalIgnoreCase),
                "cleaning" => toolCategory.Contains("Clean", StringComparison.OrdinalIgnoreCase),
                _ => false
            };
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

        private async void OnProfileTapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("//main/profile");
        }
    }
}
