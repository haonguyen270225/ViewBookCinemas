
using System.ComponentModel.DataAnnotations;

namespace ViewBookCinemas.API.Models.DTOs
{
    public class GenreRequestDto
    {
        [Required(ErrorMessage = "Tên thể loại không được để trống.")]
        [StringLength(
            100,
            ErrorMessage = "Tên thể loại không được vượt quá 100 ký tự."
        )]
        public string GenreName { get; set; } = string.Empty;

        [StringLength(
            500,
            ErrorMessage = "Mô tả không được vượt quá 500 ký tự."
        )]
        public string? Description { get; set; }

        public bool Status { get; set; } = true;
    }
}
