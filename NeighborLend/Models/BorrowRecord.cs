namespace NeighborLend.Models
{
    public class BorrowRecord : IHasId
    {
        public string Id { get; set; } = "borrow-" + Guid.NewGuid().ToString("N")[..8];
        public string ToolId { get; set; } = string.Empty;
        public string ToolTitle { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string BorrowerId { get; set; } = string.Empty;
        public string BorrowerName { get; set; } = string.Empty;
        public string Status { get; set; } = "Borrowed";
        public string BorrowedDate { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    }
}

