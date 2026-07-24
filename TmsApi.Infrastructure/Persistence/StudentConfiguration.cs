using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Domain.Entities;

namespace TmsApi.Infrastructure.Persistence;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> b)
    {
        b.HasKey(s => s.Id);
        b.Property(s => s.Name).IsRequired().HasMaxLength(100);
        // ለ Concurrency Token ማዋቀሪያ
        b.Property(s => s.Version).IsRowVersion();

// ለ Soft Delete ዓለም አቀፍ ማጣሪያ
        b.HasQueryFilter(s => !s.IsDeleted);
    }
}