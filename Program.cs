using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using NeooreWebsite.Models;
using NeooreWebsite.Services;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// SERVICES
// ============================================================
builder.Services.AddControllersWithViews();

// Rate limiting — protects the contact form from spam floods
builder.Services.AddRateLimiter(options =>
{
    // Global fallback — very generous, mainly a safety net
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
    });

    // Strict policy for contact form submissions
    options.AddFixedWindowLimiter("contact-form", opt =>
    {
        opt.PermitLimit = 5;                       // max 5 submissions
        opt.Window = TimeSpan.FromMinutes(10);     // per 10 minutes
        opt.QueueLimit = 0;
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// Bind EmailSettings from configuration
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// Register the email service for dependency injection
builder.Services.AddScoped<IEmailService, EmailService>();

// ============================================================
// BUILD
// ============================================================
var app = builder.Build();

// ============================================================
// MIDDLEWARE PIPELINE
// ============================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/StatusCode/500");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

// Handle 404s and 429s with the custom page (works in all environments)
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthorization();

// Security headers middleware
app.Use(async (context, next) =>
{
    // Prevent the site from being embedded in iframes on other domains (clickjacking)
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";

    // Prevent browsers from MIME-sniffing away from declared Content-Type
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";

    // Control how much referrer information is sent with requests
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

    // Restrict browser features (camera, mic, geolocation) unless needed
    context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";

    // Basic XSS protection for older browsers
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";

    await next();
});

// ============================================================
// ROUTES
// ============================================================

// Clean, descriptive URLs (per spec Section 9)
app.MapControllerRoute(
    name: "about",
    pattern: "about",
    defaults: new { controller = "Home", action = "About" });

app.MapControllerRoute(
    name: "training",
    pattern: "training",
    defaults: new { controller = "Home", action = "Training" });

app.MapControllerRoute(
    name: "specialisation",
    pattern: "specialisation",
    defaults: new { controller = "Home", action = "Specialisation" });

app.MapControllerRoute(
    name: "privacy",
    pattern: "privacy",
    defaults: new { controller = "Home", action = "Privacy" });

app.MapControllerRoute(
    name: "contact",
    pattern: "contact",
    defaults: new { controller = "Contact", action = "Index" });

app.MapControllerRoute(
    name: "contact-submit",
    pattern: "contact/submit",
    defaults: new { controller = "Contact", action = "Submit" });

// Default fallback
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ============================================================
// RUN
// ============================================================
app.Run();