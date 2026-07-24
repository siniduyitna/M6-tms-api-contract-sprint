using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging; // ለ ILoggerFactory ማስተካከያ
using Microsoft.Extensions.Options;

namespace TmsApi.Infrastructure.Services;

public class TrainingAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    // በ .NET 10.0 ውስጥ የቆየውን ILoggerFactory በመተው በቀጥታ ILogger መጠቀም ይመረጣል 
    // ወይም ቤዝ ኮንስትራክተሩ የሚፈልገውን ፓራሜትር በትክክል ማለፍ አለበት።
    public TrainingAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // X-Training-User የሚል ሄደር ካላገኘ ጥያቄውን ውድቅ ያደርጋል (401)
        if (!Request.Headers.ContainsKey("X-Training-User"))
        {
            return Task.FromResult(AuthenticateResult.Fail("Missing training user header."));
        }

        var headerValue = Request.Headers["X-Training-User"].ToString();
        var claims = new[] { new Claim(ClaimTypes.Name, headerValue) };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}