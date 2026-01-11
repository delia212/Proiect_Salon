namespace Proiect_Salon.Data.Models
{
    public class ServiciuCategorie
    {
        public int ServiciuId { get; set; }
        public Serviciu Serviciu { get; set; } = null!;

        public int CategorieId { get; set; }
        public Categorie Categorie { get; set; } = null!;
    }
}
