using System.ComponentModel.DataAnnotations;

namespace Proiect_Salon.Data.Models
{
    public class DisponibilitateAngajat
    {
        public int Id { get; set; }

        [Required]
        public DateTime Start { get; set; }

        [Required]
        public DateTime End { get; set; }

        public bool EsteRezervat { get; set; } = false;

        
        public int AngajatId { get; set; }
        public Angajat Angajat { get; set; } = null!;
    }
}
