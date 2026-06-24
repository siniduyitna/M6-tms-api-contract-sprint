using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using Scalar.AspNetCore;
using TmsApi;
using TmsApi.Options;

var builder = WebApplication.CreateBuilder(args);
//module 5
builder.Services.AddDbContext<TmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TmsDatabase"))
           .LogTo(Console.WriteLine, LogLevel.Information) // SQL ኮንሶል ላይ እንዲታይ
           .EnableSensitiveDataLogging());
// ---------------------------------------------------------
// 1. SERVICES REGISTRATION (የአገልግሎቶች ምዝገባ ክፍል)
// ---------------------------------------------------------
builder.Services.AddControllers(); 
builder.Services.AddOpenApi(); // 👈

builder.Services.AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("Training", null);

builder.Services.AddAuthorization();

// 💣 [ስላይድ 4 & 5] IEnrollmentService Scoped ሲሆን EnrollmentWorker Singleton ነው
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>(); 
builder.Services.AddSingleton<EnrollmentWorker>();                   

// 🛡️ [ስላይድ 1] የዕድሜ መቆላለፍ መከላከያ (The Captive Dependency Detector)
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;   // 👈 Singleton ውስጥ Scoped እንዳይገባ በጅማሮ ይይዛል
    options.ValidateOnBuild = true;  // 👈 አፑ Build ሲደረግ ወዲያውኑ ይፈትሻል
});

builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")   
    .ValidateDataAnnotations()       
    .ValidateOnStart();              

// 🚨 [Exercise 6] የ ProblemDetails አገልግሎት ምዝገባ
builder.Services.AddProblemDetails(); 

var app = builder.Build();

// ---------------------------------------------------------
// 2. MIDDLEWARE PIPELINE (የጥያቄ ፍሰት መስመር)
// ---------------------------------------------------------
app.UseMiddleware<RequestLoggingMiddleware>();

// 🎯 [Exercise 7] የአካባቢ መቀያየሪያ ሕግ (Dev vs Prod Toggle)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // 👈 በዴቨሎፕመንት ብቻ የኢንተርፌስ ሰነዱን ክፈት
    app.MapScalarApiReference();    // 👈 በዴቨሎፕመንት ብቻ የ Scalar UI ክፈት
    app.UseExceptionHandler();      // 👈 በዴቨሎፕመንትም ProblemDetails ተጠቀም
}
else
{
    app.UseExceptionHandler();      // 👈 በፕሮዳክሽን ስታክ ትሬስን ደብቅ
}

app.UseStatusCodePages();          // 👈 ባዶ 404 ስታተሶችን ወደ JSON ይቀይራል
app.UseRouting();
app.UseAuthentication(); 
app.UseAuthorization();  

// ---------------------------------------------------------
// 3. ENDPOINT MAPPING (የኤፒአይ አድራሻዎች)
// ---------------------------------------------------------

//  (ProblemDetails ፍተሻ)
app.MapGet("/api/error", () =>
{
    throw new TmsDataException("Simulated database failure for ProblemDetails testing");
});

app.MapGet("/api/enrollments/worker-smoke", (EnrollmentWorker worker) =>
{
    worker.ProcessBatch();
    return Results.Ok("processed");
});

app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101", 
    studentId = "S-001",
    letterGrade = "A"
})).RequireAuthorization(); 

app.MapControllers(); // 👈 ኮንትሮለሮቹን ማገናኛ
// ---------------------------------------------------------
// 🆕 MODULE 5: AUTO-SEEDER BLOCK (የሙከራ ዳታ ማፍሰሻ)
// ---------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TmsDbContext>();
    
    // ማናቸውም ያልተተገበሩ ማይግሬሽኖች ካሉ በራስ-ሰር ይተገብራል
    context.Database.Migrate(); 

    // ዳታቤዙ ባዶ መሆኑን ያረጋግጣል (ዳታ ካለ ድጋሚ እንዳይጨምር)
    if (!context.Students.Any())
    {
        // 1. ተማሪዎችን ማዘጋጀት
        var students = new List<TmsApi.Entities.Student>
        {
            new() { RegistrationNumber = "TMS-2026-0001", Name = "Alice Smith", GPA = 3.8m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0002", Name = "Bob Jones", GPA = 2.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0003", Name = "Charlie Brown", GPA = 3.4m, IsActive = false },
            new() { RegistrationNumber = "TMS-2026-0004", Name = "Diana Prince", GPA = 3.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0005", Name = "Evan Wright", GPA = 2.5m, IsActive = true }
        };
        context.Students.AddRange(students);

        // 2. ኮርሶችን ማዘጋጀት
        var courses = new List<TmsApi.Entities.Course>
        {
            new() { Code = "CS-101", Title = "Introduction to Computer Science", Capacity = 30 },
            new() { Code = "CS-201", Title = "Data Structures and Algorithms", Capacity = 25 },
            new() { Code = "MAT-101", Title = "Calculus I", Capacity = 40 }
        };
        context.Courses.AddRange(courses);
        
        // መጀመሪያ የ StudentId እና CourseId እንዲመነጩ ሴቭ እናደርጋለን
        context.SaveChanges();

        // 3. የምዝገባ መረጃዎችን (Enrollments) ማዘጋጀት
        var enrollments = new List<TmsApi.Entities.Enrollment>
        {
            new() { StudentId = students[0].Id, CourseId = courses[0].Id, Grade = 4.0m },
            new() { StudentId = students[0].Id, CourseId = courses[1].Id, Grade = 3.6m },
            new() { StudentId = students[1].Id, CourseId = courses[0].Id, Grade = 2.8m },
            new() { StudentId = students[3].Id, CourseId = courses[1].Id, Grade = 3.9m }
        };
        context.Enrollments.AddRange(enrollments);
        
        // የመጨረሻ ሴቭ
        context.SaveChanges();
      
        Console.WriteLine(">>> ዳታቤዙ በሙከራ መረጃ ተሞልቷል <<<");
      app.MapControllers();
    }
}

// ---------------------------------------------------------

app.Run();