using System.Text.Json.Serialization;
using NeighborLend.Services;

namespace NeighborLend.Models
{
    public class ChatRoom : ObservableObject, IHasId
    {
        private string _id = "room-" + Guid.NewGuid().ToString("N")[..8];
        private string _toolId = string.Empty;
        private string _toolTitle = string.Empty;
        private string _participant1Id = string.Empty;
        private string _participant1Name = string.Empty;
        private string _participant2Id = string.Empty;
        private string _participant2Name = string.Empty;
        private string _lastMessage = "Started a conversation";
        private string _lastMessageTime = DateTime.Now.ToString("h:mm tt");
        private long _lastTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        private string _createdAt = DateTime.UtcNow.ToString("o");

        public string Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string ToolId
        {
            get => _toolId;
            set => SetProperty(ref _toolId, value);
        }

        public string ToolTitle
        {
            get => _toolTitle;
            set => SetProperty(ref _toolTitle, value);
        }

        public string Participant1Id
        {
            get => _participant1Id;
            set => SetProperty(ref _participant1Id, value);
        }

        public string Participant1Name
        {
            get => _participant1Name;
            set => SetProperty(ref _participant1Name, value);
        }

        public string Participant2Id
        {
            get => _participant2Id;
            set => SetProperty(ref _participant2Id, value);
        }

        public string Participant2Name
        {
            get => _participant2Name;
            set => SetProperty(ref _participant2Name, value);
        }

        public string LastMessage
        {
            get => _lastMessage;
            set
            {
                if (SetProperty(ref _lastMessage, value))
                {
                    OnPropertyChanged(nameof(PreviewText));
                }
            }
        }

        public string LastMessageTime
        {
            get => _lastMessageTime;
            set => SetProperty(ref _lastMessageTime, value);
        }

        public long LastTimestamp
        {
            get => _lastTimestamp;
            set => SetProperty(ref _lastTimestamp, value);
        }

        public string CreatedAt
        {
            get => _createdAt;
            set => SetProperty(ref _createdAt, value);
        }

        // UI Display Properties (evaluated based on who is viewing)
        [JsonIgnore]
        public string DisplayTitle { get; set; } = string.Empty;

        [JsonIgnore]
        public string DisplayInitials { get; set; } = "NL";

        [JsonIgnore]
        public string DisplayToolSubtitle { get; set; } = string.Empty;

        [JsonIgnore]
        public string PreviewText => !string.IsNullOrWhiteSpace(LastMessage) ? LastMessage : "No messages yet";

        public void ConfigureDisplayForUser(string currentUserId, string currentUserName)
        {
            bool isParticipant1 = (!string.IsNullOrEmpty(currentUserId) && Participant1Id == currentUserId) ||
                                  (!string.IsNullOrEmpty(currentUserName) && string.Equals(Participant1Name, currentUserName, StringComparison.OrdinalIgnoreCase));

            string otherName = isParticipant1 ? Participant2Name : Participant1Name;
            if (string.IsNullOrWhiteSpace(otherName))
                otherName = isParticipant1 ? "Tool Owner" : "Borrower";

            DisplayTitle = otherName;

            DisplayInitials = NameHelper.GetInitials(otherName, "NL");

            DisplayToolSubtitle = !string.IsNullOrWhiteSpace(ToolTitle) ? $"Tool: {ToolTitle}" : "Direct Message";

            OnPropertyChanged(nameof(DisplayTitle));
            OnPropertyChanged(nameof(DisplayInitials));
            OnPropertyChanged(nameof(DisplayToolSubtitle));
            OnPropertyChanged(nameof(PreviewText));
        }
    }
}

