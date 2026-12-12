
using GymManagementAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddDbContext<GymContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Authentication
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "GymManagement.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // Return HTTP status codes instead of redirecting API requests.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = 401;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = 403;
            return Task.CompletedTask;
        };
    });

// Staff authorization policy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("StaffOnly", policy =>
        policy.RequireRole("Staff"));
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Staff login endpoint
app.MapPost("/auth/login", async (
    LoginRequest request,
    HttpContext context,
    IConfiguration configuration) =>
{
    var adminUsername = configuration["Admin:Username"];
    var adminPassword = configuration["Admin:Password"];

    if (string.IsNullOrWhiteSpace(adminUsername) ||
        string.IsNullOrWhiteSpace(adminPassword))
    {
        return Results.StatusCode(500);
    }

    var suppliedPassword = Encoding.UTF8.GetBytes(request.Password ?? "");
    var configuredPassword = Encoding.UTF8.GetBytes(adminPassword);

    var passwordMatches =
        suppliedPassword.Length == configuredPassword.Length &&
        CryptographicOperations.FixedTimeEquals(
            suppliedPassword, configuredPassword);

    var usernameMatches = string.Equals(
        request.Username,
        adminUsername,
        StringComparison.OrdinalIgnoreCase);

    if (!usernameMatches || !passwordMatches)
    {
        return Results.Unauthorized();
    }

    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, adminUsername),
        new Claim(ClaimTypes.Role, "Staff")
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    await context.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal);

    return Results.Ok(new { message = "Staff login successful." });
});

app.MapControllers();

app.Run();

public record LoginRequest(string Username, string Password);
