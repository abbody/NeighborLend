using System.Collections.ObjectModel;
using NeighborLend.Models;

namespace NeighborLend.Services
{
    public class DataService
    {
        private static DataService? _instance;
        public static DataService Instance => _instance ??= new DataService();

        public FirebaseHelper Firebase { get; } = new FirebaseHelper();

        public UserAccount? CurrentUser { get; set; }
        public ObservableCollection<ToolItem> Tools { get; set; } = new();
        public ObservableCollection<ChatRoom> ChatRooms { get; set; } = new();
        public ObservableCollection<ChatMessage> ChatMessages { get; set; } = new();
        public ObservableCollection<BorrowRecord> BorrowRecords { get; set; } = new();

        public ChatRoom? ActiveChatRoom { get; set; }

        public DataService()
        {
            // Initialized empty; data is synced with Firebase Realtime Database.
        }

        public string CurrentUserId
        {
            get
            {
                if (CurrentUser != null && !string.IsNullOrWhiteSpace(CurrentUser.Id))
                    return CurrentUser.Id;

                string localId = Preferences.Get("local_device_user_id", string.Empty);
                if (string.IsNullOrWhiteSpace(localId))
                {
                    localId = "guest-" + Guid.NewGuid().ToString("N")[..8];
                    Preferences.Set("local_device_user_id", localId);
                }
                return localId;
            }
        }

        public string CurrentUserName =>
            !string.IsNullOrWhiteSpace(CurrentUser?.FullName) ? CurrentUser.FullName : "Member";

        public string CurrentUserInitials
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(CurrentUser?.Initials))
                    return CurrentUser.Initials;

