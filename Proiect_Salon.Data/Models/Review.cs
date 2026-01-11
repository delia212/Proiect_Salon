using System.ComponentModel.DataAnnotations;

namespace Proiect_Salon.Data.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(500)]
        public string? Comentariu { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ProgramareId { get; set; }
        public Programare? Programare { get; set; }
    }
}
