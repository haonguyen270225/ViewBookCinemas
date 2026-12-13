
using System.ComponentModel.DataAnnotations;
using ViewBookCinemas.API.Models.DTOs.MovieVersion;

namespace ViewBookCinemas.API.Models.DTOs
{
    public class MovieRequestDto
    {
        [Required(ErrorMessage = "Tên phim không được để trống.")]
        [StringLength(255, ErrorMessage = "Tên phim không được vượt quá 255 ký tự.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(1, 1000, ErrorMessage = "Thời lượng phim phải từ 1 đến 1000 phút.")]
        public int DurationMinutes { get; set; }

        public DateOnly? ReleaseDate { get; set; }

        public DateOnly? EndDate { get; set; }

        [StringLength(10)]
        public string? AgeRating { get; set; }

        [StringLength(50)]
        public string? Language { get; set; }

        [StringLength(150)]
        public string? Director { get; set; }

        [StringLength(500)]
        public string? PosterUrl { get; set; }

        [StringLength(500)]
        public string? TrailerUrl { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "ComingSoon";

        [Required(ErrorMessage = "Vui lòng chọn ít nhất một thể loại.")]
        [MinLength(1, ErrorMessage = "Phim phải có ít nhất một thể loại.")]
        public List<int> GenreIds { get; set; } = new List<int>();

        // Danh sách phiên bản phim được tạo cùng phim mới.
        public List<MovieVersionRequestDto> MovieVersions { get; set; }
            = new List<MovieVersionRequestDto>();
    }
}
