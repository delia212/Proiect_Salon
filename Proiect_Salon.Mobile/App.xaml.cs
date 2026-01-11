using Proiect_Salon.Mobile.Pages;
using Proiect_Salon.Mobile.Services;

namespace Proiect_Salon.Mobile;

public partial class App : Application
{
    public static ApiClient Api { get; private set; } = null!;

    public App(ApiClient api)
    {
        InitializeComponent();
        Api = api;

        
        _ = api.LogoutAsync();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new WelcomePage()));
        
    }
}
