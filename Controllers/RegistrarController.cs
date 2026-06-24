using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;     
using TmsApi.Entities; 

namespace TMSAPI1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrarController : ControllerBase
    {
        private readonly TmsDbContext _context;

        public RegistrarController(TmsDbContext context)
        {
            _context = context;
        }

        // 📄 1. የተማሪዎች ዝርዝር በገጽ ክፍፍል (Pagination - Session 2)
        [HttpGet("students-page")]
        public async Task<IActionResult> GetStudentsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var students = await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.Name) 
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new { s.Id, s.Name })
                .ToListAsync();

            return Ok(students);
        }

        // 📊 2. ከፍተኛ 5 ኮርሶች በምዝገባ ብዛት (Top 5 Courses - Session 2)
        [HttpGet("top-courses")]
        public async Task<IActionResult> GetTopCourses()
        {
            var topCourses = await _context.Enrollments
                .GroupBy(e => e.CourseId)
                .Select(g => new {
                    CourseId = g.Key,
                    StudentCount = g.Count()
                })
                .OrderByDescending(c => c.StudentCount)
                .Take(5)
                .ToListAsync();

            return Ok(topCourses);
        }

        // ==========================================
        // 🔥 ከዚህ በታች ያሉት የ SESSION 3 አዳዲስ ሥራዎች ናቸው!
        // ==========================================

        // ❌ Exercise 7 - Part A: ሆን ተብሎ የተሰራ የ N+1 ችግር (ለመታዘብ)
        [HttpGet("n-plus-one-trap")]
        public async Task<IActionResult> GetStudentsTrap(CancellationToken ct)
        {
            var students = await _context.Students.AsNoTracking().ToListAsync(ct);
            
            foreach (var s in students)
            {
                // ⚠️ በእያንዳንዱ ሉፕ ውስጥ ዳታቤዝ በተደጋጋሚ ስለሚጠራ 1 + N SQL ያመነጫል!
                var count = await _context.Enrollments
                    .AsNoTracking()
                    .CountAsync(e => e.StudentId == s.Id, ct);
                    
                Console.WriteLine($"{s.Name}: {count} enrollments");
            }
            return Ok(new { message = "N+1 queries executed in console log!" });
        }

        // ✅ Exercise 7 - Part B: የ N+1 መፍትሔ (Shaped Query - በአንድ ዙር ብቻ)
        [HttpGet("n-plus-one-fixed")]
        public async Task<IActionResult> GetStudentsFixed(CancellationToken ct)
        {
            var report = await _context.Students
                .AsNoTracking()
                .Select(s => new
                {
                    s.Name,
                    EnrollmentCount = s.Enrollments.Count // EF Core ወደ SQL Subquery ይቀይረዋል
                })
                .ToListAsync(ct);

            return Ok(report);
        }

        // 🗜️ Exercise 9: በጅምላ ማህደር ውስጥ ማስገባት (Bulk Archive)
        [HttpPost("bulk-archive")]
        public async Task<IActionResult> BulkArchive(CancellationToken ct)
        {
            // በአንድ ነጠላ SQL UPDATE ትዕዛዝ ብቻ ሁሉንም ምዝገባዎች ያርካይቭ ያደርጋል
            int rowsAffected = await _context.Enrollments
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.IsArchived, true), ct);

            return Ok(new { Message = $"{rowsAffected} enrollments archived in bulk!" });
        }

        // 🗑️ Exercise 9: Soft Deleteን ጥሶ ሁሉንም ማውጫ (Admin Restore Scenario)
        [HttpGet("admin-all-students")]
        public async Task<IActionResult> GetAllStudentsIncludingDeleted()
        {
            // 'IgnoreQueryFilters' የ IsDeleted ማጣሪያውን ንቆ የጠፉትንም ጭምር ያሳያል
            var allStudents = await _context.Students
                .IgnoreQueryFilters()
                .ToListAsync();

            return Ok(allStudents);
        }
    }
}