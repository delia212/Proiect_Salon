namespace Proiect_Salon.Mobile.Models;

public record ServiciuDto(int Id, string Nume, decimal Pret, int DurataMinute, int AngajatId);

public enum StatusProgramare
{
    Noua = 0,
    Confirmata = 1,
    Anulata = 2,
    Finalizata = 3
}

public record ProgramareDto(
    int Id,
    DateTime DataOra,
    StatusProgramare Status,
    int ClientId,
    int AngajatId,
    int ServiciuId,
    int? DisponibilitateAngajatId
);


public record CreateProgramareRequest(int AngajatId, int ServiciuId, int DisponibilitateAngajatId);

public record UpdateProgramareRequest(
    int? AngajatId,
    int? ServiciuId,
    int? DisponibilitateAngajatId,
    StatusProgramare? Status
);

public record CreateReviewRequest(int ProgramareId, int Rating, string? Comentariu);

public record ReviewDto(int Id, int ProgramareId, int Rating, string? Comentariu);

public record AngajatDto(int Id, string Nume, string Prenume);

public record DisponibilitateDto(
    int Id,
    int AngajatId,
    DateTime Start,
    DateTime End,
    bool EsteRezervat
);
