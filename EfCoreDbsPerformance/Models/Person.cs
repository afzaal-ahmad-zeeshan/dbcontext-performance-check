namespace EfCoreDbsPerformance.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation
        public int DepartmentId { get; set; }
        public List<int> Messages { get; set; } = new List<int>();
    }
}
