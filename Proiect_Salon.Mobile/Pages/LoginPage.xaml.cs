using Proiect_Salon.Mobile.Services;

namespace Proiect_Salon.Mobile.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiClient _api;

    public LoginPage(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        var email = EmailEntry.Text?.Trim();
        var pass = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
        {
            ErrorLabel.Text = "Completează email și parolă.";
            ErrorLabel.IsVisible = true;
            return;
        }

        Loader.IsVisible = true;
        Loader.IsRunning = true;

        try
        {
            var ok = await _api.LoginAsync(email, pass);

            if (!ok)
            {
                ErrorLabel.Text = "Login eșuat. Verifică datele.";
                ErrorLabel.IsVisible = true;
                return;
            }

            //După login intrăm în aplicația principală (TabBar)
            Application.Current!.MainPage = new AppShell();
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
