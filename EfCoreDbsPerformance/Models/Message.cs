namespace EfCoreDbsPerformance.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Navigation
        public int PersonId { get; set; }
    }
}
