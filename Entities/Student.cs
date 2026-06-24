namespace TmsApi.Entities;

public class Student
{
    public int Id { get; set; } // 🔑 የውስጥ መለያ (Surrogate Primary Key)
    public required string RegistrationNumber { get; set; } // 🆔 ለሰው ልጅ የሚታይ መለያ (Natural Key)
    public required string Name { get; set; }
    public decimal GPA { get; set; }
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false; // ለ Soft Delete
public uint Version { get; set; }           // ለ Concurrency Token (RowVersion)

    // ከኢንሮልመንት ጋር ያለው ግንኙነት (Navigation Property)
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}