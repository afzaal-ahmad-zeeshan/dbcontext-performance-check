namespace EfCoreDbsPerformance.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Navigation
        public List<int> People { get; set; } = new List<int>();
    }
}
