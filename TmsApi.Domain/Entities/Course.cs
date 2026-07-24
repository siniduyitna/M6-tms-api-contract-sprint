namespace TmsApi.Domain.Entities;

public class Course
{
    public int Id { get; set; } // Surrogate Primary Key
    
    public required string Code { get; set; } // 🆔 Natural Key (e.g., CS-101)
    
    public required string Title { get; set; }
    
    //  ከ Capacity ወደ MaxCapacity ተቀይሯል!
    public int MaxCapacity { get; set; }

    // በዘመናዊው C# [] አጻጻፍ ተተክቷል
    public ICollection<Enrollment> Enrollments { get; set; } = [];
}