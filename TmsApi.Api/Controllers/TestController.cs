using Microsoft.AspNetCore.Mvc;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;
namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/test")]
public class TestController(TmsDbContext context) : ControllerBase
{
    [HttpGet("deferred")]
    public IActionResult TestDeferred()
    {
        Console.WriteLine("\n>>> STEP 1: Building query...");

        var query = context.Students
            .Where(s => s.GPA >= 3.0m);

        Console.WriteLine(">>> STEP 2: Adding order...");

        var ordered = query
            .OrderBy(s => s.Name);

        Console.WriteLine(">>> STEP 3: Executing ToList()...");

        var result = ordered.ToList();

        Console.WriteLine(">>> STEP 4: Finished.\n");

        return Ok(result);
    }

    // Non-translatable helper
    private static bool IsHonorRoll(decimal gpa)
    {
        return gpa >= 3.5m;
    }

    [HttpGet("translation-fail")]
    public IActionResult TestTranslationFail()
    {
        Console.WriteLine("\n>>> STEP 1: Running query...");

        try
        {
            var students = context.Students
                .Where(s => IsHonorRoll(s.GPA))
                .ToList();

            return Ok(students);
        }
        catch (Exception ex)
        {
            Console.WriteLine($">>> ERROR: {ex.Message}");

            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }
}
