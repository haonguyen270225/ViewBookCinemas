
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViewBookCinemas.API.Models.Entities
{
    [Table("CinemaRooms", Schema = "dbo")]
    public class CinemaRoom
    {
        [Key]
        public int RoomId { get; set; }

        public int CinemaId { get; set; }
    }
}
