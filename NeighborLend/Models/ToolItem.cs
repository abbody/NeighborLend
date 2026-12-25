using System.Text.Json.Serialization;
using NeighborLend.Services;

namespace NeighborLend.Models
{
    public class ToolItem : ObservableObject, IHasId
    {
        private string _id = string.Empty;
        private string _title = string.Empty;
        private string _category = string.Empty;
        private string _categoryKey = "power";
        private string _subtitle = string.Empty;
        private string _description = string.Empty;
        private string _modelNumber = string.Empty;
        private string _imageUrl = string.Empty;
        private bool _isAvailable = true;
        private string _badge = string.Empty;
        private string _ownerId = string.Empty;
        private string _ownerName = string.Empty;
        private string _location = string.Empty;
        private string _terms = string.Empty;
        private bool _isUserOwned = false;
        private string _borrowerInfo = string.Empty;
        private string _createdAt = DateTime.UtcNow.ToString("o");

        public string Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        public string CategoryKey
        {
            get => _categoryKey;
            set => SetProperty(ref _categoryKey, value);
        }

        public string Subtitle
        {
            get => _subtitle;
            set => SetProperty(ref _subtitle, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string ModelNumber
        {
            get => _modelNumber;
            set => SetProperty(ref _modelNumber, value);
        }

        public string ImageUrl
        {
            get => _imageUrl;
            set
            {
                if (SetProperty(ref _imageUrl, value))
                {
                    _displayImage = null;
                    _displayImageResolved = false;
                    OnPropertyChanged(nameof(DisplayImage));
                }
            }
        }

        private ImageSource? _displayImage;
        private bool _displayImageResolved;

        /// <summary>The photo as an ImageSource (decoded once and cached). Not saved to Firebase.</summary>
        [JsonIgnore]
        public ImageSource? DisplayImage
        {
            get
            {
                if (!_displayImageResolved)
                {
                    _displayImage = ImageHelper.ToImageSource(_imageUrl);
                    _displayImageResolved = true;
                }
                return _displayImage;
            }
        }

        public bool IsAvailable
        {
            get => _isAvailable;
            set
            {
                if (SetProperty(ref _isAvailable, value))
                {
                    OnPropertyChanged(nameof(StatusText));
                    OnPropertyChanged(nameof(StatusBgColor));
                    OnPropertyChanged(nameof(StatusTextColor));
                    OnPropertyChanged(nameof(StatusDotColor));
                    OnPropertyChanged(nameof(ActionButtonText));
                    OnPropertyChanged(nameof(ActionButtonBgColor));
                }
            }
        }

        [JsonIgnore]
        public string StatusText => IsAvailable ? "Available" : "Borrowed";

        [JsonIgnore]
        public string StatusBgColor => IsAvailable ? "#6CF8BB" : "#FFDDB8";

        [JsonIgnore]
        public string StatusTextColor => IsAvailable ? "#00714D" : "#825100";

        [JsonIgnore]
        public string StatusDotColor => IsAvailable ? "#006948" : "#825100";

        public string Badge
        {
            get => _badge;
            set
            {
                SetProperty(ref _badge, value);
                OnPropertyChanged(nameof(HasBadge));
            }
        }

        [JsonIgnore]
        public bool HasBadge => !string.IsNullOrWhiteSpace(Badge);

        public string OwnerId
        {
            get => _ownerId;
            set => SetProperty(ref _ownerId, value);
        }

        public string OwnerName
        {
            get => _ownerName;
            set => SetProperty(ref _ownerName, value);
        }

        public string Location
        {
            get => _location;
            set => SetProperty(ref _location, value);
        }

        public string Terms
        {
            get => _terms;
            set => SetProperty(ref _terms, value);
        }

        [JsonIgnore]
        public bool IsUserOwned
        {
            get
            {
                try
                {
                    var ds = DataService.Instance;
                    if (ds != null)
                    {
                        string currentUserId = ds.CurrentUserId;
                        if (!string.IsNullOrEmpty(OwnerId) && !string.IsNullOrEmpty(currentUserId))
                        {
                            return string.Equals(OwnerId, currentUserId, StringComparison.OrdinalIgnoreCase);
                        }

                        if (!string.IsNullOrEmpty(OwnerName) && ds.CurrentUser != null && !string.IsNullOrEmpty(ds.CurrentUser.FullName))
                        {
                            return string.Equals(OwnerName, ds.CurrentUser.FullName, StringComparison.OrdinalIgnoreCase);
                        }
                    }
                }
                catch { }

                return _isUserOwned;
            }
            set
            {
                if (SetProperty(ref _isUserOwned, value))
                {
                    OnPropertyChanged(nameof(ActionButtonText));
                    OnPropertyChanged(nameof(ActionButtonBgColor));
                }
            }
        }

        [JsonIgnore]
        public string ActionButtonText
        {
            get
            {
                if (IsUserOwned) return "Your Tool";
                return IsAvailable ? "🔑 Borrow" : "Borrowed";
            }
        }

        [JsonIgnore]
        public string ActionButtonBgColor
        {
            get
            {
                if (IsUserOwned) return "#8A938D";
                return IsAvailable ? "#006948" : "#825100";
            }
        }

        public string BorrowerInfo
        {
            get => _borrowerInfo;
            set => SetProperty(ref _borrowerInfo, value);
        }

        public string CreatedAt
        {
            get => _createdAt;
            set => SetProperty(ref _createdAt, value);
        }
    }
}
