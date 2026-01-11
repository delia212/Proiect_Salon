using Proiect_Salon.Mobile.Services;

namespace Proiect_Salon.Mobile.Pages;

public partial class ProgramariMePage : ContentPage
{
    private readonly ApiClient _api;

    public ProgramariMePage(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async void OnReloadClicked(object sender, EventArgs e)
        => await LoadAsync();

    private async Task LoadAsync()
    {
        ErrorLabel.IsVisible = false;

        Loader.IsVisible = true;
        Loader.IsRunning = true;

        try
        {
            var items = await _api.GetProgramariMeAsync();
            List.ItemsSource = items
                .OrderByDescending(p => p.DataOra)
                .ToList();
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
