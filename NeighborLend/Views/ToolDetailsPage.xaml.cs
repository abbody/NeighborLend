using NeighborLend.Models;
using NeighborLend.Services;

namespace NeighborLend.Views
{
    [QueryProperty(nameof(ToolId), "id")]
    public partial class ToolDetailsPage : ContentPage
    {
        private ToolItem? _tool;

        public string ToolId
        {
            set => LoadTool(value);
        }

        public ToolDetailsPage()
        {
            InitializeComponent();
        }

        private void LoadTool(string id)
        {
            _tool = DataService.Instance.GetToolById(id) ?? DataService.Instance.Tools.FirstOrDefault();
            if (_tool != null)
            {
                ToolTitleLabel.Text = _tool.Title;
                ToolModelLabel.Text = string.IsNullOrEmpty(_tool.ModelNumber) ? _tool.Subtitle : _tool.ModelNumber;
                ToolDescriptionLabel.Text = _tool.Description;
                CategoryBadgeLabel.Text = _tool.Category;
                OwnerNameLabel.Text = _tool.OwnerName;
                OwnerInitialsLabel.Text = string.IsNullOrEmpty(_tool.OwnerName) ? "NL" : string.Concat(_tool.OwnerName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => w[0]));
                ToolImage.Source = _tool.DisplayImage;

                UpdateAvailabilityUI();
            }
        }

        private void UpdateAvailabilityUI()
        {
            if (_tool == null) return;

            if (_tool.IsUserOwned)
            {
                StatusBadgeBorder.BackgroundColor = Color.FromArgb("#EAEDFF");
                StatusBadgeLabel.Text = "• Your Listed Tool";
                StatusBadgeLabel.TextColor = Color.FromArgb("#131B2E");
                BorrowActionBtn.Text = "Your Tool (Cannot Borrow)";
                BorrowActionBtn.BackgroundColor = Color.FromArgb("#8A938D");
                return;
            }

            if (_tool.IsAvailable)
            {
                StatusBadgeBorder.BackgroundColor = Color.FromArgb("#6CF8BB");
                StatusBadgeLabel.Text = "• Available to Borrow";
                StatusBadgeLabel.TextColor = Color.FromArgb("#00714D");
                BorrowActionBtn.Text = "🔑 Borrow This Tool";
                BorrowActionBtn.BackgroundColor = Color.FromArgb("#006948");
            }
            else
            {
                StatusBadgeBorder.BackgroundColor = Color.FromArgb("#FFDDB8");
                StatusBadgeLabel.Text = "• Currently Borrowed";
                StatusBadgeLabel.TextColor = Color.FromArgb("#825100");
                BorrowActionBtn.Text = "Currently Borrowed";
                BorrowActionBtn.BackgroundColor = Color.FromArgb("#825100");
            }
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        private async void OnMessageOwnerClicked(object? sender, EventArgs e)
        {
            if (_tool == null) return;

            if (_tool.IsUserOwned)
            {
                await DisplayAlertAsync("Your Tool", "This tool is in your sharing pool! You can manage it from your Profile.", "OK");
                return;
            }

            try
            {
                await DataService.Instance.GetOrCreateChatRoomAsync(_tool);
                await Shell.Current.GoToAsync("//main/chat");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Chat Error", ex.Message, "OK");
            }
        }

        private async void OnBorrowActionClicked(object? sender, EventArgs e)
        {
            if (_tool == null) return;

            if (_tool.IsUserOwned)
            {
                await DisplayAlertAsync("Cannot Borrow", "You added this tool to the community pool and cannot borrow your own tool.", "OK");
                return;
            }

            if (!_tool.IsAvailable)
            {
                await DisplayAlertAsync("Unavailable", "This tool is currently borrowed by another neighbor.", "OK");
                return;
            }

            BorrowActionBtn.Text = "⏳ Reserving...";
            BorrowActionBtn.IsEnabled = false;

            try
            {
                await DataService.Instance.BorrowToolAsync(_tool);
                UpdateAvailabilityUI();
                await DisplayAlertAsync("Success!", $"Borrow request confirmed for {_tool.Title}! Recorded in Firebase.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Firebase Error", ex.Message, "OK");
            }
            finally
            {
                BorrowActionBtn.IsEnabled = true;
            }
        }
    }
}
