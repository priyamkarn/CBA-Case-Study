using System.Text;
using CaseStudy.Api.Data;
using CaseStudy.Api.Models;
using CaseStudy.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT Secret not configured");

builder.Services.AddSingleton<JwtService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                var logger = ctx.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();
                logger.LogWarning("JWT authentication failed: {Error}", ctx.Exception.Message);
                return Task.CompletedTask;
            },
            OnTokenValidated = ctx =>
            {
                var logger = ctx.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();
                logger.LogInformation("User '{User}' authenticated via JWT",
                    ctx.Principal?.Identity?.Name);
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

var externalBaseUrl = builder.Configuration["ExternalApi:BaseUrl"]
    ?? "https://jsonplaceholder.typicode.com";
var timeoutSeconds = int.TryParse(builder.Configuration["ExternalApi:TimeoutSeconds"], out var t) ? t : 5;

builder.Services.AddHttpClient("ExternalApi", client =>
{
    client.BaseAddress = new Uri(externalBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
});

builder.Services.AddScoped<ExternalApiService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Case Study API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var connStr = config.GetConnectionString("DefaultConnection")!;

    var rootConnStr = System.Text.RegularExpressions.Regex.Replace(
        connStr, @"Database=[^;]+;?", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    using (var rootConn = new MySqlConnector.MySqlConnection(rootConnStr))
    {
        rootConn.Open();
        using var cmd = rootConn.CreateCommand();
        cmd.CommandText = "CREATE DATABASE IF NOT EXISTS `user_db` CHARACTER SET utf8mb4;";
        cmd.ExecuteNonQuery();
    }

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS `users` (
            `Id`       INT          NOT NULL AUTO_INCREMENT,
            `Username` LONGTEXT     NOT NULL,
            `Password` LONGTEXT     NOT NULL,
            `Email`    LONGTEXT     NULL,
            `Role`     LONGTEXT     NOT NULL,
            PRIMARY KEY (`Id`)
        ) CHARACTER SET=utf8mb4;
    ");

    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS `assignments` (
            `Id`        BIGINT   NOT NULL AUTO_INCREMENT,
            `Title`     LONGTEXT NOT NULL,
            `Questions` JSON     NOT NULL,
            PRIMARY KEY (`Id`)
        ) CHARACTER SET=utf8mb4;
    ");

    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS `solutions` (
            `Id`           BIGINT NOT NULL AUTO_INCREMENT,
            `AssignmentId` BIGINT NOT NULL,
            `StudentId`    INT    NOT NULL,
            `Answers`      JSON   NOT NULL,
            `Marks`        INT    NULL,
            PRIMARY KEY (`Id`),
            CONSTRAINT `FK_solutions_assignments` FOREIGN KEY (`AssignmentId`) REFERENCES `assignments` (`Id`) ON DELETE CASCADE,
            CONSTRAINT `FK_solutions_users`       FOREIGN KEY (`StudentId`)    REFERENCES `users` (`Id`)       ON DELETE CASCADE
        ) CHARACTER SET=utf8mb4;
    ");

    if (!db.Users.Any(u => u.Username == "admin"))
    {
        db.Users.Add(new User
        {
            Username = "admin",
            Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = Role.ADMIN
        });
        db.SaveChanges();
        Console.WriteLine("Admin user created: username=admin, password=admin123");
    }
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();  
app.UseAuthorization();

app.MapControllers();

app.MapGet("/actuator/health", () => Results.Ok(new { status = "UP" }))
   .AllowAnonymous();

app.Run();
