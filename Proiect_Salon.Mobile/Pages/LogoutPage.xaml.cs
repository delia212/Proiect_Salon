namespace Proiect_Salon.Mobile.Pages;

public partial class LogoutPage : ContentPage
{
    private bool _ran;

    public LogoutPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_ran) return;
        _ran = true;

        var confirm = await DisplayAlert("Logout", "Sigur vrei să ieși din cont?", "Da", "Nu");
        if (!confirm)
        {
            await Shell.Current.GoToAsync("//servicii");
            _ran = false;
            return;
        }

        await App.Api.LogoutAsync();

        
        Application.Current!.MainPage = new NavigationPage(new WelcomePage());
        
    }
}
