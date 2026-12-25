namespace NeighborLend.Models
{
    /// <summary>Anything stored in Firebase under a key that is also kept in its own Id property.</summary>
    public interface IHasId
    {
        string Id { get; set; }
    }
}
