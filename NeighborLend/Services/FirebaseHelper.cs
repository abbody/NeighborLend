using System.Net.Http.Json;
using NeighborLend.Models;

namespace NeighborLend.Services
{
    public class FirebaseHelper
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public static string BaseUrl { get; set; } =
            "https://bmicalculator-905e3-default-rtdb.asia-southeast1.firebasedatabase.app/NeighborLend/";

        // ==========================================
        // Shared REST helpers
        // ==========================================

        private async Task PutAsync<T>(string path, T value, string errorMessage)
        {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}{path}.json", value);

            if (!response.IsSuccessStatusCode)
                throw new Exception(errorMessage);
        }

        /// <summary>Reads a table stored as { key: item }, filling in any item whose Id is blank from its key.</summary>
        private async Task<List<T>> GetAllAsync<T>(string path) where T : IHasId
        {
            var result = await _httpClient.GetFromJsonAsync<Dictionary<string, T>>($"{BaseUrl}{path}.json");

            if (result == null)
                return new List<T>();

            foreach (var kvp in result)
            {
                if (string.IsNullOrWhiteSpace(kvp.Value.Id))
                    kvp.Value.Id = kvp.Key;
            }

            return result.Values.ToList();
        }

        // ==========================================
        // 1. USERS TABLE (Users.json)
        // ==========================================

        public Task AddUserAsync(UserAccount user) =>
            PutAsync($"Users/{user.Id}", user, "Failed to save user account to Firebase.");

        public Task<List<UserAccount>> GetAllUsersAsync() => GetAllAsync<UserAccount>("Users");

        public async Task<UserAccount?> LoginUserAsync(string email, string password)
        {
            var users = await GetAllUsersAsync();
            return users.FirstOrDefault(u =>
                string.Equals(u.Email, email.Trim(), StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
        }

        public async Task<UserAccount?> GetUserByEmailAsync(string email)
        {
            var users = await GetAllUsersAsync();
            return users.FirstOrDefault(u =>
                string.Equals(u.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // ==========================================
        // 2. TOOLS TABLE (Tools.json)
        // ==========================================

        public Task AddToolAsync(ToolItem tool) =>
            PutAsync($"Tools/{tool.Id}", tool, "Failed to add tool to Firebase.");

        public async Task<List<ToolItem>> GetAllToolsAsync()
        {
            var tools = await GetAllAsync<ToolItem>("Tools");
            return tools.OrderByDescending(t => t.CreatedAt).ToList();
        }

        public async Task UpdateToolAsync(ToolItem tool)
        {
            if (string.IsNullOrWhiteSpace(tool.Id))
                throw new ArgumentException("Tool ID is required to update.");

            await PutAsync($"Tools/{tool.Id}", tool, "Failed to update tool in Firebase.");
        }

        public async Task DeleteToolAsync(string toolId)
        {
            if (string.IsNullOrWhiteSpace(toolId))
                return;

            var response = await _httpClient.DeleteAsync($"{BaseUrl}Tools/{toolId}.json");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to delete tool from Firebase.");
        }

        // ==========================================
        // 3. CHAT ROOMS & MESSAGES
        // ==========================================

        public Task SaveChatRoomAsync(ChatRoom room) =>
            PutAsync($"ChatRooms/{room.Id}", room, "Failed to save chat room to Firebase.");

        public async Task<List<ChatRoom>> GetAllChatRoomsAsync()
        {
            var rooms = await GetAllAsync<ChatRoom>("ChatRooms");
            return rooms.OrderByDescending(r => r.LastTimestamp).ToList();
        }

        public Task AddMessageToRoomAsync(string roomId, ChatMessage message)
        {
            message.RoomId = roomId;
            return PutAsync($"ChatMessages/{roomId}/{message.Id}", message, "Failed to send message to room.");
        }

        public async Task<List<ChatMessage>> GetMessagesForRoomAsync(string roomId)
        {
            if (string.IsNullOrWhiteSpace(roomId))
                return new List<ChatMessage>();

            var messages = await GetAllAsync<ChatMessage>($"ChatMessages/{roomId}");
            foreach (var message in messages)
                message.RoomId = roomId;

            return messages.OrderBy(m => m.Timestamp).ToList();
        }

        // ==========================================
        // 4. BORROW RECORDS TABLE (BorrowRecords.json)
        // ==========================================

        public Task AddBorrowRecordAsync(BorrowRecord record) =>
            PutAsync($"BorrowRecords/{record.Id}", record, "Failed to save borrow record to Firebase.");
    }
}
