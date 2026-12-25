using NeighborLend.Models;
using NeighborLend.Services;

namespace NeighborLend.Views
{
    public partial class ChatPage : ContentPage
    {
        public ChatPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (DataService.Instance.ActiveChatRoom != null)
            {
                await ShowActiveRoomAsync(DataService.Instance.ActiveChatRoom);
            }
            else
            {
                await ShowRoomsListAsync();
            }
        }

        private async Task ShowRoomsListAsync()
        {
            ChatRoomsView.IsVisible = true;
            ActiveRoomView.IsVisible = false;

            await DataService.Instance.LoadChatRoomsFromFirebaseAsync();
            UpdateRoomsListUI();
        }

        private void UpdateRoomsListUI()
        {
            var rooms = DataService.Instance.ChatRooms.ToList();
            BindableLayout.SetItemsSource(RoomsContainer, rooms);

            RoomsCountLabel.Text = $"{rooms.Count} Chat{(rooms.Count == 1 ? "" : "s")}";
            RoomsEmptyState.IsVisible = rooms.Count == 0;
            RoomsScrollView.IsVisible = rooms.Count > 0;
        }

        private async Task ShowActiveRoomAsync(ChatRoom room)
        {
            ChatRoomsView.IsVisible = false;
            ActiveRoomView.IsVisible = true;

            ActiveRoomInitialsLabel.Text = room.DisplayInitials;
            ActiveRoomTitleLabel.Text = room.DisplayTitle;
            ActiveRoomToolLabel.Text = room.DisplayToolSubtitle;
            ChatInputEntry.Placeholder = $"Message {room.DisplayTitle}...";

            await DataService.Instance.LoadMessagesForActiveRoomAsync();
            UpdateActiveChatUI();
            ScrollToBottom();
        }

        private void UpdateActiveChatUI()
        {
            bool hasMessages = DataService.Instance.ChatMessages.Count > 0;
            BindableLayout.SetItemsSource(MessagesContainer, DataService.Instance.ChatMessages);
            EmptyRoomMessagesState.IsVisible = !hasMessages;
            DayDividerBorder.IsVisible = hasMessages;
            MessagesContainer.IsVisible = hasMessages;
        }

        private async void OnRoomCardTapped(object? sender, TappedEventArgs e)
        {
            ChatRoom? room = e.Parameter as ChatRoom;
            if (room == null && sender is Element el)
            {
                room = el.BindingContext as ChatRoom;
            }

            if (room != null)
            {
                DataService.Instance.ActiveChatRoom = room;
                await ShowActiveRoomAsync(room);
            }
        }

        private async void OnBackToRoomsClicked(object? sender, EventArgs e)
        {
            DataService.Instance.ActiveChatRoom = null;
            await ShowRoomsListAsync();
        }

        private async void OnSendClicked(object? sender, EventArgs e)
        {
            string text = ChatInputEntry.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(text)) return;

            ChatInputEntry.Text = string.Empty;

            try
            {
                await DataService.Instance.SendMessageToActiveRoomAsync(text);
                UpdateActiveChatUI();
                ScrollToBottom();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Firebase Error", ex.Message, "OK");
            }
        }

        private async void ScrollToBottom()
        {
            await Task.Delay(100);
            await ChatScrollView.ScrollToAsync(0, MessagesContainer.Height, true);
        }

        private async void OnAttachmentClicked(object? sender, EventArgs e)
        {
            await DisplayAlertAsync("Attachments", "Share workspace photos or pickup verification.", "OK");
        }
    }
}
