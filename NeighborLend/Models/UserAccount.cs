namespace NeighborLend.Models
{
    public class UserAccount : IHasId
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..10];
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");
    }
}

