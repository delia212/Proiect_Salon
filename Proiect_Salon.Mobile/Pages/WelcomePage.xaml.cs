namespace Proiect_Salon.Mobile.Pages;

public partial class WelcomePage : ContentPage
{
    public WelcomePage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // NavigationPage -> mergem pe LoginPage
        await Navigation.PushAsync(new LoginPage(App.Api));
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // NavigationPage -> mergem pe RegisterPage
        await Navigation.PushAsync(new RegisterPage(App.Api));
    }
}
