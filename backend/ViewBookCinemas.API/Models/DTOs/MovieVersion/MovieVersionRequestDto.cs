
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs.MovieVersion
{
    public class MovieVersionRequestDto
    {
        [Required(ErrorMessage = "Tên phiên bản không được để trống.")]
        [StringLength(100)]
        public string VersionName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ngôn ngữ âm thanh không được để trống.")]
        [StringLength(50)]
        public string AudioLanguage { get; set; } = string.Empty;

        [StringLength(50)]
        public string? SubtitleLanguage { get; set; }

        [Required(ErrorMessage = "Loại phiên bản không được để trống.")]
        [StringLength(20)]
        public string VersionType { get; set; } = string.Empty;

        public bool Status { get; set; } = true;
    }
}
