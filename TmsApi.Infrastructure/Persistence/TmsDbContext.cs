//The main gateway that controls the connection between our C#
//program and the postgreSQL
using Microsoft.EntityFrameworkCore;
using TmsApi.Domain.Entities;

namespace TmsApi.Infrastructure.Persistence;

//TmsDbContext ተብሎ የተሰየመ class ፍጠር፣ TmsDbContext ሲፈጠር options ተቀበል፣ options
 //├── UseNpgsql()
 //├──
 //└── Logging ሊሆን ይችላል ሊላው ደግሞ  DbContext(options)ይሄ ማለት “እኔ TmsDbContext ነኝ፤ options ወደ parent class (DbContext) አስተላልፍ
 //generally this line is tell us, TmsDbContext ከ Program.cs የመጡ settings (options) ተቀብሎ ለ EF Core ዋና DbContext class ስጣቸው
 
public class TmsDbContext(DbContextOptions<TmsDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    //certificate and assessments
    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
}
