using System.ComponentModel.DataAnnotations;

namespace Proiect_Salon.Data.Models
{
    public class Serviciu
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Nume { get; set; } = "";

        [Range(0, 100000)]
        public decimal Pret { get; set; }

        [Range(1, 1000)]
        public int DurataMinute { get; set; }

        [Required] 
        public int AngajatId { get; set; }

        public Angajat? Angajat { get; set; }


        public ICollection<ServiciuCategorie> ServiciuCategorii { get; set; } = new List<ServiciuCategorie>();
    }
}
