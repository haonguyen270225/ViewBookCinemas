using System.Security.Claims;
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
builder.Services.AddScoped<IBookingCreationService, BookingCreationService>();

// Ticket services
builder.Services.AddScoped<ITicketService, TicketService>();

// Customer services
builder.Services.AddScoped<ICustomerService, CustomerService>();

// Admin Account services
builder.Services.AddScoped<IAdminAccountService, AdminAccountService>();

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

        // Kiểm tra vai trò và trạng thái mới nhất từ Database.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                string? userIdValue = context.Principal?
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                string? tokenRole = context.Principal?
                    .FindFirstValue(ClaimTypes.Role);

                if (!int.TryParse(userIdValue, out int userId))
                {
                    context.Fail("Token không chứa UserId hợp lệ.");
                    return;
                }

                var dbContext = context.HttpContext.RequestServices
                    .GetRequiredService<ApplicationDbContext>();

                var currentAccount = await dbContext.Users
                    .AsNoTracking()
                    .Where(user => user.UserId == userId)
                    .Select(user => new
                    {
                        user.Status,
                        RoleName = user.Role.RoleName,
                        RoleStatus = user.Role.Status
                    })
                    .FirstOrDefaultAsync(
                        context.HttpContext.RequestAborted
                    );

                if (currentAccount == null ||
                    currentAccount.Status != "Active" ||
                    !currentAccount.RoleStatus ||
                    string.IsNullOrWhiteSpace(tokenRole) ||
                    !string.Equals(
                        tokenRole,
                        currentAccount.RoleName,
                        StringComparison.OrdinalIgnoreCase
                    ))
                {
                    context.Fail(
                        "Tài khoản đã bị khóa hoặc quyền truy cập đã thay đổi."
                    );
                }
            }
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