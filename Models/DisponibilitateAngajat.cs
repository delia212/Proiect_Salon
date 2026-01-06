using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace Proiect_Salon.Models;

public class DisponibilitateAngajat
{
    public int Id { get; set; }

    [Required]
    public DateTime Start { get; set; }

    [Required]
    public DateTime End { get; set; }

    public bool EsteRezervat { get; set; } = false;

    // FK
    public int AngajatId { get; set; }
    [ValidateNever]
    public Angajat Angajat { get; set; } = null!;
}
