using System;

namespace TmsApi.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; } // Foreign Key pointing to Student
    public int CourseId { get; set; }  // Foreign Key pointing to Course
    public decimal? Grade { get; set; } // Nullable (ገና ፈተና ካልተፈተነ)
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    //exercise 6 from mudele 5
    public bool IsArchived { get; set; } = false;//for bulk Archive

    // public bool IsArchived { get; set; } = false;
    // ወደ ዋናው ክላስ መመለሻዎች (Navigation Properties)
    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}