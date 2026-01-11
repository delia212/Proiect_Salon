using Proiect_Salon.Mobile.Services;

namespace Proiect_Salon.Mobile.Pages;

public partial class RegisterPage : ContentPage
{
    private readonly ApiClient _api;

    public RegisterPage(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnGoLoginClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//login");

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        ResultLabel.IsVisible = false;

        var email = EmailEntry.Text?.Trim();
        var pass = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass) || pass.Length < 6)
        {
            ErrorLabel.Text = "Completează email + parolă (minim 6 caractere).";
            ErrorLabel.IsVisible = true;
            return;
        }

        Loader.IsVisible = true;
        Loader.IsRunning = true;

        try
        {
            var ok = await _api.RegisterAsync(email, pass);

            if (!ok)
            {
                ErrorLabel.Text = "Nu s-a putut crea contul. (Email deja folosit sau parolă invalidă)";
                ErrorLabel.IsVisible = true;
                return;
            }

            ResultLabel.Text = "Cont creat! Acum te poți loga.";
            ResultLabel.IsVisible = true;

            // opțional: te duce direct la login
            await Shell.Current.GoToAsync("//login");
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
