using System.ComponentModel.DataAnnotations;

namespace Proiect_Salon.Models
{
    public enum StatusProgramare
    {
        Noua = 0,
        Confirmata = 1,
        Anulata = 2,
        Finalizata = 3
    }

    public class Programare
    {
        public int Id { get; set; }

        [Required]
        public DateTime DataOra { get; set; }

        [Required]
        public StatusProgramare Status { get; set; } = StatusProgramare.Noua;

        // FK + relații
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public int AngajatId { get; set; }
        public Angajat? Angajat { get; set; }

        public int ServiciuId { get; set; }
        public Serviciu? Serviciu { get; set; }

        public Review? Review { get; set; }

        public int? DisponibilitateAngajatId { get; set; }
        public DisponibilitateAngajat? DisponibilitateAngajat { get; set; }

    }
}

