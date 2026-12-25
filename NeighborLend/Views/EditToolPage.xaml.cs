using NeighborLend.Models;
using NeighborLend.Services;

namespace NeighborLend.Views
{
    [QueryProperty(nameof(ToolId), "id")]
    public partial class EditToolPage : ContentPage
    {
        private ToolItem? _tool;
        private bool _isAvailable = true;

        public string ToolId
        {
            set => LoadTool(value);
        }

        public EditToolPage()
        {
            InitializeComponent();
        }

        private void LoadTool(string id)
        {
            _tool = DataService.Instance.GetToolById(id) ?? DataService.Instance.Tools.FirstOrDefault();
            if (_tool != null)
            {
                EditToolNameEntry.Text = _tool.Title;
                EditDescriptionEditor.Text = _tool.Description;
                EditToolImage.Source = _tool.DisplayImage;
                _isAvailable = _tool.IsAvailable;

                if (!string.IsNullOrEmpty(_tool.Category))
                {
                    EditCategoryPicker.SelectedItem = _tool.Category;
                }

                UpdateStatusButtons();
            }
        }

        private void UpdateStatusButtons()
        {
            if (_isAvailable)
            {
                EditStatusAvailableBtn.BackgroundColor = Color.FromArgb("#6CF8BB");
                EditStatusAvailableBtn.TextColor = Color.FromArgb("#00714D");
                EditStatusBorrowedBtn.BackgroundColor = Color.FromArgb("#EAEDFF");
                EditStatusBorrowedBtn.TextColor = Color.FromArgb("#3D4A42");
            }
            else
            {
                EditStatusBorrowedBtn.BackgroundColor = Color.FromArgb("#FFDDB8");
                EditStatusBorrowedBtn.TextColor = Color.FromArgb("#825100");
                EditStatusAvailableBtn.BackgroundColor = Color.FromArgb("#EAEDFF");
                EditStatusAvailableBtn.TextColor = Color.FromArgb("#3D4A42");
            }
        }

        private void OnStatusAvailableClicked(object? sender, EventArgs e)
        {
            _isAvailable = true;
            UpdateStatusButtons();
        }

        private void OnStatusBorrowedClicked(object? sender, EventArgs e)
        {
            _isAvailable = false;
            UpdateStatusButtons();
        }

        private async void OnChangePhotoClicked(object? sender, EventArgs e)
        {
            try
            {
                string action = await DisplayActionSheetAsync("Update Tool Photo", "Cancel", null, "🖼️ Choose from Gallery", "📷 Take Photo");
                if (action == "🖼️ Choose from Gallery")
                {
                    var photo = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
                    {
                        Title = "Select Tool Photo"
                    });
                    await ApplyNewToolPhoto(photo);
                }
                else if (action == "📷 Take Photo")
                {
                    if (!MediaPicker.Default.IsCaptureSupported)
                    {
                        await DisplayAlertAsync("Not Supported", "Camera is not supported on this device.", "OK");
                        return;
                    }

                    var photo = await MediaPicker.Default.CapturePhotoAsync();
                    await ApplyNewToolPhoto(photo);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Could not update photo: {ex.Message}", "OK");
            }
        }

        private async Task ApplyNewToolPhoto(FileResult? photo)
        {
            if (photo == null) return;

            string dataUri = await ImageHelper.ToDataUriAsync(photo);

            if (_tool != null)
            {
                _tool.ImageUrl = dataUri;
                EditToolImage.Source = _tool.DisplayImage;
            }
        }

        private async void OnSaveChangesClicked(object? sender, EventArgs e)
        {
            if (_tool == null) return;

            _tool.Title = EditToolNameEntry.Text?.Trim() ?? _tool.Title;
            _tool.Description = EditDescriptionEditor.Text?.Trim() ?? _tool.Description;
            if (EditCategoryPicker.SelectedItem != null)
            {
                string cat = EditCategoryPicker.SelectedItem.ToString()!;
                _tool.Category = cat;
                _tool.CategoryKey = CategoryHelper.GetKey(cat);
            }
            _tool.IsAvailable = _isAvailable;

            try
            {
                await DataService.Instance.UpdateToolAsync(_tool);
                await DisplayAlertAsync("Saved", $"{_tool.Title} updated in Firebase successfully!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Firebase Error", ex.Message, "OK");
            }
        }

        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            if (_tool == null) return;

            bool confirm = await DisplayAlertAsync("Delete Tool", $"Are you sure you want to remove {_tool.Title} from your community sharing pool?", "Yes, Delete", "Cancel");
            if (confirm)
            {
                try
                {
                    await DataService.Instance.DeleteToolAsync(_tool.Id);
                    await Shell.Current.GoToAsync("..");
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Firebase Error", ex.Message, "OK");
                }
            }
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}

