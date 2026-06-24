namespace TmsApi.Entities;

public class Course
{
    public int Id { get; set; } // 🔑 Surrogate Primary Key
    public required string Code { get; set; } // 🆔 Natural Key (e.g., CS-101)
    public required string Title { get; set; }
    public int Capacity { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}