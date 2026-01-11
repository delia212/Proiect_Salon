using Proiect_Salon.Mobile.Models;
using Proiect_Salon.Mobile.Services;

namespace Proiect_Salon.Mobile.Pages;

public partial class ProgramarePage : ContentPage
{
    private readonly ApiClient _api;

    private List<AngajatDto> _angajati = new();
    private List<ServiciuDto> _servicii = new();
    private List<DisponibilitateDto> _sloturi = new();

    public ProgramarePage(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnLoadClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        ResultLabel.IsVisible = false;

        Loader.IsVisible = true;
        Loader.IsRunning = true;

        try
        {
            _angajati = await _api.GetAngajatiAsync();
            _servicii = await _api.GetServiciiAsync();
            _sloturi = await _api.GetDisponibilitatiAsync();

            AngajatPicker.ItemsSource = _angajati
                .Select(a => $"{a.Id} - {a.Nume} {a.Prenume}")
                .ToList();

            ServiciuPicker.ItemsSource = new List<string>();
            SlotPicker.ItemsSource = new List<string>();
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = "Eroare: " + ex.Message;
            ErrorLabel.IsVisible = true;
        }
        finally
        {
            Loader.IsRunning = false;
            Loader.IsVisible = false;
        }
    }

    private void OnAngajatChanged(object sender, EventArgs e)
    {
        if (AngajatPicker.SelectedIndex < 0) return;

        var angajat = _angajati[AngajatPicker.SelectedIndex];

        var serv = _servicii.Where(s => s.AngajatId == angajat.Id).ToList();
        ServiciuPicker.ItemsSource = serv.Select(s => $"{s.Id} - {s.Nume} ({s.Pret} lei)").ToList();

        var now = DateTime.Now;
        var slots = _sloturi
            .Where(d => d.AngajatId == angajat.Id && !d.EsteRezervat && d.Start > now)
            .OrderBy(d => d.Start)
            .ToList();

        SlotPicker.ItemsSource = slots.Select(d => $"{d.Id} - {d.Start:dd.MM.yyyy HH:mm} - {d.End:HH:mm}").ToList();
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        ResultLabel.IsVisible = false;
        ErrorLabel.IsVisible = false;

        if (AngajatPicker.SelectedIndex < 0 || ServiciuPicker.SelectedIndex < 0 || SlotPicker.SelectedIndex < 0)
        {
            ErrorLabel.Text = "Selectează angajat + serviciu + slot.";
            ErrorLabel.IsVisible = true;
            return;
        }

        if (!int.TryParse(ClientIdEntry.Text, out var clientId) || clientId <= 0)
        {
            ErrorLabel.Text = "ClientId invalid.";
            ErrorLabel.IsVisible = true;
            return;
        }

        var angajat = _angajati[AngajatPicker.SelectedIndex];
        var serviciiFiltrate = _servicii.Where(s => s.AngajatId == angajat.Id).ToList();
        var serviciu = serviciiFiltrate[ServiciuPicker.SelectedIndex];

        var now = DateTime.Now;
        var sloturiFiltrate = _sloturi
            .Where(d => d.AngajatId == angajat.Id && !d.EsteRezervat && d.Start > now)
            .OrderBy(d => d.Start)
            .ToList();

        var slot = sloturiFiltrate[SlotPicker.SelectedIndex];

        var req = new CreateProgramareRequest(angajat.Id, serviciu.Id, slot.Id);

        Loader.IsVisible = true;
        Loader.IsRunning = true;

        try
        {
            var created = await _api.CreateProgramareAsync(req);
            var ok = created != null;

            ResultLabel.Text = ok ? "Programare creată!" : "Nu s-a putut crea programarea.";
            ResultLabel.TextColor = ok ? Colors.Green : Colors.Red;
            ResultLabel.IsVisible = true;
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = "Eroare: " + ex.Message;
            ErrorLabel.IsVisible = true;
        }
        finally
        {
            Loader.IsRunning = false;
            Loader.IsVisible = false;
        }
    }
}
