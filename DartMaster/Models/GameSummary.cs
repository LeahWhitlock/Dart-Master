namespace DartMaster.Models
{
    public class GameSummary
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string Players { get; set; }
        public string? ImageUrl { get; set; }
        public required decimal Price { get; set; }  
        public required DateTime ReleaseDate { get; set; }
    }
}