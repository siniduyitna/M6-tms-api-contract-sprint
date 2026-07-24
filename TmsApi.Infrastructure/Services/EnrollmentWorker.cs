using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using TmsApi.Application.Interfaces; // ወደ TmsApi ቀይረነዋል

namespace TmsApi.Infrastructure.Services;

public class EnrollmentWorker
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EnrollmentWorker> _logger;

    public EnrollmentWorker(IServiceScopeFactory scopeFactory, ILogger<EnrollmentWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public void ProcessBatch()
    {
        _logger.LogInformation("Enrollment background batch processing started at {Time}", DateTime.UtcNow);

        using var scope = _scopeFactory.CreateScope();
        
        // 💡 ሰርቪሱን በተሳካ ሁኔታ ከ Scope ውስጥ መውጣት መቻሉን (Captive Dependency አለመኖሩን) ለማረጋገጥ፡
        var enrollmentService = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();

        try
        {
            // Module 6 ላይ የ REST API ኮንትራቱን ስለቀየርን፣ እዚህ ጋር የጀርባ ስራው በሰላም መጀመሩን ብቻ እንመዘግባለን።
            _logger.LogInformation("Successfully connected to IEnrollmentService inside the background batch scope.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing enrollment batch.");
        }
    }
}