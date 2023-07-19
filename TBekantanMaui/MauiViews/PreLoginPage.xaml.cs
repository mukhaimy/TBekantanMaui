namespace TBekantanMaui.MauiViews;

public partial class PreLoginPage : ContentPage
{
	public PreLoginPage()
	{
		InitializeComponent();
        BtnLoginMasyarakat.IsEnabled = false;
        BtnLoginPetugas.IsEnabled = false;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        MyPermissions permissions = new MyPermissions();
        bool breq = await permissions.RequestPermission();
        if (breq)
        {
            BtnLoginMasyarakat.IsEnabled = true;
            BtnLoginPetugas.IsEnabled = true;
        }
    }

    private async void BtnLoginMasyarakat_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(LoginMasyarakatPage)}");
    }

    private async void BtnLoginPetugas_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(LoginPetugasPage)}");
    }

    bool IsCredentialCorrect(string username, string password)
    {
        // return Username.Text == "admin" && Password.Text == "1234";
        return true;
    }
}