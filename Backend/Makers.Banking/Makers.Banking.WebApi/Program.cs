using Makers.Banking.Application.Infrastructure.Interfaces;
using Makers.Banking.Application.Interfaces;
using Makers.Banking.Application.Services;
using Makers.Banking.Domain.Entities;
using Makers.Banking.Domain.Enums;
using Makers.Banking.Infrastructure.Persistence;
using Makers.Banking.Infrastructure.Repositories;
using Makers.Banking.WebApi.Extensions;
using Makers.Banking.WebApi.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppOptions(builder.Configuration);

var corsOptions = builder.Configuration.GetSection("Cors").Get<CorsOptions>()!;
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
var seedOptions = builder.Configuration.GetSection("Seed").Get<SeedOptions>()!;

builder.Services.AddDbContext<LoanDbContext>(opt =>
{
    opt.UseInMemoryDatabase("LoanDbInMemory");
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILoanService, LoanService>();

builder.Services.AddMemoryCache();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(corsOptions.AllowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = !string.IsNullOrWhiteSpace(jwtOptions.Issuer),
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = !string.IsNullOrWhiteSpace(jwtOptions.Audience),
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (seedOptions.Enable)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<LoanDbContext>();

    if (!db.Users.Any())
    {
        var admin = new User
        {
            Id = Guid.NewGuid(),
            Username = seedOptions.AdminUsername,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(seedOptions.AdminPassword),
            Role = "Admin"
        };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = seedOptions.UserUsername,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(seedOptions.UserPassword),
            Role = "User"
        };
        db.Users.AddRange(admin, user);

        db.Loans.Add(new Loan
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Amount = 8000,
            TermMonths = 12,
            Status = LoanStatus.Pending
        });

        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();