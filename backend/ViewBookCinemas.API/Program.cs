using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ViewBookCinemas.API.Data;
using ViewBookCinemas.API.Models.Entities;
using ViewBookCinemas.API.Services.Implementations;
using ViewBookCinemas.API.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Authentication services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Movie services
builder.Services.AddScoped<IMovieService, MovieService>();

// Genre services
builder.Services.AddScoped<IGenreService, GenreService>();

// Actor services
builder.Services.AddScoped<IActorService, ActorService>();

// Cinema services
builder.Services.AddScoped<ICinemaService, CinemaService>();

// Room services
builder.Services.AddScoped<IRoomService, RoomService>();

// Showtime services
builder.Services.AddScoped<IShowtimeService, ShowtimeService>();

// Payment services
builder.Services.AddScoped<IPaymentService, PaymentService>();

// Booking services
builder.Services.AddScoped<IBookingService, BookingService>();

// Ticket services
builder.Services.AddScoped<ITicketService, TicketService>();

// Customer services
builder.Services.AddScoped<ICustomerService, CustomerService>();

// Account services
builder.Services.AddScoped<IAccountService, AccountService>();

// Product Category services
builder.Services.AddScoped<IProductCategoryService, ProductCategoryService>();

// Product services
builder.Services.AddScoped<IProductService, ProductService>();

// Combo services
builder.Services.AddScoped<IComboService, ComboService>();

// Promotion services
builder.Services.AddScoped<IPromotionService, PromotionService>();

// JWT Configuration
var jwtSecret = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException(
        "JWT SecretKey is not configured."
    );

if (Encoding.UTF8.GetByteCount(jwtSecret) < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must contain at least 32 bytes."
    );
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "JWT Issuer is not configured."
    );

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "JWT Audience is not configured."
    );

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecret)
            ),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();