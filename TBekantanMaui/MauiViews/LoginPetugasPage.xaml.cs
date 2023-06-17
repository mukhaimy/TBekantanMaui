namespace TBekantanMaui.MauiViews;

public partial class LoginPetugasPage : ContentPage
{
	public LoginPetugasPage()
	{
		InitializeComponent();
	}

    private async void LoginButton_Clicked(object sender, EventArgs e)
    {
        // await SecureStorage.SetAsync("hasAuth", "true");
        Preferences.Set("hasAuth", true);
        await Shell.Current.GoToAsync($"///home");
    }

    private void btnLupaPassword_Clicked(object sender, EventArgs e)
    {

    }

    private void btnLupaPassword_Clicked_1(object sender, EventArgs e)
    {

    }
}