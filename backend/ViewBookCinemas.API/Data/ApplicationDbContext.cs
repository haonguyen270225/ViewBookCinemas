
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
        public DbSet<Actor> Actors { get; set; }
        public DbSet<MovieActor> MovieActors { get; set; }

        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<CinemaRoom> CinemaRooms { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<SeatType> SeatTypes { get; set; }

        public DbSet<MovieVersion> MovieVersions { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }
        public DbSet<ShowtimeSeat> ShowtimeSeats { get; set; }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingSeat> BookingSeats { get; set; }
        public DbSet<BookingProduct> BookingProducts { get; set; }
        public DbSet<BookingPromotion> BookingPromotions { get; set; }

        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }

        //========================= Model Configuration ========================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //========================= User - Role ========================

            modelBuilder.Entity<User>()
                .HasOne(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId);

            modelBuilder.Entity<User>()
                .Property(user => user.DateOfBirth)
                .HasColumnType("date");

            //========================= Movie ========================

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

            //========================= Genre ========================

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

            //========================= Movie - Genre ========================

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

            //========================= Actor ========================

            modelBuilder.Entity<Actor>(entity =>
            {
                entity.ToTable("Actors", "dbo");
                entity.HasKey(actor => actor.ActorId);

                entity.Property(actor => actor.FullName)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(actor => actor.Biography)
                    .HasColumnType("nvarchar(max)");

                entity.Property(actor => actor.DateOfBirth)
                    .HasColumnType("date");

                entity.Property(actor => actor.Gender)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(actor => actor.Nationality)
                    .HasMaxLength(100);

                entity.Property(actor => actor.AvatarUrl)
                    .HasMaxLength(500);

                entity.Property(actor => actor.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Active")
                    .IsRequired();

                entity.Property(actor => actor.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(actor => actor.UpdatedAt)
                    .HasColumnType("datetime2");
            });

            //========================= Movie - Actor ========================

            modelBuilder.Entity<MovieActor>(entity =>
            {
                entity.ToTable("MovieActors", "dbo");

                entity.HasKey(movieActor => new
                {
                    movieActor.MovieId,
                    movieActor.ActorId
                });

                entity.Property(movieActor => movieActor.CharacterName)
                    .HasMaxLength(150);

                entity.Property(movieActor => movieActor.RoleType)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(movieActor => movieActor.DisplayOrder)
                    .HasDefaultValue(0)
                    .IsRequired();

                entity.HasOne(movieActor => movieActor.Movie)
                    .WithMany(movie => movie.MovieActors)
                    .HasForeignKey(movieActor => movieActor.MovieId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(movieActor => movieActor.Actor)
                    .WithMany(actor => actor.MovieActors)
                    .HasForeignKey(movieActor => movieActor.ActorId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= Cinema ========================

            modelBuilder.Entity<Cinema>(entity =>
            {
                entity.ToTable("Cinemas", "dbo");
                entity.HasKey(cinema => cinema.CinemaId);

                entity.Property(cinema => cinema.CinemaName)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(cinema => cinema.Address)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(cinema => cinema.Province)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(cinema => cinema.District)
                    .HasMaxLength(100);

                entity.Property(cinema => cinema.Ward)
                    .HasMaxLength(100);

                entity.Property(cinema => cinema.PhoneNumber)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(cinema => cinema.Email)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(cinema => cinema.Description)
                    .HasMaxLength(1000);

                entity.Property(cinema => cinema.ImageUrl)
                    .HasMaxLength(500);

                entity.Property(cinema => cinema.OpeningTime)
                    .HasColumnType("time");

                entity.Property(cinema => cinema.ClosingTime)
                    .HasColumnType("time");

                entity.Property(cinema => cinema.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Active")
                    .IsRequired();

                entity.Property(cinema => cinema.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(cinema => cinema.UpdatedAt)
                    .HasColumnType("datetime2");
            });

            //========================= CinemaRoom ========================

            modelBuilder.Entity<CinemaRoom>(entity =>
            {
                entity.ToTable("CinemaRooms", "dbo");
                entity.HasKey(room => room.RoomId);

                entity.Property(room => room.RoomId)
                    .HasColumnName("RoomId")
                    .ValueGeneratedOnAdd();

                entity.Property(room => room.CinemaId)
                    .HasColumnName("CinemaId")
                    .IsRequired();

                entity.Property(room => room.RoomName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(room => room.RoomType)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(room => room.Capacity)
                    .IsRequired();

                entity.Property(room => room.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Active")
                    .IsRequired();

                entity.Property(room => room.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(room => room.UpdatedAt)
                    .HasColumnType("datetime2");
            });

            //========================= SeatType ========================

            modelBuilder.Entity<SeatType>(entity =>
            {
                entity.ToTable("SeatTypes", "dbo");
                entity.HasKey(seatType => seatType.SeatTypeId);

                entity.Property(seatType => seatType.SeatTypeName)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(seatType => seatType.SeatTypeName)
                    .IsUnique();

                entity.Property(seatType => seatType.Description)
                    .HasMaxLength(500);

                entity.Property(seatType => seatType.AdditionalPrice)
                    .HasColumnType("decimal(10,2)")
                    .IsRequired();

                entity.Property(seatType => seatType.Status)
                    .HasDefaultValue(true)
                    .IsRequired();

                entity.Property(seatType => seatType.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(seatType => seatType.UpdatedAt)
                    .HasColumnType("datetime2");
            });

            //========================= Seat ========================

            modelBuilder.Entity<Seat>(entity =>
            {
                entity.ToTable("Seats", "dbo");
                entity.HasKey(seat => seat.SeatId);

                entity.Property(seat => seat.RoomId)
                    .IsRequired();

                entity.Property(seat => seat.SeatTypeId)
                    .IsRequired();

                entity.Property(seat => seat.SeatRow)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(seat => seat.SeatNumber)
                    .IsRequired();

                entity.Property(seat => seat.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Active")
                    .IsRequired();

                entity.Property(seat => seat.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(seat => seat.UpdatedAt)
                    .HasColumnType("datetime2");

                entity.HasOne<CinemaRoom>()
                    .WithMany()
                    .HasForeignKey(seat => seat.RoomId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<SeatType>()
                    .WithMany()
                    .HasForeignKey(seat => seat.SeatTypeId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= MovieVersion ========================

            modelBuilder.Entity<MovieVersion>(entity =>
            {
                entity.ToTable("MovieVersions", "dbo");
                entity.HasKey(movieVersion => movieVersion.MovieVersionId);

                entity.Property(movieVersion => movieVersion.MovieId)
                    .IsRequired();

                entity.Property(movieVersion => movieVersion.VersionName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(movieVersion => movieVersion.AudioLanguage)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(movieVersion => movieVersion.SubtitleLanguage)
                    .HasMaxLength(50);

                entity.Property(movieVersion => movieVersion.VersionType)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(movieVersion => movieVersion.Status)
                    .HasDefaultValue(true)
                    .IsRequired();

                entity.Property(movieVersion => movieVersion.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(movieVersion => movieVersion.UpdatedAt)
                    .HasColumnType("datetime2");

                entity.HasOne<Movie>()
                    .WithMany()
                    .HasForeignKey(movieVersion => movieVersion.MovieId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= Showtime ========================

            modelBuilder.Entity<Showtime>(entity =>
            {
                entity.ToTable("Showtimes", "dbo");
                entity.HasKey(showtime => showtime.ShowtimeId);

                entity.Property(showtime => showtime.MovieVersionId)
                    .IsRequired();

                entity.Property(showtime => showtime.RoomId)
                    .IsRequired();

                entity.Property(showtime => showtime.StartTime)
                    .HasColumnType("datetime2")
                    .IsRequired();

                entity.Property(showtime => showtime.EndTime)
                    .HasColumnType("datetime2")
                    .IsRequired();

                entity.Property(showtime => showtime.BasePrice)
                    .HasColumnType("decimal(10,2)")
                    .IsRequired();

                entity.Property(showtime => showtime.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Scheduled")
                    .IsRequired();

                entity.Property(showtime => showtime.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(showtime => showtime.UpdatedAt)
                    .HasColumnType("datetime2");

                entity.HasOne<MovieVersion>()
                    .WithMany()
                    .HasForeignKey(showtime => showtime.MovieVersionId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<CinemaRoom>()
                    .WithMany()
                    .HasForeignKey(showtime => showtime.RoomId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= ShowtimeSeat ========================

            modelBuilder.Entity<ShowtimeSeat>(entity =>
            {
                entity.ToTable("ShowtimeSeat", "dbo");
                entity.HasKey(item => item.ShowtimeSeatId);

                entity.Property(item => item.SeatStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Available")
                    .IsRequired();

                entity.Property(item => item.HoldExpiredAt)
                    .HasColumnType("datetime2");

                entity.Property(item => item.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(item => item.UpdatedAt)
                    .HasColumnType("datetime2");

                entity.HasOne<Showtime>()
                    .WithMany()
                    .HasForeignKey(item => item.ShowtimeId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<Seat>()
                    .WithMany()
                    .HasForeignKey(item => item.SeatId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= Booking ========================

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable("Bookings", "dbo");
                entity.HasKey(booking => booking.BookingId);

                entity.HasIndex(booking => booking.BookingCode)
                    .IsUnique();

                entity.Property(booking => booking.BookingCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(booking => booking.BookingDate)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(booking => booking.TicketAmount)
                    .HasColumnType("decimal(12,2)")
                    .HasDefaultValue(0);

                entity.Property(booking => booking.ProductAmount)
                    .HasColumnType("decimal(12,2)")
                    .HasDefaultValue(0);

                entity.Property(booking => booking.DiscountAmount)
                    .HasColumnType("decimal(12,2)")
                    .HasDefaultValue(0);

                entity.Property(booking => booking.TotalAmount)
                    .HasColumnType("decimal(12,2)")
                    .HasDefaultValue(0);

                entity.Property(booking => booking.BookingStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Pending")
                    .IsRequired();

                entity.Property(booking => booking.PaymentStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Unpaid")
                    .IsRequired();

                entity.Property(booking => booking.ExpiredAt)
                    .HasColumnType("datetime2");

                entity.Property(booking => booking.ConfirmedAt)
                    .HasColumnType("datetime2");

                entity.Property(booking => booking.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(booking => booking.UpdatedAt)
                    .HasColumnType("datetime2");

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(booking => booking.UserId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= BookingSeat ========================

            modelBuilder.Entity<BookingSeat>(entity =>
            {
                entity.ToTable("BookingSeats", "dbo");
                entity.HasKey(item => item.BookingSeatId);

                entity.Property(item => item.TicketPrice)
                    .HasColumnType("decimal(10,2)")
                    .IsRequired();

                entity.Property(item => item.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.HasOne<Booking>()
                    .WithMany()
                    .HasForeignKey(item => item.BookingId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<ShowtimeSeat>()
                    .WithMany()
                    .HasForeignKey(item => item.ShowtimeSeatId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= BookingProduct ========================

            modelBuilder.Entity<BookingProduct>(entity =>
            {
                entity.ToTable("BookingProducts", "dbo");
                entity.HasKey(item => item.BookingProductId);

                entity.Property(item => item.ItemName)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(item => item.Quantity)
                    .IsRequired();

                entity.Property(item => item.UnitPrice)
                    .HasColumnType("decimal(10,2)")
                    .IsRequired();

                entity.Property(item => item.TotalPrice)
                    .HasColumnType("decimal(12,2)")
                    .IsRequired();

                entity.Property(item => item.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.HasOne<Booking>()
                    .WithMany()
                    .HasForeignKey(item => item.BookingId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= Promotion ========================

            modelBuilder.Entity<Promotion>(entity =>
            {
                entity.ToTable("Promotions", "dbo");
                entity.HasKey(item => item.PromotionId);

                entity.Property(item => item.PromotionCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(item => item.PromotionName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(item => item.Description)
                    .HasMaxLength(1000);

                entity.Property(item => item.DiscountType)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(item => item.DiscountValue)
                    .HasColumnType("decimal(10,2)")
                    .IsRequired();

                entity.Property(item => item.MaxDiscountAmount)
                    .HasColumnType("decimal(10,2)");

                entity.Property(item => item.MinOrderAmount)
                    .HasColumnType("decimal(10,2)")
                    .HasDefaultValue(0);

                entity.Property(item => item.StartDate)
                    .HasColumnType("datetime2");

                entity.Property(item => item.EndDate)
                    .HasColumnType("datetime2");

                entity.Property(item => item.UsageLimit);

                entity.Property(item => item.UsedCount)
                    .HasDefaultValue(0);

                entity.Property(item => item.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Active")
                    .IsRequired();

                entity.Property(item => item.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(item => item.UpdatedAt)
                    .HasColumnType("datetime2");
            });

            //========================= BookingPromotion ========================

            modelBuilder.Entity<BookingPromotion>(entity =>
            {
                entity.ToTable("BookingPromotions", "dbo");
                entity.HasKey(item => item.BookingPromotionId);

                entity.Property(item => item.DiscountAmount)
                    .HasColumnType("decimal(10,2)")
                    .IsRequired();

                entity.Property(item => item.AppliedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.HasOne<Booking>()
                    .WithMany()
                    .HasForeignKey(item => item.BookingId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<Promotion>()
                    .WithMany()
                    .HasForeignKey(item => item.PromotionId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= Ticket ========================

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.ToTable("Tickets", "dbo");
                entity.HasKey(item => item.TicketId);

                entity.Property(item => item.TicketCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(item => item.QRCode)
                    .HasMaxLength(500);

                entity.Property(item => item.IssuedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(item => item.TicketStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Valid")
                    .IsRequired();

                entity.Property(item => item.CheckedInAt)
                    .HasColumnType("datetime2");

                entity.Property(item => item.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.HasOne<BookingSeat>()
                    .WithMany()
                    .HasForeignKey(item => item.BookingSeatId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            //========================= Payment ========================

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payments", "dbo");
                entity.HasKey(payment => payment.PaymentId);

                entity.Property(payment => payment.PaymentCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(payment => payment.PaymentMethod)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(payment => payment.PaymentProvider)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(payment => payment.TransactionCode)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(payment => payment.Amount)
                    .HasColumnType("decimal(12,2)")
                    .IsRequired();

                entity.Property(payment => payment.PaymentStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Pending")
                    .IsRequired();

                entity.Property(payment => payment.PaidAt)
                    .HasColumnType("datetime2");

                entity.Property(payment => payment.FailureReason)
                    .HasMaxLength(500);

                entity.Property(payment => payment.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(payment => payment.UpdatedAt)
                    .HasColumnType("datetime2");

                entity.HasOne<Booking>()
                    .WithMany()
                    .HasForeignKey(payment => payment.BookingId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}
