using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using Scalar.AspNetCore;
using TmsApi;
using TmsApi.Options;
using TmsApi1.Services;
using TmsApi1.Filters; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TmsDatabase"))
           .LogTo(Console.WriteLine, LogLevel.Information)
           .EnableSensitiveDataLogging());

// ---------------------------------------------------------
// 1. SERVICES REGISTRATION & GLOBAL FILTERS
// ---------------------------------------------------------
builder.Services.AddControllers(options =>
{
    options.Filters.Add<AuditLogFilter>(); // ፊልተሩን በአለም-አቀፍ (Global) ደረጃ መመዝገብ
}); 

builder.Services.AddOpenApi(); 

builder.Services.AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("Training", null);

builder.Services.AddAuthorization();

builder.Services.AddScoped<ICourseService, CourseService>(); 
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>(); 
builder.Services.AddSingleton<EnrollmentWorker>();                   

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;   
    options.ValidateOnBuild = true;  
});

builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")   
    .ValidateDataAnnotations()       
    .ValidateOnStart();              

builder.Services.AddProblemDetails(); 

var app = builder.Build();

// ---------------------------------------------------------
// 2. MIDDLEWARE PIPELINE
// ---------------------------------------------------------
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               
    app.MapScalarApiReference();    
    app.UseExceptionHandler();      
}
else
{
    app.UseExceptionHandler();      
}

app.UseStatusCodePages();          
app.UseRouting();
app.UseAuthentication(); 
app.UseAuthorization();  

// ---------------------------------------------------------
// 3. ENDPOINT MAPPING
// ---------------------------------------------------------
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

app.MapControllers(); 

// ---------------------------------------------------------
// 🆕 MODULE 6: NEW DETERMINISTIC DATA SEEDER RUNNER
// ---------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<TmsDbContext>();
    // አዲሱን እና ደህንነቱ የተጠበቀውን ሴደር እዚህ ጋር እንጠራዋለን (ያለ ስኮፕ ሌክ)
    await DataSeeder.SeedAsync(context);
}

app.Run();