                return NameHelper.GetInitials(CurrentUserName, "ME");
            }
        }

        
        // USER AUTHENTICATION (Firebase Users.json)
        

        public async Task<UserAccount> RegisterUserAsync(string fullName, string email, string password)
        {
            var existing = await Firebase.GetUserByEmailAsync(email);
            if (existing != null)
                throw new InvalidOperationException("An account with this email already exists.");

            var newUser = new UserAccount
            {
                Id = "user-" + Guid.NewGuid().ToString("N")[..8],
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Password = password,
                Initials = NameHelper.GetInitials(fullName.Trim(), "NL"),
                CreatedAt = DateTime.UtcNow.ToString("o")
            };

            await Firebase.AddUserAsync(newUser);
            CurrentUser = newUser;
            return newUser;
        }

        public async Task<UserAccount?> LoginUserAsync(string email, string password)
        {
            var user = await Firebase.LoginUserAsync(email, password);
            if (user != null)
            {
                CurrentUser = user;
            }
            return user;
        }

        
        // TOOLS CRUD (Firebase Tools.json)
        

        public async Task LoadToolsFromFirebaseAsync()
        {
            try
            {
                var remoteTools = await Firebase.GetAllToolsAsync();
                string activeUserId = CurrentUserId;

                Tools.Clear();
                foreach (var tool in remoteTools)
                {
                    bool isMine = false;
                    if (!string.IsNullOrEmpty(tool.OwnerId) && !string.IsNullOrEmpty(activeUserId))
                    {
                        isMine = string.Equals(tool.OwnerId, activeUserId, StringComparison.OrdinalIgnoreCase);
                    }
                    else if (!string.IsNullOrEmpty(tool.OwnerName) && CurrentUser != null && !string.IsNullOrEmpty(CurrentUser.FullName))
                    {
                        isMine = string.Equals(tool.OwnerName, CurrentUser.FullName, StringComparison.OrdinalIgnoreCase);
                    }

                    tool.IsUserOwned = isMine;
                    Tools.Add(tool);
                }
            }
            catch
            {
                // Keep local cached items if offline
            }
        }

        public ToolItem? GetToolById(string id)
        {
            return Tools.FirstOrDefault(t => t.Id == id);
        }

        public async Task AddToolAsync(ToolItem tool)
        {
            if (string.IsNullOrWhiteSpace(tool.Id))
                tool.Id = "tool-" + Guid.NewGuid().ToString("N")[..8];

            tool.OwnerId = CurrentUserId;
            if (string.IsNullOrWhiteSpace(tool.OwnerName))
                tool.OwnerName = CurrentUserName;

            tool.IsUserOwned = true;
            tool.CreatedAt = DateTime.UtcNow.ToString("o");

            Tools.Insert(0, tool);
            await Firebase.AddToolAsync(tool);
        }

        public async Task UpdateToolAsync(ToolItem updated)
        {
            var existing = GetToolById(updated.Id);
            if (existing != null)
            {
                existing.Title = updated.Title;
                existing.Category = updated.Category;
                existing.CategoryKey = updated.CategoryKey;
                existing.Description = updated.Description;
                existing.IsAvailable = updated.IsAvailable;
                existing.BorrowerInfo = updated.BorrowerInfo;
                if (!string.IsNullOrEmpty(updated.ImageUrl))
                    existing.ImageUrl = updated.ImageUrl;

                await Firebase.UpdateToolAsync(existing);
            }
            else
            {
                await Firebase.UpdateToolAsync(updated);
            }
        }

        public async Task DeleteToolAsync(string id)
        {
            var tool = GetToolById(id);
            if (tool != null)
            {
                Tools.Remove(tool);
            }
            await Firebase.DeleteToolAsync(id);
        }

        public async Task BorrowToolAsync(ToolItem tool)
        {
            if (tool.IsUserOwned)
            {
                throw new InvalidOperationException("You cannot borrow your own tool.");
            }

            string borrowerName = CurrentUserName;
            tool.IsAvailable = false;
            tool.BorrowerInfo = $"Borrowed by {borrowerName}";

            await UpdateToolAsync(tool);

            var record = new BorrowRecord
            {
                Id = "borrow-" + Guid.NewGuid().ToString("N")[..8],
                ToolId = tool.Id,
                ToolTitle = tool.Title,
                OwnerName = tool.OwnerName,
                BorrowerId = CurrentUser?.Id ?? string.Empty,
                BorrowerName = borrowerName,
                Status = "Borrowed",
                BorrowedDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            BorrowRecords.Insert(0, record);
            await Firebase.AddBorrowRecordAsync(record);
        }

        
        // CHAT ROOMS & MESSAGES
        
        public async Task LoadChatRoomsFromFirebaseAsync()
        {
            try
            {
                var remoteRooms = await Firebase.GetAllChatRoomsAsync();
                string myId = CurrentUserId;
                string myName = CurrentUserName;

                ChatRooms.Clear();
                foreach (var room in remoteRooms)
                {
                    bool isMine = (!string.IsNullOrEmpty(myId) && (room.Participant1Id == myId || room.Participant2Id == myId)) ||
                                  (!string.IsNullOrEmpty(myName) && (string.Equals(room.Participant1Name, myName, StringComparison.OrdinalIgnoreCase) ||
                                                                    string.Equals(room.Participant2Name, myName, StringComparison.OrdinalIgnoreCase)));

                    if (isMine)
                    {
                        room.ConfigureDisplayForUser(myId, myName);
                        ChatRooms.Add(room);
                    }
                }
            }
            catch
            {
                // Keep local cache if offline
            }
        }

        public async Task<ChatRoom> GetOrCreateChatRoomAsync(ToolItem tool)
        {
            string myId = CurrentUserId;
            string myName = CurrentUserName;
            string ownerId = !string.IsNullOrEmpty(tool.OwnerId) ? tool.OwnerId : "owner-" + (tool.OwnerName ?? "Neighbor");
            string ownerName = !string.IsNullOrEmpty(tool.OwnerName) ? tool.OwnerName : "Tool Owner";

            // Check existing room in memory
            var existing = ChatRooms.FirstOrDefault(r =>
                r.ToolId == tool.Id &&
                ((r.Participant1Id == myId && r.Participant2Id == ownerId) ||
                 (r.Participant1Id == ownerId && r.Participant2Id == myId)));

            if (existing != null)
            {
                existing.ConfigureDisplayForUser(myId, myName);
                ActiveChatRoom = existing;
                return existing;
            }

            // Also check remote rooms if needed
            var remoteRooms = await Firebase.GetAllChatRoomsAsync();
            var remoteMatch = remoteRooms.FirstOrDefault(r =>
                r.ToolId == tool.Id &&
                ((r.Participant1Id == myId && r.Participant2Id == ownerId) ||
                 (r.Participant1Id == ownerId && r.Participant2Id == myId)));

            if (remoteMatch != null)
            {
                remoteMatch.ConfigureDisplayForUser(myId, myName);
                ActiveChatRoom = remoteMatch;
                if (!ChatRooms.Any(r => r.Id == remoteMatch.Id))
                    ChatRooms.Insert(0, remoteMatch);
                return remoteMatch;
            }

            // Create new 1-on-1 chatroom for this user & tool owner
            var newRoom = new ChatRoom
            {
                Id = $"room_{tool.Id}_{Guid.NewGuid():N}"[..Math.Min(24, 6 + 32)],
                ToolId = tool.Id,
                ToolTitle = tool.Title,
                Participant1Id = myId,
                Participant1Name = myName,
                Participant2Id = ownerId,
                Participant2Name = ownerName,
                LastMessage = $"Chat started for {tool.Title}",
                LastMessageTime = DateTime.Now.ToString("h:mm tt"),
                LastTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                CreatedAt = DateTime.UtcNow.ToString("o")
            };

            newRoom.ConfigureDisplayForUser(myId, myName);
            await Firebase.SaveChatRoomAsync(newRoom);

            ChatRooms.Insert(0, newRoom);
            ActiveChatRoom = newRoom;
            return newRoom;
        }

        public async Task LoadMessagesForActiveRoomAsync()
        {
            if (ActiveChatRoom == null) return;

            try
            {
                var messages = await Firebase.GetMessagesForRoomAsync(ActiveChatRoom.Id);
                string myId = CurrentUserId;

                ChatMessages.Clear();
                foreach (var msg in messages)
                {
                    msg.IsFromMe = !string.IsNullOrEmpty(myId) && msg.SenderId == myId;
                    ChatMessages.Add(msg);
                }
            }
            catch
            {
                // Keep local cache if offline
            }
        }

        public async Task SendMessageToActiveRoomAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || ActiveChatRoom == null) return;

            var msg = new ChatMessage
            {
                Id = "msg-" + Guid.NewGuid().ToString("N")[..8],
                RoomId = ActiveChatRoom.Id,
                SenderId = CurrentUserId,
                Sender = CurrentUserName,
                Initials = CurrentUserInitials,
                Text = text.Trim(),
                Time = DateTime.Now.ToString("h:mm tt"),
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                IsFromMe = true
            };

            ChatMessages.Add(msg);
            await Firebase.AddMessageToRoomAsync(ActiveChatRoom.Id, msg);

            // Update room's last message
            ActiveChatRoom.LastMessage = msg.Text;
            ActiveChatRoom.LastMessageTime = msg.Time;
            ActiveChatRoom.LastTimestamp = msg.Timestamp;
            await Firebase.SaveChatRoomAsync(ActiveChatRoom);
        }
    }
}
