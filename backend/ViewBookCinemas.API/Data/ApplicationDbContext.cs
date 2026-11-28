
using Microsoft.EntityFrameworkCore;
using ViewBookCinemas.API.Models.Entities;

namespace ViewBookCinemas.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        //========================= DbSet ========================

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Movie> Movies { get; set; }

        //========================= Model Configuration ========================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Role
            modelBuilder.Entity<User>()
                .HasOne(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId);

            modelBuilder.Entity<User>()
                .Property(user => user.DateOfBirth)
                .HasColumnType("date");

            // Movie
            modelBuilder.Entity<Movie>(entity =>
            {
                entity.ToTable("Movies", "dbo");

                entity.HasKey(movie => movie.MovieId);

                entity.Property(movie => movie.Title)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(movie => movie.Description)
                    .HasColumnType("nvarchar(max)");

                entity.Property(movie => movie.DurationMinutes)
                    .IsRequired();

                entity.Property(movie => movie.ReleaseDate)
                    .HasColumnType("date");

                entity.Property(movie => movie.EndDate)
                    .HasColumnType("date");

                entity.Property(movie => movie.AgeRating)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(movie => movie.Language)
                    .HasMaxLength(50);

                entity.Property(movie => movie.Director)
                    .HasMaxLength(150);

                entity.Property(movie => movie.PosterUrl)
                    .HasMaxLength(500);

                entity.Property(movie => movie.TrailerUrl)
                    .HasMaxLength(500);

                entity.Property(movie => movie.Status)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasDefaultValue("ComingSoon");

                entity.Property(movie => movie.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(movie => movie.UpdatedAt)
                    .HasColumnType("datetime2");
            });
        }
    }
}
