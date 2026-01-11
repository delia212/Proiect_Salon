using System.ComponentModel.DataAnnotations;

namespace Proiect_Salon.Data.Models
{
    public class Client
    {
        public int Id { get; set; }

        public string? IdentityUserId { get; set; }

        [Required, StringLength(60)]
        public string Nume { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string Prenume { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Telefonul trebuie să aibă exact 10 cifre.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Telefonul trebuie să înceapă cu 0 și să conțină doar cifre.")]
        public string Telefon { get; set; } = string.Empty;

        public ICollection<Programare> Programari { get; set; } = new List<Programare>();
    }
}
