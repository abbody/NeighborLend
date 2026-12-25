using NeighborLend.Models;
using NeighborLend.Services;

namespace NeighborLend.Views
{
    public partial class AddToolPage : ContentPage
    {
        private bool _isAvailable = true;
        private string _selectedImageUrl = "app_logo.png";

        public AddToolPage()
        {
            InitializeComponent();
        }

        private async void OnSelectPhotoTapped(object? sender, TappedEventArgs e)
        {
            await PickPhotoFromGalleryAsync();
        }

        private async void OnSelectPhotoClicked(object? sender, EventArgs e)
        {
            await PickPhotoFromGalleryAsync();
        }

        private async void OnTakePhotoClicked(object? sender, EventArgs e)
        {
            await TakePhotoWithCameraAsync();
        }

        private async Task PickPhotoFromGalleryAsync()
        {
            try
            {
                var photo = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Select Tool Photo"
                });

                await ProcessSelectedPhotoAsync(photo);
            }
            catch (PermissionException)
            {
                await DisplayAlertAsync("Permission Denied", "Please grant photo permission in your phone settings to select a picture from your gallery.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Could not load photo: {ex.Message}", "OK");
            }
        }

        private async Task TakePhotoWithCameraAsync()
        {
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await DisplayAlertAsync("Not Supported", "Camera capture is not supported on this device.", "OK");
                    return;
                }

                var photo = await MediaPicker.Default.CapturePhotoAsync();
                await ProcessSelectedPhotoAsync(photo);
            }
            catch (PermissionException)
            {
                await DisplayAlertAsync("Permission Denied", "Please grant camera permission in your phone settings to take tool photos.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Could not take photo: {ex.Message}", "OK");
            }
        }

        private async Task ProcessSelectedPhotoAsync(FileResult? photo)
        {
            if (photo == null) return;

            string dataUri = await ImageHelper.ToDataUriAsync(photo);

            _selectedImageUrl = dataUri;
            PhotoPreviewImage.Source = ImageHelper.ToImageSource(dataUri);
            PhotoPreviewContainer.IsVisible = true;
            PhotoPromptContainer.IsVisible = false;
        }

        private void OnStatusAvailableClicked(object? sender, EventArgs e)
        {
            _isAvailable = true;
            StatusAvailableBtn.BackgroundColor = Color.FromArgb("#6CF8BB");
            StatusAvailableBtn.TextColor = Color.FromArgb("#00714D");
            StatusBorrowedBtn.BackgroundColor = Color.FromArgb("#EAEDFF");
            StatusBorrowedBtn.TextColor = Color.FromArgb("#3D4A42");
        }

        private void OnStatusBorrowedClicked(object? sender, EventArgs e)
        {
            _isAvailable = false;
            StatusBorrowedBtn.BackgroundColor = Color.FromArgb("#FFDDB8");
            StatusBorrowedBtn.TextColor = Color.FromArgb("#825100");
            StatusAvailableBtn.BackgroundColor = Color.FromArgb("#EAEDFF");
            StatusAvailableBtn.TextColor = Color.FromArgb("#3D4A42");
        }

        private async void OnSubmitToolClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ToolNameEntry.Text))
            {
                await DisplayAlertAsync("Validation", "Please enter a tool name & model.", "OK");
                return;
            }

            string category = CategoryPicker.SelectedItem?.ToString() ?? "Power Tools & Drilling";
            string catKey = CategoryHelper.GetKey(category);

            var newTool = new ToolItem
            {
                Id = "tool-" + Guid.NewGuid().ToString("N")[..8],
                Title = ToolNameEntry.Text.Trim(),
                Category = category,
                CategoryKey = catKey,
                Subtitle = category,
                Description = ToolDescriptionEditor.Text?.Trim() ?? string.Empty,
                ModelNumber = "Community Shared Tool",
                ImageUrl = _selectedImageUrl,
                IsAvailable = _isAvailable,
                OwnerId = DataService.Instance.CurrentUserId,
                OwnerName = DataService.Instance.CurrentUserName,
                Location = "Garage Lockbox",
                Terms = string.Empty,
                IsUserOwned = true,
                BorrowerInfo = _isAvailable ? "Ready in Lockbox" : "Currently Borrowed"
            };

            try
            {
                await DataService.Instance.AddToolAsync(newTool);
                await DisplayAlertAsync("Tool Listed!", $"{newTool.Title} has been saved to Firebase and added to your sharing pool.", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Firebase Error", ex.Message, "OK");
            }
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
