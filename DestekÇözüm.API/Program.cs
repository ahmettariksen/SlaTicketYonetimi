using DestekCozum.API.API.BusinessLayer.DTO.AssignTicket;
using DestekCozum.API.API.BusinessLayer.ExceptionMiddleware;
using DestekCozum.API.API.BusinessLayer.Services.AuthServices;
using DestekCozum.API.API.BusinessLayer.Services.BackgroundWorkerServices;
using DestekCozum.API.API.BusinessLayer.Services.PasswordHasherServices;
using DestekCozum.API.API.BusinessLayer.Services.TicketServices;
using DestekCozum.API.API.BusinessLayer.Services.TokenServices;
using DestekCozum.API.API.DataAccessLayer.Context;
using DestekCozum.API.API.DataAccessLayer.GenericRepository;
using DestekCozum.API.API.DataAccessLayer.UnitOfWork;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. VERÝTABANI & ALTYAPI SERVÝSLERÝ
// ==========================================
builder.Services.AddDbContext<AppDestekDB>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// 2. BAÐIMLILIKLARIN ENJEKSÝYONU (IoC)
// ==========================================
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(EFGenericRepository<>));
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddHostedService<BackgroundWorkerService>();
builder.Services.AddValidatorsFromAssemblyContaining<AssignValidator>();
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog();

// Controllers & JSON Döngü Engelleme (Ýliþkisel tablolar için harika hamle)
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler =
    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

// ==========================================
// 3. JWT GÜVENLÝK YAPILANDIRMASI
// ==========================================
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
     .AddJwtBearer(options =>
     {
         options.TokenValidationParameters = new TokenValidationParameters
         {
             ValidateIssuer = true,
             ValidateAudience = true,
             ValidateIssuerSigningKey = true,
             ValidateLifetime = true,
             ValidIssuer = builder.Configuration["Token:Issuer"],
             ValidAudience = builder.Configuration["Token:Audience"],
             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecurityKey"]!)),
             ClockSkew = TimeSpan.Zero
         };
     });
builder.Services.AddAuthorization();


var app = builder.Build();

// ==========================================
// 4. MIDDLEWARE / ARA KATMAN AKIÞI
// ==========================================

// Global Hata Yönetimi her þeyin üstünde olmalý ki alt katmanlardaki tüm hatalarý yakalasýn

app.UseMiddleware<GlobalException>();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.Run();
