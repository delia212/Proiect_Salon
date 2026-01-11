using Proiect_Salon.Mobile.Models;
using Proiect_Salon.Mobile.Services;

namespace Proiect_Salon.Mobile.Pages;

public partial class ServiciiPage : ContentPage
{
    private readonly ApiClient _api;

    public ServiciiPage(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var list = await _api.GetServiciiAsync();

            
            await DisplayAlert("Servicii", $"Am primit: {list.Count} servicii", "OK");

            ServiciiList.ItemsSource = list; 
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare API", ex.Message, "OK");
        }
    }
}
