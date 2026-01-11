using System.ComponentModel.DataAnnotations;

namespace Proiect_Salon.Data.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Nume { get; set; } = string.Empty;

        public ICollection<ServiciuCategorie> ServiciuCategorii { get; set; } = new List<ServiciuCategorie>();
    }
}
