using System.Text.Json.Serialization;

namespace NeighborLend.Models
{
    public class ChatMessage : ObservableObject, IHasId
    {
        private string _id = "msg-" + Guid.NewGuid().ToString("N")[..8];
        private string _roomId = string.Empty;
        private string _senderId = string.Empty;
        private string _sender = string.Empty;
        private string _initials = "ME";
        private string _text = string.Empty;
        private string _time = string.Empty;
        private bool _isFromMe = false;
        private long _timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        public string Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string RoomId
        {
            get => _roomId;
            set => SetProperty(ref _roomId, value);
        }

        public string SenderId
        {
            get => _senderId;
            set => SetProperty(ref _senderId, value);
        }

        public string Sender
        {
            get => _sender;
            set => SetProperty(ref _sender, value);
        }

        public string Initials
        {
            get => _initials;
            set => SetProperty(ref _initials, value);
        }

        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        public string Time
        {
            get => _time;
            set => SetProperty(ref _time, value);
        }

        public long Timestamp
        {
            get => _timestamp;
            set => SetProperty(ref _timestamp, value);
        }

        public bool IsFromMe
        {
            get => _isFromMe;
            set
            {
                if (SetProperty(ref _isFromMe, value))
                {
                    OnPropertyChanged(nameof(IsNotFromMe));
                    OnPropertyChanged(nameof(BubbleBgColor));
                    OnPropertyChanged(nameof(BubbleTextColor));
                    OnPropertyChanged(nameof(HorizontalLayoutAlignment));
                }
            }
        }

        [JsonIgnore]
        public bool IsNotFromMe => !IsFromMe;

        [JsonIgnore]
        public string BubbleBgColor => IsFromMe ? "#006948" : "#F2F3FF";

        [JsonIgnore]
        public string BubbleTextColor => IsFromMe ? "#FFFFFF" : "#131B2E";

        [JsonIgnore]
        public LayoutOptions HorizontalLayoutAlignment => IsFromMe ? LayoutOptions.End : LayoutOptions.Start;
    }
}
