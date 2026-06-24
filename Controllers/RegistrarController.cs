using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;     // 👈 ያንቺ TmsDbContext ያለበትን ትክክለኛ ፎልደር/namespace ተኪበት
using TmsApi.Entities; // 👈 ያንቺ Student እና Enrollment ያሉበትን namespace ተኪበት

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

        // 📄 1. የተማሪዎች ዝርዝር በገጽ ክፍፍል (Pagination - Exercise 3)
        // URL: GET /api/registrar/students-page?pageNumber=1&pageSize=20
        [HttpGet("students-page")]
        public async Task<IActionResult> GetStudentsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            // ⚠️ ወርቃማው ሕግ፡ ከ Skip/Take በፊት ሁልጊዜ OrderBy መቅደም አለበት!
            var students = await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.Name) 
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new { s.Id, s.Name })
                .ToListAsync();

            return Ok(students);
        }

        // 📊 2. ከፍተኛ 5 ኮርሶች በምዝገባ ብዛት (Top 5 Courses - Exercise 3)
        // URL: GET /api/registrar/top-courses
        [HttpGet("top-courses")]
        public async Task<IActionResult> GetTopCourses()
        {
            // SQL እዚያው ዳታቤዝ ላይ GROUP BY እና COUNT እንዲሠራ ያደርጋል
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
    }
}