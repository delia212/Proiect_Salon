using System.ComponentModel.DataAnnotations;

namespace Proiect_Salon.Models
{
    public class Angajat
    {
        public int Id { get; set; }

        public string? IdentityUserId { get; set; }

        [Required, StringLength(60)]
        public string Nume { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string Prenume { get; set; } = string.Empty;

        [Range(0, 50)]
        public int AniExperienta { get; set; }

        [StringLength(500)]
        public string? Descriere { get; set; }

        [StringLength(300)]
        public string? PortofoliuUrl { get; set; } // link către Instagram/Drive etc.

        public ICollection<Programare> Programari { get; set; } = new List<Programare>();
      public ICollection<DisponibilitateAngajat> Disponibilitati { get; set; } = new List<DisponibilitateAngajat>();

    }
}
