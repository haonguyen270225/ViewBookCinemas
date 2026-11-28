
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

        public DbSet<Genre> Genres { get; set; }

        public DbSet<MovieGenre> MovieGenres { get; set; }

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

            // Genre
            modelBuilder.Entity<Genre>(entity =>
            {
                entity.ToTable("Genres", "dbo");

                entity.HasKey(genre => genre.GenreId);

                entity.Property(genre => genre.GenreName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(genre => genre.GenreName)
                    .IsUnique();

                entity.Property(genre => genre.Description)
                    .HasMaxLength(500);

                entity.Property(genre => genre.Status)
                    .HasDefaultValue(true)
                    .IsRequired();

                entity.Property(genre => genre.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(genre => genre.UpdatedAt)
                    .HasColumnType("datetime2");
            });

            // Movie - Genre (Many-to-Many)
            // Thông qua bảng trung gian MovieGenres
            modelBuilder.Entity<MovieGenre>(entity =>
            {
                entity.ToTable("MovieGenres", "dbo");

                entity.HasKey(movieGenre => new
                {
                    movieGenre.MovieId,
                    movieGenre.GenreId
                });

                entity.HasOne(movieGenre => movieGenre.Movie)
                    .WithMany(movie => movie.MovieGenres)
                    .HasForeignKey(movieGenre => movieGenre.MovieId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(movieGenre => movieGenre.Genre)
                    .WithMany(genre => genre.MovieGenres)
                    .HasForeignKey(movieGenre => movieGenre.GenreId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}
