namespace TmsApi.Domain.Entities;

public class Assessment
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public decimal MaxScore { get; set; }
    public decimal Weight { get; set; } // ለምሳሌ፡ 0.30m ለ 30%

    // Foreign key + navigation to the owning course
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}