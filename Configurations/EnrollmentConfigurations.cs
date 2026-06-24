using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities;
public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> b)
    {
        b.HasKey(e => e.Id);

        // ከተማሪ ጋር ያለው ግንኙነት
        b.HasOne(e => e.Student)
         .WithMany(s => s.Enrollments)
         .HasForeignKey(e => e.StudentId);
    }
}